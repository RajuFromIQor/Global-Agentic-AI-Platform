using Microsoft.EntityFrameworkCore;
using Npgsql;
using Microsoft.Extensions.Configuration;
using Vgpt.Api;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.IntegrationTests;

public sealed class RoleManagementDatabaseTests
{
    [Fact]
    public async Task Database_backed_role_changes_fail_closed_without_approval_and_preserve_scope_isolation()
    {
        var databaseName = Environment.GetEnvironmentVariable("VGPT_RBAC_TEST_DATABASE");
        var username = Environment.GetEnvironmentVariable("VGPT_DB_USER");
        var password = Environment.GetEnvironmentVariable("VGPT_DB_PASSWORD");
        if (string.IsNullOrWhiteSpace(databaseName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw Xunit.Sdk.SkipException.ForSkip("Set VGPT_RBAC_TEST_DATABASE and the VGPT_DB_* variables to an isolated migrated test database.");
        if (!databaseName.StartsWith("vgpt_q04_test_", StringComparison.Ordinal))
            throw new InvalidOperationException("RBAC database tests require a dedicated vgpt_q04_test_* database.");

        var connection = new NpgsqlConnectionStringBuilder
        {
            Host = Environment.GetEnvironmentVariable("VGPT_DB_HOST") ?? "127.0.0.1",
            Port = int.TryParse(Environment.GetEnvironmentVariable("VGPT_DB_PORT"), out var port) ? port : 5432,
            Database = databaseName,
            Username = username,
            Password = password,
            IncludeErrorDetail = false,
        }.ConnectionString;
        var options = new DbContextOptionsBuilder<VgptDbContext>().UseNpgsql(connection).Options;
        var actorId = Guid.NewGuid();
        var targetId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        var reviewerTwoId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var projectA = Guid.NewGuid();
        var projectB = Guid.NewGuid();
        var actorTenantMembershipId = Guid.NewGuid();
        var targetTenantMembershipId = Guid.NewGuid();
        var actorProjectMembershipId = Guid.NewGuid();
        var targetProjectMembershipAId = Guid.NewGuid();
        var targetProjectMembershipBId = Guid.NewGuid();
        var reviewerTenantMembershipId = Guid.NewGuid();
        var reviewerProjectMembershipId = Guid.NewGuid();
        var projectAdminRoleId = Guid.Parse("10000000-0000-0000-0000-000000000003");
        var projectMemberRoleId = Guid.Parse("10000000-0000-0000-0000-000000000004");
        var now = DateTimeOffset.UtcNow;

        await using var db = new VgptDbContext(options);
        var pending = await db.Database.GetPendingMigrationsAsync();
        Assert.Empty(pending);
        Assert.True(await db.Database.CanConnectAsync());

        db.Tenants.Add(new Tenant { Id = tenantId, Name = $"RBAC test {tenantId:N}", CreatedAt = now, UpdatedAt = now });
        db.Users.AddRange(
            new User { Id = actorId, IdentityIssuer = "test://q04", IdentitySubject = actorId.ToString("D"), DisplayName = "RBAC test actor", Status = "active", CreatedAt = now, UpdatedAt = now },
            new User { Id = targetId, IdentityIssuer = "test://q04", IdentitySubject = targetId.ToString("D"), DisplayName = "RBAC test target", Status = "active", CreatedAt = now, UpdatedAt = now },
            new User { Id = reviewerId, IdentityIssuer = "test://q04", IdentitySubject = reviewerId.ToString("D"), DisplayName = "RBAC test reviewer", Status = "active", CreatedAt = now, UpdatedAt = now },
            new User { Id = reviewerTwoId, IdentityIssuer = "test://q04", IdentitySubject = reviewerTwoId.ToString("D"), DisplayName = "RBAC test reviewer two", Status = "active", CreatedAt = now, UpdatedAt = now });
        db.Projects.AddRange(
            new Project { Id = projectA, TenantId = tenantId, Name = $"RBAC project A {projectA:N}", Status = "active", CreatedAt = now, UpdatedAt = now },
            new Project { Id = projectB, TenantId = tenantId, Name = $"RBAC project B {projectB:N}", Status = "active", CreatedAt = now, UpdatedAt = now });
        db.TenantMemberships.AddRange(
            new TenantMembership { Id = actorTenantMembershipId, TenantId = tenantId, UserId = actorId, Status = "active", CreatedAt = now },
            new TenantMembership { Id = targetTenantMembershipId, TenantId = tenantId, UserId = targetId, Status = "active", CreatedAt = now },
            new TenantMembership { Id = reviewerTenantMembershipId, TenantId = tenantId, UserId = reviewerId, Status = "active", CreatedAt = now });
        db.ProjectMemberships.AddRange(
            new ProjectMembership { Id = actorProjectMembershipId, TenantId = tenantId, ProjectId = projectA, UserId = actorId, Status = "active", CreatedAt = now },
            new ProjectMembership { Id = targetProjectMembershipAId, TenantId = tenantId, ProjectId = projectA, UserId = targetId, Status = "active", CreatedAt = now },
            new ProjectMembership { Id = targetProjectMembershipBId, TenantId = tenantId, ProjectId = projectB, UserId = targetId, Status = "active", CreatedAt = now },
            new ProjectMembership { Id = reviewerProjectMembershipId, TenantId = tenantId, ProjectId = projectA, UserId = reviewerId, Status = "active", CreatedAt = now });
        db.ProjectMembershipRoles.Add(new ProjectMembershipRole { TenantId = tenantId, ProjectId = projectA, MembershipId = actorProjectMembershipId, RoleId = projectAdminRoleId, RoleScope = "project", AssignedByUserId = actorId, AssignedAt = now });
        db.ProjectMembershipRoles.Add(new ProjectMembershipRole { TenantId = tenantId, ProjectId = projectA, MembershipId = reviewerProjectMembershipId, RoleId = projectAdminRoleId, RoleScope = "project", AssignedByUserId = actorId, AssignedAt = now });
        db.RolePermissionGrants.AddRange(
            NewGrant(actorId, projectAdminRoleId, "rbac.role.assign", tenantId, projectA),
            NewGrant(actorId, projectAdminRoleId, "rbac.permission.grant", tenantId, projectA),
            NewGrant(actorId, projectAdminRoleId, "project.metadata.read", tenantId, projectA),
            NewGrant(actorId, projectAdminRoleId, "project.resources.read", tenantId, projectA));
        var platformAdminRoleId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        db.PlatformRoleAssignments.AddRange(
            new PlatformRoleAssignment { UserId = actorId, RoleId = platformAdminRoleId, RoleScope = "platform", AssignedByUserId = actorId, AssignedAt = now },
            new PlatformRoleAssignment { UserId = reviewerId, RoleId = platformAdminRoleId, RoleScope = "platform", AssignedByUserId = actorId, AssignedAt = now },
            new PlatformRoleAssignment { UserId = reviewerTwoId, RoleId = platformAdminRoleId, RoleScope = "platform", AssignedByUserId = actorId, AssignedAt = now });
        if (!await db.RolePermissionGrants.AnyAsync(x => x.RoleId == platformAdminRoleId && x.RoleScope == "platform" &&
                x.PermissionKey == "rbac.role.assign" && x.DefinitionVersion == 1 && x.Effect == "allow" &&
                x.ScopeType == "platform" && x.TenantId == null && x.ProjectId == null && x.RevokedAt == null))
        {
            db.RolePermissionGrants.Add(new RolePermissionGrant { Id = Guid.NewGuid(), RoleId = platformAdminRoleId, RoleScope = "platform", PermissionKey = "rbac.role.assign", DefinitionVersion = 1, Effect = "allow", ScopeType = "platform", GrantedByUserId = actorId, GrantedAt = now });
        }
        await db.SaveChangesAsync();

        var authorization = new PermissionAuthorizationService(db);
        var service = new RoleManagementCommandService(db, authorization, new AuditWriter(db));
        var scopeA = new PermissionScope("project", tenantId, projectA);
        var scopeB = new PermissionScope("project", tenantId, projectB);

        var allowedInAssignedProject = await authorization.EvaluateAsync(actorId, "project.metadata.read", scopeA);
        Assert.True(allowedInAssignedProject.Allowed);
        var deniedInOtherProject = await authorization.EvaluateAsync(actorId, "project.metadata.read", scopeB);
        Assert.False(deniedInOtherProject.Allowed);
        var resourceDecision = await authorization.EvaluateAsync(actorId, "project.resources.read",
            new PermissionScope("resource", tenantId, projectA, "project.resources", Guid.NewGuid().ToString("D")));
        Assert.False(resourceDecision.Allowed);
        Assert.Equal("resource_ownership_not_verified", resourceDecision.ReasonCode);

        var permissionGrant = await service.GrantPermissionAsync(actorId,
            new RolePermissionGrantCommand(projectMemberRoleId, "project.metadata.read", 1, "allow", scopeA), CancellationToken.None);
        Assert.Equal(403, permissionGrant.StatusCode);
        Assert.Equal("approval_mechanism_not_available", permissionGrant.Code);

        var assignment = await service.AssignRoleAsync(actorId,
            new RoleAssignmentCommand(projectMemberRoleId, targetId, scopeA), CancellationToken.None);
        Assert.Equal(403, assignment.StatusCode);
        Assert.Equal("approval_mechanism_not_available", assignment.Code);
        Assert.False((await authorization.EvaluateAsync(targetId, "project.metadata.read", scopeA)).Allowed);

        var crossProject = await service.AssignRoleAsync(actorId,
            new RoleAssignmentCommand(projectMemberRoleId, targetId, scopeB), CancellationToken.None);
        Assert.Equal(403, crossProject.StatusCode);
        Assert.False((await authorization.EvaluateAsync(targetId, "project.metadata.read", scopeB)).Allowed);

        var selfAssignment = await service.AssignRoleAsync(actorId,
            new RoleAssignmentCommand(projectAdminRoleId, actorId, scopeA), CancellationToken.None);
        Assert.Equal("self_assignment_denied", selfAssignment.Code);

        var bootstrap = new RoleManagementCommandService(db, new AllowPermissionEvaluator(), new AuditWriter(db));
        var companyAdminRoleId = Guid.Parse("10000000-0000-0000-0000-000000000002");
        var firstCompanyAdmin = await bootstrap.AssignRoleAsync(actorId,
            new RoleAssignmentCommand(companyAdminRoleId, targetId, new PermissionScope("tenant", tenantId)), CancellationToken.None);
        Assert.Equal(403, firstCompanyAdmin.StatusCode);
        Assert.Equal("company_admin_bootstrap_unverified", firstCompanyAdmin.Code);

        Assert.False(await db.RolePermissionGrants.AnyAsync(x => x.RoleId == projectMemberRoleId && x.TenantId == tenantId && x.ProjectId == projectA && x.RevokedAt == null));
        Assert.False(await db.ProjectMembershipRoles.AnyAsync(x => x.MembershipId == targetProjectMembershipAId && x.RoleId == projectMemberRoleId));
        Assert.False(await db.ProjectMembershipRoles.AnyAsync(x => x.MembershipId == targetProjectMembershipBId && x.RoleId == projectMemberRoleId));
        Assert.False(await db.TenantMembershipRoles.AnyAsync(x => x.MembershipId == targetTenantMembershipId && x.RoleId == companyAdminRoleId));
        var tenantAudit = await db.AuditEvents.AsNoTracking()
            .Where(x => x.ActorUserId == actorId && x.Action == "rbac.role.assign.denied" && x.ProjectId == projectB)
            .OrderByDescending(x => x.OccurredAt)
            .FirstAsync();
        Assert.Equal(tenantId, tenantAudit.TenantId);
        Assert.False(string.IsNullOrWhiteSpace(tenantAudit.CorrelationId));
        using var auditPayload = System.Text.Json.JsonDocument.Parse(tenantAudit.SafePayload);
        Assert.Equal("project", auditPayload.RootElement.GetProperty("scopeType").GetString());
        Assert.Equal(projectB.ToString("D"), auditPayload.RootElement.GetProperty("projectId").GetString());
        Assert.Equal(targetId.ToString("D"), auditPayload.RootElement.GetProperty("targetUserId").GetString());

        var approvals = new ApprovalWorkflowService(db, new AuditWriter(db));
        var approval = await approvals.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.assign", scopeA, "Assign project member role", targetId, projectMemberRoleId),
            "integration-approval-create", CancellationToken.None);
        Assert.Equal(201, approval.StatusCode);
        Assert.NotNull(approval.Id);
        Assert.Equal("approval_pending", approval.Code);
        Assert.Equal(403, (await approvals.DecideAsync(actorId, approval.Id!.Value,
            new ApprovalDecisionCommand("approved", null, "self-review"), CancellationToken.None)).StatusCode);
        Assert.Equal(403, (await approvals.DecideAsync(targetId, approval.Id.Value,
            new ApprovalDecisionCommand("approved", null, "target-review"), CancellationToken.None)).StatusCode);
        Assert.Equal(403, (await approvals.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.assign", scopeB, "Cross-project request", targetId, projectMemberRoleId),
            "cross-project-request", CancellationToken.None)).StatusCode);
        var decision = await approvals.DecideAsync(reviewerId, approval.Id.Value,
            new ApprovalDecisionCommand("approved", null, "eligible-reviewer"), CancellationToken.None);
        Assert.Equal(200, decision.StatusCode);
        Assert.Equal("approved", decision.Code);
        Assert.Equal(409, (await approvals.DecideAsync(reviewerId, approval.Id.Value,
            new ApprovalDecisionCommand("approved", null, "replay"), CancellationToken.None)).StatusCode);
        Assert.False(await db.ProjectMembershipRoles.AnyAsync(x => x.MembershipId == targetProjectMembershipAId && x.RoleId == projectMemberRoleId));
        Assert.Equal(503, (await approvals.ExecuteApprovedAsync(actorId, approval.Id.Value, CancellationToken.None)).StatusCode);
        var enabledConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Q04:PrivilegedExecutionEnabled"] = "true",
            ["Q11:AuthorityConfigurationEstablished"] = "true",
        }).Build();
        var enabled = new ApprovalWorkflowService(db, new AuditWriter(db), enabledConfig);

        Assert.True(await authorization.OwnsProjectAsync(tenantId,projectA));
        Assert.False(await authorization.OwnsProjectAsync(Guid.NewGuid(),projectA));
        var init = new ApprovalRequestCommand("access.bootstrap.company_admin", new PermissionScope("tenant",tenantId), "Initial administrator", targetId,companyAdminRoleId);
        Assert.Equal(403,(await enabled.CreateAsync(actorId,init,"unverified",default)).StatusCode);
        var trusted = new ApprovalWorkflowService(db,new AuditWriter(db),enabledConfig,new FixtureProof(tenantId,targetId,actorId,reviewerId));
        var start = await trusted.CreateAsync(actorId,init,"bootstrap",default);
        Assert.Equal(201,start.StatusCode);
        Assert.Equal(409,(await trusted.ExecuteApprovedAsync(actorId,start.Id!.Value,default)).StatusCode);
        Assert.Equal("approved",(await trusted.DecideAsync(reviewerId,start.Id.Value,new("approved",null,null),default)).Code);
        Assert.Equal(403,(await enabled.ExecuteApprovedAsync(actorId,start.Id.Value,default)).StatusCode);
        Assert.Equal(200,(await trusted.ExecuteApprovedAsync(actorId,start.Id.Value,default)).StatusCode);
        Assert.True(await db.TenantMembershipRoles.AnyAsync(a=>a.MembershipId==targetTenantMembershipId && a.RoleId==companyAdminRoleId));

        // The only active Company Admin in a tenant must not be directly revoked.
        var lastAdminRevoke = await bootstrap.RevokeRoleAsync(actorId,
            new RoleAssignmentCommand(companyAdminRoleId, targetId, new PermissionScope("tenant", tenantId)),
            CancellationToken.None);
        Assert.Equal(409, lastAdminRevoke.StatusCode);
        Assert.Equal("last_active_company_admin_protected", lastAdminRevoke.Code);
        Assert.True(await db.TenantMembershipRoles.AnyAsync(a =>
            a.MembershipId == targetTenantMembershipId &&
            a.RoleId == companyAdminRoleId &&
            a.RoleScope == "tenant"));
        Assert.Equal(403,(await trusted.CreateAsync(actorId,init,"repeat",default)).StatusCode);
        var cancelled = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.assign", scopeA, "Cancel lifecycle test", targetId, projectMemberRoleId),
            "integration-cancel", CancellationToken.None);
        Assert.Equal(200, (await enabled.CancelAsync(actorId, cancelled.Id!.Value, "No longer needed", CancellationToken.None)).StatusCode);
        Assert.Equal("cancelled", await db.ApprovalRequests.Where(x => x.Id == cancelled.Id).Select(x => x.Status).SingleAsync());
        var rejected = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.assign", scopeA, "Reject lifecycle test", targetId, projectMemberRoleId),
            "integration-reject", CancellationToken.None);
        Assert.Equal(200, (await enabled.DecideAsync(reviewerId, rejected.Id!.Value,
            new ApprovalDecisionCommand("rejected", "Not authorized for this test request", null), CancellationToken.None)).StatusCode);
        Assert.Equal("rejected", await db.ApprovalRequests.Where(x => x.Id == rejected.Id).Select(x => x.Status).SingleAsync());
        var expired = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.assign", scopeA, "Expire lifecycle test", targetId, projectMemberRoleId),
            "integration-expire", CancellationToken.None);
        var old = DateTimeOffset.UtcNow;
        var expiredRow = await db.ApprovalRequests.SingleAsync(x => x.Id == expired.Id);
        expiredRow.RequestedAt = old.AddHours(-2);
        expiredRow.ExpiresAt = old.AddHours(-1);
        await db.SaveChangesAsync();
        Assert.Equal(409, (await enabled.DecideAsync(reviewerId, expired.Id!.Value,
            new ApprovalDecisionCommand("approved", null, null), CancellationToken.None)).StatusCode);
        Assert.Equal("expired", await db.ApprovalRequests.Where(x => x.Id == expired.Id).Select(x => x.Status).SingleAsync());
        var assignRequest = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.assign", scopeA, "Approved role assignment", targetId, projectMemberRoleId),
            "integration-assign", CancellationToken.None);
        Assert.Equal(201, assignRequest.StatusCode);
        Assert.Equal("approved", (await enabled.DecideAsync(reviewerId, assignRequest.Id!.Value,
            new ApprovalDecisionCommand("approved", null, "eligible reviewer"), CancellationToken.None)).Code);
        await using var competingDb = new VgptDbContext(options);
        var competingExecutor = new ApprovalWorkflowService(competingDb, new AuditWriter(competingDb), enabledConfig);
        var concurrentResults = await Task.WhenAll(
            enabled.ExecuteApprovedAsync(actorId, assignRequest.Id.Value, CancellationToken.None),
            competingExecutor.ExecuteApprovedAsync(actorId, assignRequest.Id.Value, CancellationToken.None));
        Assert.Single(concurrentResults, x => x.StatusCode == 200);
        Assert.Single(concurrentResults, x => x.StatusCode == 409);
        Assert.True(await db.ProjectMembershipRoles.AnyAsync(x => x.MembershipId == targetProjectMembershipAId && x.RoleId == projectMemberRoleId));
        Assert.Equal(409, (await enabled.ExecuteApprovedAsync(actorId, assignRequest.Id.Value, CancellationToken.None)).StatusCode);

        var grantRequest = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.permission.grant", scopeA, "Approved permission grant", targetId, projectMemberRoleId, "project.metadata.read", 1, "allow"),
            "integration-grant", CancellationToken.None);
        Assert.Equal(201, grantRequest.StatusCode);
        Assert.Equal("approved", (await enabled.DecideAsync(reviewerId, grantRequest.Id!.Value,
            new ApprovalDecisionCommand("approved", null, "eligible reviewer"), CancellationToken.None)).Code);
        Assert.Equal(200, (await enabled.ExecuteApprovedAsync(actorId, grantRequest.Id.Value, CancellationToken.None)).StatusCode);
        var persistedGrant = await db.RolePermissionGrants.SingleAsync(x => x.RoleId == projectMemberRoleId && x.TenantId == tenantId && x.ProjectId == projectA && x.PermissionKey == "project.metadata.read" && x.RevokedAt == null);

        var revokeGrantRequest = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.permission.revoke", scopeA, "Approved permission revocation", targetId, projectMemberRoleId, "project.metadata.read", 1, "allow", persistedGrant.Id),
            "integration-revoke-grant", CancellationToken.None);
        Assert.Equal(201, revokeGrantRequest.StatusCode);
        Assert.Equal("approved", (await enabled.DecideAsync(reviewerId, revokeGrantRequest.Id!.Value,
            new ApprovalDecisionCommand("approved", null, "eligible reviewer"), CancellationToken.None)).Code);
        Assert.Equal(200, (await enabled.ExecuteApprovedAsync(actorId, revokeGrantRequest.Id.Value, CancellationToken.None)).StatusCode);
        Assert.NotNull((await db.RolePermissionGrants.SingleAsync(x => x.Id == persistedGrant.Id)).RevokedAt);

        var revokeRoleRequest = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.revoke", scopeA, "Approved role revocation", targetId, projectMemberRoleId),
            "integration-revoke-role", CancellationToken.None);
        Assert.Equal(201, revokeRoleRequest.StatusCode);
        Assert.Equal("approved", (await enabled.DecideAsync(reviewerId, revokeRoleRequest.Id!.Value,
            new ApprovalDecisionCommand("approved", null, "eligible reviewer"), CancellationToken.None)).Code);
        Assert.Equal(200, (await enabled.ExecuteApprovedAsync(actorId, revokeRoleRequest.Id.Value, CancellationToken.None)).StatusCode);
        Assert.False(await db.ProjectMembershipRoles.AnyAsync(x => x.MembershipId == targetProjectMembershipAId && x.RoleId == projectMemberRoleId));
        Assert.True(await db.AuditEvents.AnyAsync(x => x.ActorUserId == actorId && x.Action == "approval.operation.executed" && x.ProjectId == projectA));

        var platformRequest = await enabled.CreateAsync(actorId,
            new ApprovalRequestCommand("rbac.role.assign", new PermissionScope("platform"), "Two-reviewer platform assignment", targetId, platformAdminRoleId),
            "integration-platform-two-reviewers", CancellationToken.None);
        Assert.Equal("pending", (await enabled.DecideAsync(reviewerId, platformRequest.Id!.Value,
            new ApprovalDecisionCommand("approved", null, null), CancellationToken.None)).Code);
        Assert.Equal(409, (await enabled.ExecuteApprovedAsync(actorId, platformRequest.Id.Value, CancellationToken.None)).StatusCode);
        Assert.Equal("approved", (await enabled.DecideAsync(reviewerTwoId, platformRequest.Id.Value,
            new ApprovalDecisionCommand("approved", null, null), CancellationToken.None)).Code);
        Assert.Equal(200, (await enabled.ExecuteApprovedAsync(actorId, platformRequest.Id.Value, CancellationToken.None)).StatusCode);
        Assert.True(await db.PlatformRoleAssignments.AnyAsync(x => x.UserId == targetId && x.RoleId == platformAdminRoleId));
        Assert.True(await db.PlatformAuditEvents.AnyAsync(x => x.ActorUserId == actorId && x.Action == "approval.operation.executed"));
    }

    private sealed class FixtureProof(Guid tenant, Guid target, Guid actor, Guid reviewer) : IBootstrapEvidence
    {
        public Task<bool> VerifiedAsync(Guid t, Guid u, CancellationToken ct) => Task.FromResult(t == tenant && u == target);
        public Task<bool> AuthorizedAsync(Guid t, Guid u, bool review, CancellationToken ct) => Task.FromResult(t == tenant && u == (review ? reviewer : actor));
    }

    private static RolePermissionGrant NewGrant(Guid actorId, Guid roleId, string permissionKey, Guid tenantId, Guid projectId) => new()
    {
        Id = Guid.NewGuid(), RoleId = roleId, RoleScope = "project", PermissionKey = permissionKey, DefinitionVersion = 1,
        Effect = "allow", ScopeType = "project", TenantId = tenantId, ProjectId = projectId, GrantedByUserId = actorId, GrantedAt = DateTimeOffset.UtcNow,
    };

    private sealed class AllowPermissionEvaluator : IPermissionEvaluator
    {
        public Task<PermissionDecision> EvaluateAsync(Guid userId, string permissionKey, PermissionScope scope, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PermissionDecision(true, "test_fixture_authority"));
    }
}

