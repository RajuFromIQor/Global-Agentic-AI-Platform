using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Vgpt.Application;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.SecurityTests;

public sealed class AuditStreamBoundaryTests
{
    // Inspect the writer's actual pending rows without opening a database connection.
    private sealed class CaptureOnly : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(0));
    }

    [Theory]
    [InlineData("human")]
    [InlineData("system")]
    [InlineData("service")]
    [InlineData("workload")]
    public async Task TargetTenantDoesNotMergePlatformAndProjectEvidence(string actor)
    {
        using var db = new VgptDbContext(new DbContextOptionsBuilder<VgptDbContext>()
            .UseNpgsql().AddInterceptors(new CaptureOnly()).Options);
        var writer = new AuditWriter(db);
        var tenant = Guid.NewGuid();
        var project = Guid.NewGuid();
        var correlation = Guid.NewGuid().ToString();
        var entry = new AuditWrite("platform", tenant, null, null, actor, "read", "audit",
            null, "deny", "failed", correlation, null, null, new Dictionary<string, string?>());
        await writer.WriteAsync(entry);
        Assert.Empty(db.ChangeTracker.Entries<AuditEvent>());
        await writer.WriteAsync(entry with { Stream = "tenant", ProjectId = project });
        var global = Assert.Single(db.ChangeTracker.Entries<PlatformAuditEvent>()).Entity;
        var local = Assert.Single(db.ChangeTracker.Entries<AuditEvent>()).Entity;
        Assert.Equal(tenant, global.TargetTenantId);
        Assert.Equal(tenant, local.TenantId);
        Assert.Equal(project, local.ProjectId);
        Assert.Equal((actor, correlation, "deny", "failed"),
            (global.ActorType, global.CorrelationId, global.Decision, global.Outcome));
        Assert.Equal((actor, correlation, "deny", "failed"),
            (local.ActorType, local.CorrelationId, local.Decision, local.Outcome));
    }
}
