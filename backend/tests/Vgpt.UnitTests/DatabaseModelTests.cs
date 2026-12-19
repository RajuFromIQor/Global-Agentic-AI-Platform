using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Text.Json;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.UnitTests;

public sealed class DatabaseModelTests
{
    private static VgptDbContext CreateContext() => new(new DbContextOptionsBuilder<VgptDbContext>().UseNpgsql("Host=localhost;Database=vgpt_model_only;Username=model;Password=not-used").Options);

    [Fact]
    public void Model_contains_exactly_the_twelve_approved_entities()
    {
        using var db=CreateContext();
        var entities=db.Model.GetEntityTypes().Select(x=>x.GetTableName()!).ToHashSet(StringComparer.Ordinal);
        Assert.Equal(12,entities.Count);
        Assert.Equal(new[] { "tenants","users","roles","tenant_memberships","tenant_membership_roles","projects","project_memberships","project_membership_roles","platform_role_assignments","role_permission_grants","audit_events","platform_audit_events" }.ToHashSet(StringComparer.Ordinal),entities);
    }

    [Fact]
    public void Approved_roles_are_seeded_once_with_the_approved_scopes()
    {
        using var db=CreateContext();
        var roles=db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(Role))!.GetSeedData().ToDictionary(x=>(string)x["Name"]!,x=>(string)x["Scope"]!);
        Assert.Equal(5,roles.Count);
        Assert.Equal("platform",roles["Platform Admin"]);
        Assert.Equal("tenant",roles["Company Admin"]);
        Assert.Equal("project",roles["Project Admin"]);
        Assert.Equal("project",roles["Project Member"]);
        Assert.Equal("project",roles["Viewer"]);
    }

    [Theory]
    [InlineData(EntityState.Modified)]
    [InlineData(EntityState.Deleted)]
    public void Audit_records_cannot_be_updated_or_deleted_through_the_context(EntityState state)
    {
        using var db=CreateContext();
        var row=new AuditEvent { Id=Guid.NewGuid(), TenantId=Guid.NewGuid(), ActorType="human", Action="test", ResourceType="unit", SafePayload="{}" };
        db.AuditEvents.Attach(row);
        db.Entry(row).State=state;
        Assert.Throws<InvalidOperationException>(()=>db.SaveChanges());
    }

    [Fact]
    public void Audit_events_keep_nullable_run_and_session_ids_without_foreign_keys()
    {
        using var db=CreateContext();
        var entity=db.Model.FindEntityType(typeof(AuditEvent))!;
        Assert.Contains(entity.GetProperties(),x=>x.Name==nameof(AuditEvent.RunId)&&x.IsNullable);
        Assert.Contains(entity.GetProperties(),x=>x.Name==nameof(AuditEvent.SessionId)&&x.IsNullable);
        Assert.DoesNotContain(entity.GetForeignKeys(),fk=>fk.Properties.Any(p=>p.Name is nameof(AuditEvent.RunId) or nameof(AuditEvent.SessionId)));
    }

    [Fact]
    public void Audit_payload_allowlist_discards_unrecognized_sensitive_fields()
    {
        var payload=AuditPayloadSanitizer.Serialize(new Dictionary<string,string?>
        {
            ["category"]="authentication_authorization",
            ["reasonCode"]="http_401",
            ["source"]="authorization: Bearer secret-token",
            ["password"]="example-secret",
            ["requestBody"]="private payload"
        });
        using var document=JsonDocument.Parse(payload);
        Assert.Equal(2,document.RootElement.EnumerateObject().Count());
        Assert.DoesNotContain("secret",payload,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("private payload",payload,StringComparison.OrdinalIgnoreCase);
    }
}
