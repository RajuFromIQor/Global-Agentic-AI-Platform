using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Vgpt.Application;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public sealed record RolePermissionGrantCommand(Guid RoleId, string PermissionKey, int DefinitionVersion, string Effect, PermissionScope Scope);
public sealed record RoleAssignmentCommand(Guid RoleId, Guid TargetUserId, PermissionScope Scope);
public sealed record RoleMutationResult(int StatusCode, string Code, Guid? Id = null)
{
    public bool Succeeded => StatusCode is >= 200 and < 300;
}

/// <summary>
/// Database-backed RBAC mutations. All operations re-evaluate current authority, require exact scope,
/// record audit in the same transaction, and default-deny while Q-11 approval definitions are disabled.
/// </summary>
public sealed class RoleManagementCommandService(VgptDbContext db, IPermissionEvaluator permissions, IAuditWriter audit)
{
    public async Task<RoleMutationResult> GrantPermissionAsync(Guid actorId, RolePermissionGrantCommand command, CancellationToken ct)
    {
        if (!ValidScope(command.Scope) || command.Scope.Type == "resource")
            return await DenyAsync(actorId, "rbac.permission.grant.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, "invalid_or_unverified_scope", ct);

        var gate = await permissions.EvaluateAsync(actorId, "rbac.permission.grant", command.Scope, ct);
        if (!gate.Allowed)
            return await DenyAsync(actorId, "rbac.permission.grant.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, gate.ReasonCode, ct);

        var definition = await db.PermissionDefinitions.AsNoTracking().SingleOrDefaultAsync(
            x => x.PermissionKey == command.PermissionKey && x.Version == command.DefinitionVersion, ct);
        if (definition is null || !definition.IsEnabled || definition.RequiresHumanApproval || !definition.CompatibleScopes.Contains(command.Scope.Type, StringComparer.Ordinal))
            return await DenyAsync(actorId, "rbac.permission.grant.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, "definition_unavailable", ct);

        var role = await db.Roles.AsNoTracking().SingleOrDefaultAsync(x => x.Id == command.RoleId, ct);
        if (role is null || !RoleMatchesScope(role.Scope, command.Scope.Type))
            return await DenyAsync(actorId, "rbac.permission.grant.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, "role_scope_mismatch", ct);

        var actorAlreadyHasTargetRole = await ActorHasRoleAsync(actorId, command.RoleId, command.Scope, ct);
        if (actorAlreadyHasTargetRole)
            return await DenyAsync(actorId, "rbac.permission.grant.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, "self_grant_denied", ct);

        var ceiling = await permissions.EvaluateAsync(actorId, command.PermissionKey, command.Scope, ct);
        if (!ceiling.Allowed)
            return await DenyAsync(actorId, "rbac.permission.grant.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, "actor_authority_ceiling", ct);

        if (command.Effect is not ("allow" or "deny"))
            return new RoleMutationResult(StatusCodes.Status400BadRequest, "invalid_effect");

        var grant = new RolePermissionGrant
        {
            Id = Guid.NewGuid(), RoleId = role.Id, RoleScope = role.Scope, PermissionKey = definition.PermissionKey,
            DefinitionVersion = definition.Version, Effect = command.Effect, ScopeType = command.Scope.Type,
            TenantId = command.Scope.TenantId, ProjectId = command.Scope.ProjectId,
            ResourceType = command.Scope.ResourceType, ResourceId = command.Scope.ResourceId,
            GrantedByUserId = actorId, GrantedAt = DateTimeOffset.UtcNow,
        };

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        db.RolePermissionGrants.Add(grant);
        await WriteAuditAsync(actorId, command.Scope, command.Scope.Type == "platform" ? "platform" : "tenant",
            "rbac.permission.granted", "role_permission_grant", grant.Id.ToString("D"), "allow",
            role.Id, definition.PermissionKey, command.Effect, ct);
        await transaction.CommitAsync(ct);
        return new RoleMutationResult(StatusCodes.Status201Created, "permission_granted", grant.Id);
    }

    public async Task<RoleMutationResult> RevokePermissionAsync(Guid actorId, Guid grantId, CancellationToken ct)
    {
        var grant = await db.RolePermissionGrants.SingleOrDefaultAsync(x => x.Id == grantId && x.RevokedAt == null, ct);
        if (grant is null) return new RoleMutationResult(StatusCodes.Status404NotFound, "active_grant_not_found");
        var scope = new PermissionScope(grant.ScopeType, grant.TenantId, grant.ProjectId, grant.ResourceType, grant.ResourceId);
        if (!ValidScope(scope) || scope.Type == "resource")
            return await DenyAsync(actorId, "rbac.permission.revoke.denied", "role_permission_grant", grant.Id.ToString("D"), scope, grant.RoleId, grant.PermissionKey, null, "invalid_or_unverified_scope", ct);

        var gate = await permissions.EvaluateAsync(actorId, "rbac.permission.grant", scope, ct);
        if (!gate.Allowed)
            return await DenyAsync(actorId, "rbac.permission.revoke.denied", "role_permission_grant", grant.Id.ToString("D"), scope, grant.RoleId, grant.PermissionKey, null, gate.ReasonCode, ct);

        grant.RevokedAt = DateTimeOffset.UtcNow;
        grant.RevokedByUserId = actorId;
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await WriteAuditAsync(actorId, scope, scope.Type == "platform" ? "platform" : "tenant",
            "rbac.permission.revoked", "role_permission_grant", grant.Id.ToString("D"), "allow",
            grant.RoleId, grant.PermissionKey, grant.Effect, ct);
        await transaction.CommitAsync(ct);
        return new RoleMutationResult(StatusCodes.Status204NoContent, "permission_revoked", grant.Id);
    }

    public async Task<RoleMutationResult> RevokePermissionAtScopeAsync(Guid actorId, RolePermissionGrantCommand command, CancellationToken ct)
    {
        if (!ValidScope(command.Scope) || command.Scope.Type == "resource")
            return await DenyAsync(actorId, "rbac.permission.revoke.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, "invalid_or_unverified_scope", ct);
        var gate = await permissions.EvaluateAsync(actorId, "rbac.permission.grant", command.Scope, ct);
        if (!gate.Allowed)
            return await DenyAsync(actorId, "rbac.permission.revoke.denied", "role_permission_grant", null, command.Scope, command.RoleId, command.PermissionKey, null, gate.ReasonCode, ct);
        var grant = await db.RolePermissionGrants.SingleOrDefaultAsync(x => x.RoleId == command.RoleId && x.PermissionKey == command.PermissionKey && x.DefinitionVersion == command.DefinitionVersion && x.ScopeType == command.Scope.Type && x.TenantId == command.Scope.TenantId && x.ProjectId == command.Scope.ProjectId && x.ResourceType == command.Scope.ResourceType && x.ResourceId == command.Scope.ResourceId && x.RevokedAt == null, ct);
        if (grant is null) return new RoleMutationResult(StatusCodes.Status404NotFound, "active_grant_not_found");
        grant.RevokedAt = DateTimeOffset.UtcNow;
        grant.RevokedByUserId = actorId;
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await WriteAuditAsync(actorId, command.Scope, command.Scope.Type == "platform" ? "platform" : "tenant",
            "rbac.permission.revoked", "role_permission_grant", grant.Id.ToString("D"), "allow",
            grant.RoleId, grant.PermissionKey, grant.Effect, ct);
        await transaction.CommitAsync(ct);
        return new RoleMutationResult(StatusCodes.Status204NoContent, "permission_revoked", grant.Id);
    }

    public async Task<RoleMutationResult> AssignRoleAsync(Guid actorId, RoleAssignmentCommand command, CancellationToken ct)
    {
        if (!ValidScope(command.Scope) || command.Scope.Type == "resource")
            return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "invalid_or_unverified_scope", ct);
        if (actorId == command.TargetUserId)
            return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "self_assignment_denied", ct);

        var gate = await permissions.EvaluateAsync(actorId, "rbac.role.assign", command.Scope, ct);
        if (!gate.Allowed)
            return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, gate.ReasonCode, ct);

        var role = await db.Roles.AsNoTracking().SingleOrDefaultAsync(x => x.Id == command.RoleId, ct);
        if (role is null || !RoleMatchesScope(role.Scope, command.Scope.Type))
            return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "role_scope_mismatch", ct);
        if (!await db.Users.AsNoTracking().AnyAsync(x => x.Id == command.TargetUserId && x.Status == "active", ct))
            return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "target_user_inactive_or_unknown", ct);

        var validTarget = command.Scope.Type switch
        {
            "platform" => true,
            "tenant" => command.Scope.TenantId is Guid tenantId && await db.TenantMemberships.AsNoTracking().AnyAsync(x => x.TenantId == tenantId && x.UserId == command.TargetUserId && x.Status == "active", ct),
            "project" => command.Scope.TenantId is Guid tenantId && command.Scope.ProjectId is Guid projectId &&
                         await db.ProjectMemberships.AsNoTracking().AnyAsync(x => x.TenantId == tenantId && x.ProjectId == projectId && x.UserId == command.TargetUserId && x.Status == "active", ct) &&
                         await db.TenantMemberships.AsNoTracking().AnyAsync(x => x.TenantId == tenantId && x.UserId == command.TargetUserId && x.Status == "active", ct),
            _ => false,
        };
        if (!validTarget)
            return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "active_target_membership_required", ct);

        if (role.Name == "Company Admin" && command.Scope.Type == "tenant")
        {
            var tenantId = command.Scope.TenantId!.Value;
            var hasActiveCompanyAdmin = await (from assignment in db.TenantMembershipRoles.AsNoTracking()
                                               join membership in db.TenantMemberships.AsNoTracking() on new { assignment.TenantId, assignment.MembershipId } equals new { membership.TenantId, MembershipId = membership.Id }
                                               where assignment.TenantId == tenantId && assignment.RoleId == role.Id && assignment.RoleScope == "tenant" && membership.Status == "active"
                                               select assignment.MembershipId).AnyAsync(ct);
            if (!hasActiveCompanyAdmin)
                return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "company_admin_bootstrap_unverified", ct);
        }

        if (!await TargetRoleWithinActorCeilingAsync(actorId, role.Id, command.Scope, ct))
            return await DenyAsync(actorId, "rbac.role.assign.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "actor_authority_ceiling", ct);

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        if (command.Scope.Type == "platform")
        {
            if (await db.PlatformRoleAssignments.AnyAsync(x => x.UserId == command.TargetUserId && x.RoleId == role.Id, ct))
                return new RoleMutationResult(StatusCodes.Status409Conflict, "role_already_assigned");
            db.PlatformRoleAssignments.Add(new PlatformRoleAssignment { UserId = command.TargetUserId, RoleId = role.Id, RoleScope = "platform", AssignedByUserId = actorId, AssignedAt = DateTimeOffset.UtcNow });
        }
        else if (command.Scope.Type == "tenant")
        {
            var tenantId = command.Scope.TenantId!.Value;
            var membershipId = await db.TenantMemberships.Where(x => x.TenantId == tenantId && x.UserId == command.TargetUserId && x.Status == "active").Select(x => x.Id).SingleAsync(ct);
            if (await db.TenantMembershipRoles.AnyAsync(x => x.MembershipId == membershipId && x.RoleId == role.Id, ct))
                return new RoleMutationResult(StatusCodes.Status409Conflict, "role_already_assigned");
            db.TenantMembershipRoles.Add(new TenantMembershipRole { TenantId = tenantId, MembershipId = membershipId, RoleId = role.Id, RoleScope = "tenant", AssignedByUserId = actorId, AssignedAt = DateTimeOffset.UtcNow });
        }
        else
        {
            var tenantId = command.Scope.TenantId!.Value;
            var projectId = command.Scope.ProjectId!.Value;
            var membershipId = await db.ProjectMemberships.Where(x => x.TenantId == tenantId && x.ProjectId == projectId && x.UserId == command.TargetUserId && x.Status == "active").Select(x => x.Id).SingleAsync(ct);
            if (await db.ProjectMembershipRoles.AnyAsync(x => x.MembershipId == membershipId && x.RoleId == role.Id, ct))
                return new RoleMutationResult(StatusCodes.Status409Conflict, "role_already_assigned");
            db.ProjectMembershipRoles.Add(new ProjectMembershipRole { TenantId = tenantId, ProjectId = projectId, MembershipId = membershipId, RoleId = role.Id, RoleScope = "project", AssignedByUserId = actorId, AssignedAt = DateTimeOffset.UtcNow });
        }

        await WriteAuditAsync(actorId, command.Scope, command.Scope.Type == "platform" ? "platform" : "tenant",
            "rbac.role.assigned", "role_assignment", $"{command.TargetUserId:D}:{role.Id:D}", "allow",
            role.Id, null, null, ct, command.TargetUserId);
        await transaction.CommitAsync(ct);
        return new RoleMutationResult(StatusCodes.Status201Created, "role_assigned");
    }

    public async Task<RoleMutationResult> RevokeRoleAsync(Guid actorId, RoleAssignmentCommand command, CancellationToken ct)
    {
        if (!ValidScope(command.Scope) || command.Scope.Type == "resource")
            return await DenyAsync(actorId, "rbac.role.revoke.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "invalid_or_unverified_scope", ct);

        var gate = await permissions.EvaluateAsync(actorId, "rbac.role.assign", command.Scope, ct);
        if (!gate.Allowed)
            return await DenyAsync(actorId, "rbac.role.revoke.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, gate.ReasonCode, ct);

        var role = await db.Roles.AsNoTracking().SingleOrDefaultAsync(x => x.Id == command.RoleId, ct);
        if (role is null || !RoleMatchesScope(role.Scope, command.Scope.Type))
            return await DenyAsync(actorId, "rbac.role.revoke.denied", "role_assignment", null, command.Scope, command.RoleId, null, command.TargetUserId, "role_scope_mismatch", ct);

        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);

        if (role.Name == "Company Admin" && command.Scope.Type == "tenant")
        {
            var tenantId = command.Scope.TenantId!.Value;

            var targetHasActiveCompanyAdmin = await (
                from assignment in db.TenantMembershipRoles
                join membership in db.TenantMemberships
                    on new { assignment.TenantId, assignment.MembershipId }
                    equals new { membership.TenantId, MembershipId = membership.Id }
                where assignment.TenantId == tenantId
                      && assignment.RoleId == role.Id
                      && assignment.RoleScope == "tenant"
                      && membership.UserId == command.TargetUserId
                      && membership.Status == "active"
                select assignment.MembershipId
            ).AnyAsync(ct);

            if (targetHasActiveCompanyAdmin)
            {
                var activeCompanyAdminCount = await (
                    from assignment in db.TenantMembershipRoles
                    join membership in db.TenantMemberships
                        on new { assignment.TenantId, assignment.MembershipId }
                        equals new { membership.TenantId, MembershipId = membership.Id }
                    where assignment.TenantId == tenantId
                          && assignment.RoleId == role.Id
                          && assignment.RoleScope == "tenant"
                          && membership.Status == "active"
                    select assignment.MembershipId
                ).CountAsync(ct);

                if (activeCompanyAdminCount <= 1)
                {
                    await DenyAsync(
                        actorId, "rbac.role.revoke.denied", "role_assignment", null,
                        command.Scope, command.RoleId, null, command.TargetUserId,
                        "last_active_company_admin_protected", ct);

                    await transaction.CommitAsync(ct);
                    return new RoleMutationResult(
                        StatusCodes.Status409Conflict,
                        "last_active_company_admin_protected");
                }
            }
        }

        var removed = command.Scope.Type switch
        {
            "platform" => await RemovePlatformAssignmentAsync(command.TargetUserId, role.Id, ct),
            "tenant" => await RemoveTenantAssignmentAsync(command.TargetUserId, role.Id, command.Scope.TenantId!.Value, ct),
            "project" => await RemoveProjectAssignmentAsync(command.TargetUserId, role.Id, command.Scope.TenantId!.Value, command.Scope.ProjectId!.Value, ct),
            _ => false,
        };

        if (!removed)
            return new RoleMutationResult(StatusCodes.Status404NotFound, "role_assignment_not_found");

        await WriteAuditAsync(actorId, command.Scope, command.Scope.Type == "platform" ? "platform" : "tenant",
            "rbac.role.revoked", "role_assignment", $"{command.TargetUserId:D}:{role.Id:D}", "allow",
            role.Id, null, null, ct, command.TargetUserId);

        await transaction.CommitAsync(ct);
        return new RoleMutationResult(StatusCodes.Status204NoContent, "role_revoked");
    }

    private async Task<bool> RemovePlatformAssignmentAsync(Guid targetUserId, Guid roleId, CancellationToken ct)
    {
        var row = await db.PlatformRoleAssignments.SingleOrDefaultAsync(x => x.UserId == targetUserId && x.RoleId == roleId, ct);
        if (row is null) return false;
        db.PlatformRoleAssignments.Remove(row);
        return true;
    }

    private async Task<bool> RemoveTenantAssignmentAsync(Guid targetUserId, Guid roleId, Guid tenantId, CancellationToken ct)
    {
        var row = await (from assignment in db.TenantMembershipRoles
                         join membership in db.TenantMemberships on new { assignment.TenantId, assignment.MembershipId } equals new { membership.TenantId, MembershipId = membership.Id }
                         where membership.TenantId == tenantId && membership.UserId == targetUserId && assignment.RoleId == roleId && assignment.RoleScope == "tenant"
                         select assignment).SingleOrDefaultAsync(ct);
        if (row is null) return false;
        db.TenantMembershipRoles.Remove(row);
        return true;
    }

    private async Task<bool> RemoveProjectAssignmentAsync(Guid targetUserId, Guid roleId, Guid tenantId, Guid projectId, CancellationToken ct)
    {
        var row = await (from assignment in db.ProjectMembershipRoles
                         join membership in db.ProjectMemberships on new { assignment.TenantId, assignment.ProjectId, assignment.MembershipId } equals new { membership.TenantId, membership.ProjectId, MembershipId = membership.Id }
                         where membership.TenantId == tenantId && membership.ProjectId == projectId && membership.UserId == targetUserId && assignment.RoleId == roleId && assignment.RoleScope == "project"
                         select assignment).SingleOrDefaultAsync(ct);
        if (row is null) return false;
        db.ProjectMembershipRoles.Remove(row);
        return true;
    }

    private async Task<bool> ActorHasRoleAsync(Guid actorId, Guid roleId, PermissionScope scope, CancellationToken ct) => scope.Type switch
    {
        "platform" => await db.PlatformRoleAssignments.AsNoTracking().AnyAsync(x => x.UserId == actorId && x.RoleId == roleId && x.RoleScope == "platform", ct),
        "tenant" => scope.TenantId is Guid tenantId && await (from assignment in db.TenantMembershipRoles.AsNoTracking()
                                                              join membership in db.TenantMemberships.AsNoTracking() on new { assignment.TenantId, assignment.MembershipId } equals new { membership.TenantId, MembershipId = membership.Id }
                                                              where membership.UserId == actorId && membership.TenantId == tenantId && membership.Status == "active" && assignment.RoleId == roleId
                                                              select assignment.MembershipId).AnyAsync(ct),
        "project" => scope.TenantId is Guid tenantId && scope.ProjectId is Guid projectId && await (from assignment in db.ProjectMembershipRoles.AsNoTracking()
                                                                                                    join membership in db.ProjectMemberships.AsNoTracking() on new { assignment.TenantId, assignment.ProjectId, assignment.MembershipId } equals new { membership.TenantId, membership.ProjectId, MembershipId = membership.Id }
                                                                                                    where membership.UserId == actorId && membership.TenantId == tenantId && membership.ProjectId == projectId && membership.Status == "active" && assignment.RoleId == roleId
                                                                                                    select assignment.MembershipId).AnyAsync(ct),
        _ => false,
    };

    private async Task<bool> TargetRoleWithinActorCeilingAsync(Guid actorId, Guid roleId, PermissionScope scope, CancellationToken ct)
    {
        var grants = await db.RolePermissionGrants.AsNoTracking()
            .Where(x => x.RoleId == roleId && x.RevokedAt == null && x.Effect == "allow" && x.ScopeType == scope.Type &&
                        x.TenantId == scope.TenantId && x.ProjectId == scope.ProjectId &&
                        x.ResourceType == scope.ResourceType && x.ResourceId == scope.ResourceId)
            .Select(x => new { x.PermissionKey, x.DefinitionVersion }).ToListAsync(ct);
        foreach (var grant in grants)
        {
            var definition = await db.PermissionDefinitions.AsNoTracking().SingleOrDefaultAsync(
                x => x.PermissionKey == grant.PermissionKey && x.Version == grant.DefinitionVersion && x.IsEnabled && !x.RequiresHumanApproval, ct);
            if (definition is null) continue;
            if (!(await permissions.EvaluateAsync(actorId, grant.PermissionKey, scope, ct)).Allowed) return false;
        }
        return true;
    }

    private async Task<RoleMutationResult> DenyAsync(Guid actorId, string action, string resourceType, string? resourceId,
        PermissionScope scope, Guid roleId, string? permissionKey, Guid? targetUserId, string reason, CancellationToken ct)
    {
        var stream = scope.Type == "platform" ? "platform" : "tenant";
        await WriteAuditAsync(actorId, scope, stream, action, resourceType, resourceId, "deny", roleId, permissionKey, reason, ct, targetUserId);
        return new RoleMutationResult(StatusCodes.Status403Forbidden, reason);
    }

    private Task WriteAuditAsync(Guid actorId, PermissionScope scope, string stream, string action, string resourceType,
        string? resourceId, string decision, Guid? roleId, string? permissionKey, string? detail, CancellationToken ct,
        Guid? targetUserId = null)
    {
        var safeFields = new Dictionary<string, string?>
        {
            ["category"] = "authentication_authorization",
            ["source"] = "api",
            ["scopeType"] = scope.Type,
            ["tenantId"] = scope.TenantId?.ToString("D"),
            ["projectId"] = scope.ProjectId?.ToString("D"),
            ["roleId"] = roleId?.ToString("D"),
            ["permissionKey"] = permissionKey,
            ["effect"] = detail is "allow" or "deny" ? detail : null,
            ["reasonCode"] = detail is not null && detail.StartsWith("http_", StringComparison.Ordinal) ? detail : null,
            ["resultCode"] = detail,
            ["targetUserId"] = targetUserId?.ToString("D"),
        };
        return audit.WriteAsync(new AuditWrite(stream, stream == "tenant" ? scope.TenantId : null,
            stream == "tenant" ? scope.ProjectId : null, actorId, "human", action, resourceType, resourceId,
            decision, detail is "allow" or "deny" ? "success" : detail,
            Activity.Current?.TraceId.ToString() ?? ActivityTraceId.CreateRandom().ToString(),
            null, null, safeFields), ct);
    }

    private static bool ValidScope(PermissionScope scope) => scope.Type switch
    {
        "platform" => scope.TenantId is null && scope.ProjectId is null && scope.ResourceType is null && scope.ResourceId is null,
        "tenant" => scope.TenantId is not null && scope.ProjectId is null && scope.ResourceType is null && scope.ResourceId is null,
        "project" => scope.TenantId is not null && scope.ProjectId is not null && scope.ResourceType is null && scope.ResourceId is null,
        "resource" => scope.TenantId is not null && scope.ResourceType is not null && !string.IsNullOrWhiteSpace(scope.ResourceId),
        _ => false,
    };

    private static bool RoleMatchesScope(string roleScope, string scopeType) =>
        roleScope == scopeType || roleScope == "project" && scopeType == "resource";

}



