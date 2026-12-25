using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vgpt.Api;
using Vgpt.Application;
using Vgpt.Infrastructure;

namespace Vgpt.IntegrationTests;

public sealed class AgentBoundaryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public void ControlPlaneDoesNotExposeDirectWorkerOrToolDispatch()
    {
        var routes = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>().Select(e => e.RoutePattern.RawText!).ToArray();
        Assert.Contains("/api/projects", routes);
        string[] executionSegments = ["agent", "agents", "workers", "tools", "mcp", "orchestrator", "workflows", "runs"];
        foreach (var route in routes)
            Assert.False(route.Split('/').Intersect(executionSegments, StringComparer.OrdinalIgnoreCase).Any(),
                $"Review the control-plane authorization and dispatch boundary before exposing {route}");
    }

    [Theory]
    [InlineData("project.runs.execute", "project")]
    [InlineData("project.runs.cancel", "resource")]
    public void RunMutationsAreProtectedAndHaveOneExactScope(string key, string scope)
    {
        var definition = Assert.Single(PermissionDefinitionCatalog.All, d => d.PermissionKey == key);
        Assert.Equal(scope, Assert.Single(definition.CompatibleScopes));
        Assert.True(definition.RequiresHumanApproval);
    }

    [Theory]
    [InlineData("project.runs.execute", "project", false, true)]
    [InlineData("project.runs.execute", "project", true, false)]
    [InlineData("project.runs.cancel", "resource", true, true)]
    public async Task IncompleteRunScopeIsDeniedBeforeStorageAccess(string key, string scope, bool tenant, bool project)
    {
        using var services = factory.Services.CreateScope();
        var evaluator = services.ServiceProvider.GetRequiredService<PermissionAuthorizationService>();
        var decision = await evaluator.EvaluateAsync(Guid.NewGuid(), key,
            new PermissionScope(scope, tenant ? Guid.NewGuid() : null, project ? Guid.NewGuid() : null));
        Assert.False(decision.Allowed);
        Assert.Equal("invalid_scope", decision.ReasonCode);
    }

    [Fact]
    public async Task MissingTenantCannotPersistWorkloadAuditOrRunState()
    {
        using var services = factory.Services.CreateScope();
        var db = services.ServiceProvider.GetRequiredService<VgptDbContext>();
        var audit = new AuditWriter(db);
        var entry = new AuditWrite("tenant", null, Guid.NewGuid(), null, "workload", "execute",
            "run", null, "deny", "failed", Guid.NewGuid().ToString(), Guid.NewGuid(), Guid.NewGuid(),
            new Dictionary<string, string?>());
        await Assert.ThrowsAsync<ArgumentException>(() => audit.WriteAsync(entry));
        Assert.Empty(db.ChangeTracker.Entries());
    }

    [Fact]
    public void AuditMetadataExcludesConversationToolAndRecoveryContent()
    {
        foreach (var field in new[] { "conversation", "prompt", "toolArguments", "toolOutput", "checkpoint", "exception", "credential" })
            Assert.Equal("{}", AuditPayloadSanitizer.Serialize(new Dictionary<string, string?> { [field] = "private" }));
    }
}
