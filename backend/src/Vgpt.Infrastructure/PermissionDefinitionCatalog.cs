using Vgpt.Domain;

namespace Vgpt.Infrastructure;

/// <summary>
/// Versioned catalog definitions only. These rows describe permission semantics and never
/// grant a permission to a role or user. Role grants remain empty until separately authorized.
/// </summary>
public static class PermissionDefinitionCatalog
{
    private static readonly (string Key, string[] Scopes, bool Approval, string Description)[] Items =
    [
        ("platform.settings.read", ["platform"], false, "Read platform settings."),
        ("platform.settings.update", ["platform"], true, "Update platform settings."),
        ("platform.tenants.read", ["platform"], false, "Read limited tenant directory metadata."),
        ("platform.tenants.create", ["platform"], true, "Create a tenant security boundary."),
        ("platform.audit.read", ["platform"], false, "Read the platform audit stream."),
        ("company.profile.read", ["tenant"], false, "Read the exact company profile."),
        ("company.profile.update", ["tenant"], true, "Update the exact company profile."),
        ("company.members.read", ["tenant"], false, "Read memberships in the exact company."),
        ("company.members.manage", ["tenant"], true, "Manage memberships in the exact company."),
        ("company.projects.create", ["tenant"], true, "Create a project in the exact company."),
        ("company.audit.read", ["tenant"], false, "Read the exact tenant audit stream."),
        ("project.metadata.read", ["project"], false, "Read metadata for the exact project."),
        ("project.metadata.update", ["project"], true, "Update metadata for the exact project."),
        ("project.members.read", ["project"], false, "Read memberships in the exact project."),
        ("project.members.manage", ["project"], true, "Manage memberships in the exact project."),
        ("project.resources.read", ["project", "resource"], false, "Read project resources after ownership validation."),
        ("project.resources.create", ["project"], true, "Create an authorized project resource."),
        ("project.resources.update", ["project", "resource"], true, "Update an owned project resource."),
        ("project.resources.delete", ["resource"], true, "Delete an owned project resource."),
        ("project.runs.read", ["project", "resource"], false, "Read authorized project run metadata."),
        ("project.runs.execute", ["project"], true, "Execute a project run."),
        ("project.runs.cancel", ["resource"], true, "Cancel an exact project run."),
        ("project.audit.read", ["project"], false, "Read the exact project audit stream."),
        ("rbac.role.assign", ["platform", "tenant", "project"], true, "Assign or revoke a role at one exact scope."),
        ("rbac.permission.grant", ["platform", "tenant", "project", "resource"], true, "Grant or revoke a permission at one exact scope."),
        ("rbac.catalog.read", ["platform", "tenant", "project"], false, "Read permission definitions available at the requested scope."),
        ("rbac.role.lifecycle", ["tenant", "project"], true, "Manage custom role lifecycle; disabled while custom roles are deferred."),
        ("access.bootstrap.company_admin", ["tenant"], true, "Run a separately verified tenant-specific first administrator process.")
    ];

    public static IReadOnlyList<PermissionDefinition> All { get; } = Items.Select(item => new PermissionDefinition
    {
        PermissionKey = item.Key,
        Version = 1,
        ResourceType = item.Key[..item.Key.LastIndexOf('.')],
        Action = item.Key[(item.Key.LastIndexOf('.') + 1)..],
        CompatibleScopes = item.Scopes,
        IsEnabled = !item.Approval && item.Key != "rbac.role.lifecycle" && item.Key != "access.bootstrap.company_admin",
        RequiresHumanApproval = item.Approval,
        Description = item.Description
    }).ToArray();
}
