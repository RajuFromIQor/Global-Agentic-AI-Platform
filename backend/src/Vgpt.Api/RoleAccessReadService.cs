using Microsoft.EntityFrameworkCore;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public sealed record RoleDefinitionView(Guid Id, string Name, string Scope, string? Description, bool SystemDefined);

public sealed record ScopedRoleAssignmentView(
    string Scope,
    Guid RoleId,
    string RoleName,
    string? RoleDescription,
    Guid? TenantId,
    string? TenantName,
    Guid? ProjectId,
    string? ProjectName,
    DateTimeOffset AssignedAt);

public sealed record CurrentRoleAccessView(
    IReadOnlyList<ScopedRoleAssignmentView> PlatformAssignments,
    IReadOnlyList<ScopedRoleAssignmentView> CompanyAssignments,
    IReadOnlyList<ScopedRoleAssignmentView> ProjectAssignments,
    bool PermissionEvaluationAvailable,
    string PermissionEvaluationReason,
    IReadOnlyList<EffectivePermissionView> EffectivePermissions);
public sealed record EffectivePermissionView(string PermissionKey, string Scope, Guid? TenantId, Guid? ProjectId);
public sealed record ScopedMemberView(Guid UserId, string? DisplayName, string? Email, string UserStatus,
    string MembershipStatus, DateTimeOffset MemberSince, IReadOnlyList<string> Roles);
public sealed record ScopedMemberPage(IReadOnlyList<ScopedMemberView> Members, int Page, int PageSize, bool HasMore);
public sealed record ScopedPermissionGrantView(Guid Id, Guid RoleId, string RoleName, string PermissionKey,
    int DefinitionVersion, string Effect, DateTimeOffset GrantedAt, Guid? GrantedByUserId);

/// <summary>Read-only role, permission, assignment and scoped membership queries.</summary>
public sealed class RoleAccessReadService(VgptDbContext db, PermissionAuthorizationService authorization)
{
    private static readonly HashSet<Guid> BaselineRoleIds =
    [
        Guid.Parse("10000000-0000-0000-0000-000000000001"),
        Guid.Parse("10000000-0000-0000-0000-000000000002"),
        Guid.Parse("10000000-0000-0000-0000-000000000003"),
        Guid.Parse("10000000-0000-0000-0000-000000000004"),
        Guid.Parse("10000000-0000-0000-0000-000000000005"),
    ];

    public async Task<IReadOnlyList<RoleDefinitionView>> GetCatalogueAsync(CancellationToken cancellationToken)
    {
        var roles = await db.Roles.AsNoTracking()
            .OrderBy(x => x.Scope).ThenBy(x => x.Name)
            .Select(x => new { x.Id, x.Name, x.Scope, x.Description })
            .ToListAsync(cancellationToken);

        return roles.Select(x => new RoleDefinitionView(x.Id, x.Name, x.Scope, x.Description, BaselineRoleIds.Contains(x.Id))).ToArray();
    }

