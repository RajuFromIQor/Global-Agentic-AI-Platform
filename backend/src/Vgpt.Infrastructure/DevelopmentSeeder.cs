using Microsoft.EntityFrameworkCore;
using Vgpt.Domain;

namespace Vgpt.Infrastructure;

public static class DevelopmentSeeder
{
    public static readonly Guid TenantId=Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid ProjectId=Guid.Parse("20000000-0000-0000-0000-000000000002");
    public static async Task SeedAsync(VgptDbContext db, CancellationToken ct=default)
    {
        if(!await db.Tenants.AnyAsync(x=>x.Id==TenantId,ct)) db.Tenants.Add(new Tenant { Id=TenantId,Name="vGPT Development",Status="active",CreatedAt=DateTimeOffset.UtcNow,UpdatedAt=DateTimeOffset.UtcNow });
        if(!await db.Projects.AnyAsync(x=>x.Id==ProjectId,ct)) db.Projects.Add(new Project { Id=ProjectId,TenantId=TenantId,Name="Sandbox",Description="Local development project",ProjectType="Development",TechnologyStack=[],Environment="Development",Status="active",CreatedAt=DateTimeOffset.UtcNow,UpdatedAt=DateTimeOffset.UtcNow });
        await db.SaveChangesAsync(ct);
    }
}
