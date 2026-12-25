using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Vgpt.Domain;
using Vgpt.Infrastructure;
using Vgpt.Api;

namespace Vgpt.SecurityTests;

public sealed class MultiTenantAuthorizationModelTests
{
    private static VgptDbContext CreateContext() => new(new DbContextOptionsBuilder<VgptDbContext>().UseNpgsql("Host=localhost;Database=vgpt_model_only;Username=model;Password=not-used").Options);

    [Fact]
    public void Membership_role_assignments_enforce_their_own_scope()
    {
        using var db=CreateContext();
        var model=db.GetService<IDesignTimeModel>().Model;
        var tenantRole=model.FindEntityType(typeof(TenantMembershipRole))!;
        var projectRole=model.FindEntityType(typeof(ProjectMembershipRole))!;
        var platformRole=model.FindEntityType(typeof(PlatformRoleAssignment))!;
        Assert.Contains(tenantRole.GetCheckConstraints(),x=>x.Sql=="role_scope='tenant'");
        Assert.Contains(projectRole.GetCheckConstraints(),x=>x.Sql=="role_scope='project'");
        Assert.Contains(platformRole.GetCheckConstraints(),x=>x.Sql=="role_scope='platform'");
    }

    [Fact]
    public void Project_membership_foreign_keys_carry_tenant_and_project_scope()
    {
        using var db=CreateContext();
        var entity=db.Model.FindEntityType(typeof(ProjectMembership))!;
        Assert.Contains(entity.GetForeignKeys(),fk=>fk.Properties.Select(x=>x.Name).SequenceEqual(new[]{nameof(ProjectMembership.TenantId),nameof(ProjectMembership.ProjectId)}));
        Assert.Contains(entity.GetForeignKeys(),fk=>fk.Properties.Select(x=>x.Name).SequenceEqual(new[]{nameof(ProjectMembership.TenantId),nameof(ProjectMembership.UserId)}));
    }

    [Fact]
    public void No_unapproved_permission_grants_are_seeded()
    {
        using var db=CreateContext();
        Assert.Empty(db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(RolePermissionGrant))!.GetSeedData());
    }

    [Fact]
    public void Permission_definitions_are_seeded_without_role_grants()
    {
        using var db = CreateContext();
        var model = db.GetService<IDesignTimeModel>().Model;
        var definitions = model.FindEntityType(typeof(PermissionDefinition))!.GetSeedData().ToArray();
        Assert.Equal(28, definitions.Length);
        Assert.All(definitions, row => Assert.Equal(1, (int)row[nameof(PermissionDefinition.Version)]!));
        Assert.Empty(model.FindEntityType(typeof(RolePermissionGrant))!.GetSeedData());
    }

    [Fact]
    public void Permission_grants_reference_scoped_roles_and_versioned_definitions()
    {
        using var db = CreateContext();
        var grants = db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(RolePermissionGrant))!;
        Assert.Contains(grants.GetForeignKeys(), fk => fk.Properties.Select(x => x.Name).SequenceEqual(new[] { nameof(RolePermissionGrant.RoleId), nameof(RolePermissionGrant.RoleScope) }));
        Assert.Contains(grants.GetForeignKeys(), fk => fk.Properties.Select(x => x.Name).SequenceEqual(new[] { nameof(RolePermissionGrant.PermissionKey), nameof(RolePermissionGrant.DefinitionVersion) }));
        Assert.Contains(grants.GetCheckConstraints(), x => x.Name == "role_permission_grants_effect_ck");
        Assert.Contains(grants.GetIndexes(), x => x.GetDatabaseName() == "role_permission_grants_active_uq" && x.IsUnique && x.GetFilter() == "revoked_at IS NULL");
    }

    [Fact]
    public void Sensitive_catalog_entries_fail_closed_until_human_approval_exists()
    {
        using var db = CreateContext();
        var definitions = db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(PermissionDefinition))!.GetSeedData();
        var protectedDefinitions = definitions.Where(row => (bool)row[nameof(PermissionDefinition.RequiresHumanApproval)]!).ToArray();
        Assert.NotEmpty(protectedDefinitions);
        Assert.All(protectedDefinitions, row => Assert.Equal(false, row[nameof(PermissionDefinition.IsEnabled)]));
        Assert.DoesNotContain(definitions, row => (string)row[nameof(PermissionDefinition.PermissionKey)]! == "access.bootstrap.company_admin" && (bool)row[nameof(PermissionDefinition.IsEnabled)]!);
    }

    [Fact]
    public void Role_catalogue_seed_contains_only_the_five_approved_scoped_roles()
    {
        using var db = CreateContext();
        var roles = db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(Role))!.GetSeedData()
            .Select(seed => new
            {
                Id = (Guid)seed[nameof(Role.Id)]!,
                Name = (string)seed[nameof(Role.Name)]!,
                Scope = (string)seed[nameof(Role.Scope)]!,
            })
            .OrderBy(role => role.Id)
            .ToArray();

        Assert.Collection(roles,
            role => Assert.Equal((Guid.Parse("10000000-0000-0000-0000-000000000001"), "Platform Admin", "platform"), (role.Id, role.Name, role.Scope)),
            role => Assert.Equal((Guid.Parse("10000000-0000-0000-0000-000000000002"), "Company Admin", "tenant"), (role.Id, role.Name, role.Scope)),
            role => Assert.Equal((Guid.Parse("10000000-0000-0000-0000-000000000003"), "Project Admin", "project"), (role.Id, role.Name, role.Scope)),
            role => Assert.Equal((Guid.Parse("10000000-0000-0000-0000-000000000004"), "Project Member", "project"), (role.Id, role.Name, role.Scope)),
            role => Assert.Equal((Guid.Parse("10000000-0000-0000-0000-000000000005"), "Viewer", "project"), (role.Id, role.Name, role.Scope)));
    }

    [Fact]
    public void Expired_local_session_is_rejected_and_removed()
    {
        var sessions = new LocalDevelopmentSessionStore();
        var sessionId = sessions.Add(new LocalDevelopmentSession(Guid.NewGuid(), "opaque-test-token", DateTimeOffset.UtcNow.AddMinutes(-1)));

        Assert.False(sessions.TryGet(sessionId, out _));
        Assert.False(sessions.TryGet(sessionId, out _));
    }
}
