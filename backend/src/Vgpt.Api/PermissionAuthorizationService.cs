using Microsoft.EntityFrameworkCore;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public sealed record PermissionScope(string Type, Guid? TenantId = null, Guid? ProjectId = null, string? ResourceType = null, string? ResourceId = null);
public sealed record PermissionDecision(bool Allowed, string ReasonCode);
public interface IPermissionEvaluator
{
    Task<PermissionDecision> EvaluateAsync(Guid userId, string permissionKey, PermissionScope scope, CancellationToken cancellationToken = default);
}

/// <summary>Current-state, default-deny authorization. No permission result is cached.</summary>
public sealed class PermissionAuthorizationService(VgptDbContext db) : IPermissionEvaluator
{
    public Task<bool> OwnsProjectAsync(Guid tenant, Guid project, CancellationToken ct = default) =>
        (from p in db.Projects join t in db.Tenants on p.TenantId equals t.Id
         where t.Id == tenant && t.Status == "active" && p.Id == project && p.Status == "active" && p.ArchivedAt == null
         select p.Id).AnyAsync(ct);

    public async Task<PermissionDecision> EvaluateAsync(Guid userId, string permissionKey, PermissionScope scope, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(permissionKey) || !ValidScopeShape(scope)) return Deny("invalid_scope");

        if (scope.ProjectId is Guid project && scope.TenantId is Guid tenant && !await OwnsProjectAsync(tenant, project, cancellationToken))
            return Deny("project_ownership_not_verified");
        var userIsActive = await db.Users.AsNoTracking().AnyAsync(x => x.Id == userId && x.Status == "active", cancellationToken);
        if (!userIsActive) return Deny("inactive_or_unknown_user");

        var definition = await db.PermissionDefinitions.AsNoTracking()
            .Where(x => x.PermissionKey == permissionKey)
            .OrderByDescending(x => x.Version)
            .FirstOrDefaultAsync(cancellationToken);
        if (definition is null) return Deny("unknown_or_disabled_permission");
        if (!definition.CompatibleScopes.Contains(scope.Type, StringComparer.Ordinal)) return Deny("incompatible_scope");
        if (definition.RequiresHumanApproval) return Deny("approval_mechanism_not_available");
        if (!definition.IsEnabled) return Deny("unknown_or_disabled_permission");

        var assignedRoles = await GetAssignedRolesAsync(userId, scope, cancellationToken);
        if (assignedRoles.Count == 0) return Deny("no_active_scoped_role");

        var applicableScopes = scope.Type switch
        {
            "resource" when scope.ProjectId is not null => new[] { "project", "resource" },
            "resource" => new[] { "resource" },
            _ => new[] { scope.Type }
        };
        var grants = await db.RolePermissionGrants.AsNoTracking()
            .Where(x => assignedRoles.Contains(x.RoleId) && x.PermissionKey == permissionKey && x.DefinitionVersion == definition.Version && x.RevokedAt == null && applicableScopes.Contains(x.ScopeType))
            .ToListAsync(cancellationToken);

        grants = grants.Where(grant => GrantMatches(grant, scope)).ToList();
        if (grants.Count == 0) return Deny("no_active_grant");
        if (grants.Any(x => x.Effect == "deny")) return Deny("explicit_deny");

        // There is not yet a generic resource registry/ownership verifier. Resource-scoped
        // access is therefore withheld until the calling resource service proves ownership.
        if (scope.Type == "resource") return Deny("resource_ownership_not_verified");
        return new PermissionDecision(true, "allowed");
    }

    private async Task<List<Guid>> GetAssignedRolesAsync(Guid userId, PermissionScope scope, CancellationToken cancellationToken)
    {
        if (scope.Type == "platform")
            return await db.PlatformRoleAssignments.AsNoTracking().Where(x => x.UserId == userId && x.RoleScope == "platform").Select(x => x.RoleId).ToListAsync(cancellationToken);

        if (scope.TenantId is not Guid tenantId) return [];
        var tenantActive = await (from membership in db.TenantMemberships.AsNoTracking()
                                  join tenant in db.Tenants.AsNoTracking() on membership.TenantId equals tenant.Id
                                  where membership.UserId == userId && membership.TenantId == tenantId && membership.Status == "active" && tenant.Status == "active"
                                  select membership.Id).AnyAsync(cancellationToken);
        if (!tenantActive) return [];

        if (scope.Type == "tenant" || scope.Type == "resource" && scope.ProjectId is null)
            return await (from assignment in db.TenantMembershipRoles.AsNoTracking()
                          join membership in db.TenantMemberships.AsNoTracking() on new { assignment.TenantId, assignment.MembershipId } equals new { membership.TenantId, MembershipId = membership.Id }
                          where membership.UserId == userId && membership.TenantId == tenantId && membership.Status == "active" && assignment.RoleScope == "tenant"
                          select assignment.RoleId).ToListAsync(cancellationToken);

        if (scope.ProjectId is not Guid projectId) return [];
        var projectActive = await (from membership in db.ProjectMemberships.AsNoTracking()
                                   join project in db.Projects.AsNoTracking() on new { membership.TenantId, membership.ProjectId } equals new { project.TenantId, ProjectId = project.Id }
                                   where membership.UserId == userId && membership.TenantId == tenantId && membership.ProjectId == projectId && membership.Status == "active" && project.Status == "active"
                                   select membership.Id).AnyAsync(cancellationToken);
        if (!projectActive) return [];
        return await (from assignment in db.ProjectMembershipRoles.AsNoTracking()
                      join membership in db.ProjectMemberships.AsNoTracking() on new { assignment.TenantId, assignment.ProjectId, assignment.MembershipId } equals new { membership.TenantId, membership.ProjectId, MembershipId = membership.Id }
                      where membership.UserId == userId && membership.TenantId == tenantId && membership.ProjectId == projectId && membership.Status == "active" && assignment.RoleScope == "project"
                      select assignment.RoleId).ToListAsync(cancellationToken);
    }

    private static bool GrantMatches(RolePermissionGrant grant, PermissionScope scope) => grant.ScopeType switch
    {
        "platform" => scope.Type == "platform",
        "tenant" => scope.Type == "tenant" && grant.TenantId == scope.TenantId,
        "project" => (scope.Type == "project" || scope.Type == "resource") && grant.TenantId == scope.TenantId && grant.ProjectId == scope.ProjectId,
        "resource" => scope.Type == "resource" && grant.TenantId == scope.TenantId && grant.ProjectId == scope.ProjectId && grant.ResourceType == scope.ResourceType && grant.ResourceId == scope.ResourceId,
        _ => false
    };

    private static bool ValidScopeShape(PermissionScope scope) => scope.Type switch
    {
        "platform" => scope.TenantId is null && scope.ProjectId is null && scope.ResourceType is null && scope.ResourceId is null,
        "tenant" => scope.TenantId is not null && scope.ProjectId is null && scope.ResourceType is null && scope.ResourceId is null,
        "project" => scope.TenantId is not null && scope.ProjectId is not null && scope.ResourceType is null && scope.ResourceId is null,
        "resource" => scope.TenantId is not null && scope.ResourceType is not null && !string.IsNullOrWhiteSpace(scope.ResourceId),
        _ => false
    };

    private static PermissionDecision Deny(string reason) => new(false, reason);
}