    public async Task<ScopedMemberPage> GetCompanyMembersAsync(Guid tenantId, int page, int pageSize, CancellationToken cancellationToken)
    {
        (page, pageSize) = NormalizePage(page, pageSize);
        var rows = await (from membership in db.TenantMemberships.AsNoTracking()
                          join user in db.Users.AsNoTracking() on membership.UserId equals user.Id
                          where membership.TenantId == tenantId
                          orderby user.DisplayName, user.Id
                          select new { membership.Id, membership.UserId, membership.Status, membership.CreatedAt, user.DisplayName, user.Email, UserStatus = user.Status })
            .Skip((page - 1) * pageSize).Take(pageSize + 1).ToListAsync(cancellationToken);
        var hasMore = rows.Count > pageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        var membershipIds = rows.Select(x => x.Id).ToArray();
        var roleRows = membershipIds.Length == 0 ? [] : await (from assignment in db.TenantMembershipRoles.AsNoTracking()
                                                               join role in db.Roles.AsNoTracking() on assignment.RoleId equals role.Id
                                                               where assignment.TenantId == tenantId && membershipIds.Contains(assignment.MembershipId) && assignment.RoleScope == "tenant" && role.Scope == "tenant"
                                                               select new { assignment.MembershipId, role.Name }).ToListAsync(cancellationToken);
        var roles = roleRows.GroupBy(x => x.MembershipId).ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group.Select(x => x.Name).OrderBy(x => x, StringComparer.Ordinal).ToArray());
        var members = rows.Select(row => new ScopedMemberView(row.UserId, row.DisplayName, row.Email, row.UserStatus, row.Status, row.CreatedAt,
            roles.GetValueOrDefault(row.Id) ?? Array.Empty<string>())).ToArray();
        return new ScopedMemberPage(members, page, pageSize, hasMore);
    }

    public async Task<ScopedMemberPage> GetProjectMembersAsync(Guid tenantId, Guid projectId, int page, int pageSize, CancellationToken cancellationToken)
    {
        (page, pageSize) = NormalizePage(page, pageSize);
        var rows = await (from membership in db.ProjectMemberships.AsNoTracking()
                          join user in db.Users.AsNoTracking() on membership.UserId equals user.Id
                          where membership.TenantId == tenantId && membership.ProjectId == projectId
                          orderby user.DisplayName, user.Id
                          select new { membership.Id, membership.UserId, membership.Status, membership.CreatedAt, user.DisplayName, user.Email, UserStatus = user.Status })
            .Skip((page - 1) * pageSize).Take(pageSize + 1).ToListAsync(cancellationToken);
        var hasMore = rows.Count > pageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        var membershipIds = rows.Select(x => x.Id).ToArray();
        var roleRows = membershipIds.Length == 0 ? [] : await (from assignment in db.ProjectMembershipRoles.AsNoTracking()
                                                               join role in db.Roles.AsNoTracking() on assignment.RoleId equals role.Id
                                                               where assignment.TenantId == tenantId && assignment.ProjectId == projectId && membershipIds.Contains(assignment.MembershipId) && assignment.RoleScope == "project" && role.Scope == "project"
                                                               select new { assignment.MembershipId, role.Name }).ToListAsync(cancellationToken);
        var roles = roleRows.GroupBy(x => x.MembershipId).ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group.Select(x => x.Name).OrderBy(x => x, StringComparer.Ordinal).ToArray());
        var members = rows.Select(row => new ScopedMemberView(row.UserId, row.DisplayName, row.Email, row.UserStatus, row.Status, row.CreatedAt,
            roles.GetValueOrDefault(row.Id) ?? Array.Empty<string>())).ToArray();
        return new ScopedMemberPage(members, page, pageSize, hasMore);
    }

    public async Task<IReadOnlyList<ScopedPermissionGrantView>> GetPermissionGrantsAsync(PermissionScope scope, CancellationToken cancellationToken)
    {
        var rows = await (from grant in db.RolePermissionGrants.AsNoTracking()
                          join role in db.Roles.AsNoTracking() on grant.RoleId equals role.Id
                          where grant.RevokedAt == null && grant.ScopeType == scope.Type &&
                                grant.TenantId == scope.TenantId && grant.ProjectId == scope.ProjectId &&
                                grant.ResourceType == scope.ResourceType && grant.ResourceId == scope.ResourceId
                          orderby role.Name, grant.PermissionKey
                          select new ScopedPermissionGrantView(grant.Id, role.Id, role.Name, grant.PermissionKey,
                              grant.DefinitionVersion, grant.Effect, grant.GrantedAt, grant.GrantedByUserId))
            .ToListAsync(cancellationToken);
        return rows;
    }

    private static (int Page, int PageSize) NormalizePage(int page, int pageSize) =>
        (Math.Max(1, page), Math.Clamp(pageSize, 1, 100));

    public async Task<CurrentRoleAccessView> GetCurrentUserAccessAsync(Guid userId, CancellationToken cancellationToken)
    {
        var platform = await (from assignment in db.PlatformRoleAssignments.AsNoTracking()
                              join role in db.Roles.AsNoTracking() on assignment.RoleId equals role.Id
                              where assignment.UserId == userId && role.Scope == "platform"
                              orderby role.Name
                              select new ScopedRoleAssignmentView("platform", role.Id, role.Name, role.Description, null, null, null, null, assignment.AssignedAt))
            .ToListAsync(cancellationToken);

        var company = await (from assignment in db.TenantMembershipRoles.AsNoTracking()
                             join membership in db.TenantMemberships.AsNoTracking() on new { assignment.TenantId, assignment.MembershipId } equals new { membership.TenantId, MembershipId = membership.Id }
                             join tenant in db.Tenants.AsNoTracking() on membership.TenantId equals tenant.Id
                             join role in db.Roles.AsNoTracking() on assignment.RoleId equals role.Id
                             where membership.UserId == userId && membership.Status == "active" && tenant.Status == "active" && role.Scope == "tenant"
                             orderby tenant.Name, role.Name
                             select new ScopedRoleAssignmentView("tenant", role.Id, role.Name, role.Description, tenant.Id, tenant.Name, null, null, assignment.AssignedAt))
            .ToListAsync(cancellationToken);

        var project = await (from assignment in db.ProjectMembershipRoles.AsNoTracking()
                             join membership in db.ProjectMemberships.AsNoTracking() on new { assignment.TenantId, assignment.ProjectId, assignment.MembershipId } equals new { membership.TenantId, membership.ProjectId, MembershipId = membership.Id }
                             join tenantMembership in db.TenantMemberships.AsNoTracking() on new { membership.TenantId, membership.UserId } equals new { tenantMembership.TenantId, tenantMembership.UserId }
                             join tenant in db.Tenants.AsNoTracking() on membership.TenantId equals tenant.Id
                             join projectRecord in db.Projects.AsNoTracking() on new { membership.TenantId, membership.ProjectId } equals new { projectRecord.TenantId, ProjectId = projectRecord.Id }
                             join role in db.Roles.AsNoTracking() on assignment.RoleId equals role.Id
                             where membership.UserId == userId && membership.Status == "active" && tenantMembership.Status == "active" && tenant.Status == "active" && projectRecord.Status == "active" && role.Scope == "project"
                             orderby tenant.Name, projectRecord.Name, role.Name
                             select new ScopedRoleAssignmentView("project", role.Id, role.Name, role.Description, tenant.Id, tenant.Name, projectRecord.Id, projectRecord.Name, assignment.AssignedAt))
            .ToListAsync(cancellationToken);

        var effective = new List<EffectivePermissionView>();
        var definitions = await db.PermissionDefinitions.AsNoTracking().Where(x => x.IsEnabled && !x.RequiresHumanApproval).Select(x => new { x.PermissionKey, x.CompatibleScopes }).ToListAsync(cancellationToken);
        foreach (var assignment in platform)
            foreach (var definition in definitions.Where(x => x.CompatibleScopes.Contains("platform")))
                if ((await authorization.EvaluateAsync(userId, definition.PermissionKey, new PermissionScope("platform"), cancellationToken)).Allowed)
                    effective.Add(new EffectivePermissionView(definition.PermissionKey, "platform", null, null));
        foreach (var assignment in company)
            foreach (var definition in definitions.Where(x => x.CompatibleScopes.Contains("tenant")))
                if ((await authorization.EvaluateAsync(userId, definition.PermissionKey, new PermissionScope("tenant", assignment.TenantId), cancellationToken)).Allowed)
                    effective.Add(new EffectivePermissionView(definition.PermissionKey, "tenant", assignment.TenantId, null));
        foreach (var assignment in project)
            foreach (var definition in definitions.Where(x => x.CompatibleScopes.Contains("project")))
                if ((await authorization.EvaluateAsync(userId, definition.PermissionKey, new PermissionScope("project", assignment.TenantId, assignment.ProjectId), cancellationToken)).Allowed)
                    effective.Add(new EffectivePermissionView(definition.PermissionKey, "project", assignment.TenantId, assignment.ProjectId));

        return new CurrentRoleAccessView(platform, company, project, true, "evaluated_current_state_default_deny", effective.Distinct().ToArray());
    }
}
