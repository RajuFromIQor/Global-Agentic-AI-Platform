using Microsoft.EntityFrameworkCore;
using Vgpt.Api;
using Vgpt.Application;
using Vgpt.Infrastructure;

namespace Vgpt.UnitTests;

public sealed class RoleManagementCommandServiceTests
{
    private static VgptDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<VgptDbContext>().UseNpgsql("Host=127.0.0.1;Database=vgpt_model_only;Username=model;Password=not-used").Options);

    [Fact]
    public async Task Role_assignment_rejects_self_elevation_without_database_changes()
    {
        using var db = CreateContext();
        var audit = new CapturingAuditWriter();
        var permissions = new FixedPermissionEvaluator(new PermissionDecision(false, "unknown_or_disabled_permission"));
        var service = new RoleManagementCommandService(db, permissions, audit);
        var actor = Guid.NewGuid();

        var result = await service.AssignRoleAsync(actor, new RoleAssignmentCommand(
            Guid.Parse("10000000-0000-0000-0000-000000000004"), actor,
            new PermissionScope("project", Guid.NewGuid(), Guid.NewGuid())), CancellationToken.None);

        Assert.Equal(403, result.StatusCode);
        Assert.Equal("self_assignment_denied", result.Code);
        Assert.Empty(db.ChangeTracker.Entries());
        Assert.Single(audit.Events);
        Assert.Equal("rbac.role.assign.denied", audit.Events[0].Action);
        Assert.Equal("deny", audit.Events[0].Decision);
    }

    [Fact]
    public async Task Permission_grant_fails_closed_when_management_authority_is_unavailable()
    {
        using var db = CreateContext();
        var audit = new CapturingAuditWriter();
        var permissions = new FixedPermissionEvaluator(new PermissionDecision(false, "unknown_or_disabled_permission"));
        var service = new RoleManagementCommandService(db, permissions, audit);

        var result = await service.GrantPermissionAsync(Guid.NewGuid(), new RolePermissionGrantCommand(
            Guid.Parse("10000000-0000-0000-0000-000000000004"), "project.metadata.read", 1, "allow",
            new PermissionScope("project", Guid.NewGuid(), Guid.NewGuid())), CancellationToken.None);

        Assert.Equal(403, result.StatusCode);
        Assert.Empty(db.ChangeTracker.Entries());
        Assert.Single(audit.Events);
        Assert.Equal("rbac.permission.grant.denied", audit.Events[0].Action);
        Assert.Equal("deny", audit.Events[0].Decision);
    }

    private sealed class FixedPermissionEvaluator(PermissionDecision decision) : IPermissionEvaluator
    {
        public Task<PermissionDecision> EvaluateAsync(Guid userId, string permissionKey, PermissionScope scope, CancellationToken cancellationToken = default) => Task.FromResult(decision);
    }

    private sealed class CapturingAuditWriter : IAuditWriter
    {
        public List<AuditWrite> Events { get; } = [];
        public Task WriteAsync(AuditWrite entry, CancellationToken cancellationToken = default)
        {
            Events.Add(entry);
            return Task.CompletedTask;
        }
    }
}

