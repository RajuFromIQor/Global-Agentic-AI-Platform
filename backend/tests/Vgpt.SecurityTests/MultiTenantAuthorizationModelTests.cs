using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Vgpt.Domain;
using Vgpt.Infrastructure;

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
}
