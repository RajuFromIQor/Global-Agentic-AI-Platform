using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vgpt.Domain;
using Vgpt.Infrastructure;

// Synthetic, non-authenticating fixtures for a dedicated Q-04 test database only.
var database = Environment.GetEnvironmentVariable("VGPT_RBAC_TEST_DATABASE");
var configuredName = Environment.GetEnvironmentVariable("VGPT_DB_NAME");
var username = Environment.GetEnvironmentVariable("VGPT_DB_USER");
var password = Environment.GetEnvironmentVariable("VGPT_DB_PASSWORD");
if (string.IsNullOrWhiteSpace(database) || !database.StartsWith("vgpt_q04_test_", StringComparison.Ordinal) ||
    database == "vgpt_dev" || configuredName != database || string.IsNullOrWhiteSpace(username) ||
    string.IsNullOrWhiteSpace(password))
{
    Console.Error.WriteLine("Refusing to seed: set matching VGPT_RBAC_TEST_DATABASE and VGPT_DB_NAME to a dedicated vgpt_q04_test_* database, plus process-only VGPT_DB_USER and VGPT_DB_PASSWORD.");
    return 2;
}

var connection = new NpgsqlConnectionStringBuilder
{
    Host = Environment.GetEnvironmentVariable("VGPT_DB_HOST") ?? "127.0.0.1",
    Port = int.TryParse(Environment.GetEnvironmentVariable("VGPT_DB_PORT"), out var port) ? port : 5432,
    Database = database, Username = username, Password = password,
    IncludeErrorDetail = false
};
if (connection.Host is not ("127.0.0.1" or "localhost") || connection.Port != 5432)
{
    Console.Error.WriteLine("Refusing to seed: the target must be the local PostgreSQL test instance on port 5432.");
    return 2;
}
var options = new DbContextOptionsBuilder<VgptDbContext>().UseNpgsql(connection.ConnectionString).Options;
await using var db = new VgptDbContext(options);
try
{
    if (!await db.Database.CanConnectAsync() || await db.Database.GetPendingMigrationsAsync() is { } pending && pending.Any())
    {
        Console.Error.WriteLine("Refusing to seed: the isolated database is unavailable or not fully migrated.");
        return 3;
    }
    await db.Database.OpenConnectionAsync();
    await using (var command = db.Database.GetDbConnection().CreateCommand())
    {
        command.CommandText = "SELECT current_database()";
        if (!string.Equals((string?)await command.ExecuteScalarAsync(), database, StringComparison.Ordinal))
        {
            Console.Error.WriteLine("Refusing to seed: connected database identity does not match the requested test database.");
            return 3;
        }
    }

    var expectedRoles = new[] { "Platform Admin", "Company Admin", "Project Admin", "Project Member", "Viewer" };
    var roles = await db.Roles.AsNoTracking().ToDictionaryAsync(x => x.Name);
    var definitions = await db.PermissionDefinitions.AsNoTracking().ToDictionaryAsync(x => x.PermissionKey);
    if (expectedRoles.Any(x => !roles.ContainsKey(x)) || PermissionDefinitionCatalog.All.Any(x => !definitions.ContainsKey(x.PermissionKey)))
    {
        Console.Error.WriteLine("Refusing to seed: role or permission catalogue differs from the current EF Core model.");
        return 3;
    }

    await using var tx = await db.Database.BeginTransactionAsync();
    var now = DateTimeOffset.UtcNow;
    Guid Id(string key)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes("vgpt-q04-realistic-fixture-v1:" + key));
        return new Guid(bytes.AsSpan(0, 16));
    }
    var tenants = new[] { "Northstar Insurance", "Harbor Commerce", "Cedar Health", "Quiet Holdings" };
    for (var i = 0; i < tenants.Length; i++)
    {
        var key = $"tenant:{i}";
        var fixtureId = Id(key);
        if (!await db.Tenants.AnyAsync(x => x.Id == fixtureId))
            db.Tenants.Add(new Tenant { Id = Id(key), Name = tenants[i] + " [synthetic test]", Status = "active", CreatedAt = now, UpdatedAt = now });
    }
    await db.SaveChangesAsync();
    for (var i = 0; i < 9; i++)
    {
        var tenant = Id($"tenant:{i % 3}");
        var projectId = Id($"project:{i}");
        if (!await db.Projects.AnyAsync(x => x.Id == projectId))
            db.Projects.Add(new Project { Id = Id($"project:{i}"), TenantId = tenant,
                Name = $"{new[] { "Claims", "Commerce", "Care" }[i % 3]} Workspace {i / 3 + 1} [synthetic test]",
                Description = "Synthetic Q-04 access fixture", Environment = i % 2 == 0 ? "Test" : "Staging",
                ProjectType = "Test", Status = i == 8 ? "draft" : "active", CreatedAt = now, UpdatedAt = now });
    }
    await db.SaveChangesAsync();
    for (var i = 0; i < 64; i++)
    {
        var id = Id($"user:{i}");
        var existing = await db.Users.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.IdentityIssuer, x.IdentitySubject }).SingleOrDefaultAsync();
        if (existing is not null && (existing.IdentityIssuer != "vgpt-synthetic-fixture" || existing.IdentitySubject != $"fixture-user-{i}"))
            throw new InvalidOperationException("Synthetic fixture identity collision; no records changed.");
        if (existing is null)
            db.Users.Add(new User { Id = id, IdentityIssuer = "vgpt-synthetic-fixture", IdentitySubject = $"fixture-user-{i}",
                DisplayName = $"Test Person {i + 1:00}", Email = $"person{i + 1:00}@q04-fixture.invalid",
                Status = i is 62 or 63 ? "disabled" : "active", CreatedAt = now, UpdatedAt = now });
    }
    await db.SaveChangesAsync();
    // Deliberately no DevelopmentUserCredential rows: these identities cannot sign in.
    for (var i = 0; i < 60; i++)
    {
        if (i is 57 or 58 or 59) continue; // users with no company membership
        var primary = i % 3;
        var companyIds = i % 10 == 0 ? new[] { primary, (primary + 1) % 3 } : new[] { primary };
        foreach (var company in companyIds)
        {
            var tenantId = Id($"tenant:{company}");
            var membershipId = Id($"tenant-membership:{i}:{company}");
            if (!await db.TenantMemberships.AnyAsync(x => x.Id == membershipId))
                db.TenantMemberships.Add(new TenantMembership { Id = membershipId, TenantId = tenantId, UserId = Id($"user:{i}"),
                    Status = i == 56 ? "suspended" : "active", CreatedAt = now });
        }
    }
    await db.SaveChangesAsync();
    for (var i = 0; i < 54; i++)
    {
        var company = i % 3;
        var tenantId = Id($"tenant:{company}");
        var projectIndices = i % 7 == 0 ? new[] { company, company + 3 } : new[] { company };
        foreach (var project in projectIndices)
        {
            var membershipId = Id($"project-membership:{i}:{project}");
            if (!await db.ProjectMemberships.AnyAsync(x => x.Id == membershipId))
                db.ProjectMemberships.Add(new ProjectMembership { Id = membershipId, TenantId = tenantId,
                    ProjectId = Id($"project:{project}"), UserId = Id($"user:{i}"), Status = "active", CreatedAt = now });
        }
    }
    await db.SaveChangesAsync();
    for (var i = 0; i < 54; i++)
    {
        var projectIndices = i % 7 == 0 ? new[] { i % 3, i % 3 + 3 } : new[] { i % 3 };
        foreach (var project in projectIndices)
        {
            var membershipId = Id($"project-membership:{i}:{project}");
            var role = i % 4 == 0 ? roles["Project Admin"] : i % 4 == 1 ? roles["Project Member"] : roles["Viewer"];
            if (!await db.ProjectMembershipRoles.AnyAsync(x => x.MembershipId == membershipId && x.RoleId == role.Id))
                db.ProjectMembershipRoles.Add(new ProjectMembershipRole { TenantId = Id($"tenant:{i % 3}"), ProjectId = Id($"project:{project}"),
                    MembershipId = membershipId, RoleId = role.Id, RoleScope = "project", AssignedAt = now });
        }
        if (i % 6 == 0)
        {
            var tenantId = Id($"tenant:{i % 3}");
            var membershipId = Id($"tenant-membership:{i}:{i % 3}");
            var role = roles["Company Admin"];
            if (!await db.TenantMembershipRoles.AnyAsync(x => x.MembershipId == membershipId && x.RoleId == role.Id))
                db.TenantMembershipRoles.Add(new TenantMembershipRole { TenantId = tenantId, MembershipId = membershipId,
                    RoleId = role.Id, RoleScope = "tenant", AssignedAt = now });
        }
    }
    await db.SaveChangesAsync();
    var platformAdminId = roles["Platform Admin"].Id;
    var platformActorId = Id("user:0");
    if (!await db.PlatformRoleAssignments.AnyAsync(x => x.UserId == platformActorId && x.RoleId == platformAdminId))
        db.PlatformRoleAssignments.Add(new PlatformRoleAssignment { UserId = platformActorId, RoleId = platformAdminId,
            RoleScope = "platform", AssignedAt = now });
    await db.SaveChangesAsync();
    var grantSpecs = new[]
    {
        ("Company Admin", "company.profile.read", "tenant"), ("Company Admin", "company.members.read", "tenant"),
        ("Company Admin", "company.audit.read", "tenant"), ("Company Admin", "rbac.catalog.read", "tenant"),
        ("Project Admin", "project.metadata.read", "project"), ("Project Admin", "project.members.read", "project"),
        ("Project Admin", "project.audit.read", "project"), ("Project Admin", "rbac.catalog.read", "project"),
        ("Project Member", "project.metadata.read", "project"), ("Project Member", "project.resources.read", "project"),
        ("Viewer", "project.metadata.read", "project"), ("Viewer", "project.runs.read", "project"),
    };
    for (var company = 0; company < 3; company++)
    {
        for (var projectIndex = 0; projectIndex < 2; projectIndex++)
        {
            var project = company + projectIndex * 3;
            foreach (var (roleName, permission, scope) in grantSpecs)
            {
                if (scope == "tenant" && projectIndex > 0) continue;
                var key = $"grant:{company}:{projectIndex}:{roleName}:{permission}";
                var grantId = Id(key);
                if (await db.RolePermissionGrants.AnyAsync(x => x.Id == grantId)) continue;
                var role = roles[roleName];
                db.RolePermissionGrants.Add(new RolePermissionGrant { Id = Id(key), RoleId = role.Id, RoleScope = role.Scope,
                    PermissionKey = permission, DefinitionVersion = definitions[permission].Version, Effect = "allow", ScopeType = scope,
                    TenantId = Id($"tenant:{company}"), ProjectId = scope == "project" ? Id($"project:{project}") : null,
                    GrantedAt = now.AddDays(-20) });
            }
        }
    }
    await db.SaveChangesAsync();
    var platformGrantId = Id("grant:platform:audit-read");
    if (!await db.RolePermissionGrants.AnyAsync(x => x.Id == platformGrantId))
        db.RolePermissionGrants.Add(new RolePermissionGrant { Id = platformGrantId, RoleId = platformAdminId,
            RoleScope = "platform", PermissionKey = "platform.audit.read", DefinitionVersion = definitions["platform.audit.read"].Version,
            Effect = "allow", ScopeType = "platform", GrantedAt = now.AddDays(-20) });
    var revokedGrantId = Id("grant:revoked:project:6");
    if (!await db.RolePermissionGrants.AnyAsync(x => x.Id == revokedGrantId))
        db.RolePermissionGrants.Add(new RolePermissionGrant { Id = revokedGrantId, RoleId = roles["Viewer"].Id,
            RoleScope = "project", PermissionKey = "project.metadata.read", DefinitionVersion = 1,
            Effect = "allow", ScopeType = "project", TenantId = Id("tenant:0"), ProjectId = Id("project:6"),
            GrantedAt = now.AddDays(-30), RevokedAt = now.AddDays(-25), RevokedByUserId = platformActorId });
    await db.SaveChangesAsync();
    var states = new[] { "pending", "approved", "rejected", "expired", "cancelled" };
    var actions = new[] { "rbac.role.assign", "rbac.role.revoke", "rbac.permission.grant", "rbac.permission.revoke" };
    for (var i = 0; i < 45; i++)
    {
        var key = $"approval:{i}";
        var requestId = Id(key);
        if (await db.ApprovalRequests.AnyAsync(x => x.Id == requestId)) continue;
        var state = states[i % states.Length];
        var company = i % 3;
        var project = company + (i % 2) * 3;
        var action = actions[i % actions.Length];
        var requestedAt = now.AddDays(-i - 2);
        db.ApprovalRequests.Add(new ApprovalRequest { Id = Id(key), RequesterUserId = Id($"user:{i % 45}"),
            TargetUserId = Id($"user:{(i + 1) % 45}"), ActionKey = action, ScopeType = "project",
            TenantId = Id($"tenant:{company}"), ProjectId = Id($"project:{project}"), RoleId = roles["Project Member"].Id,
            PermissionKey = action.Contains("permission") ? "project.metadata.read" : null,
            DefinitionVersion = action.Contains("permission") ? 1 : null, Effect = action.Contains("permission") ? "allow" : null,
            Status = state, RequestReason = "Synthetic Q-04 fixture; not an authorized production request",
            RequestedAt = requestedAt, ExpiresAt = state == "pending" ? now.AddMinutes(45) : requestedAt.AddHours(1),
            DecidedAt = state == "pending" ? null : requestedAt.AddMinutes(30),
            DecisionReason = state is "rejected" or "cancelled" ? "Synthetic scenario decision" : null,
            CorrelationId = $"fixture-q04-{i:000}" });
    }
    for (var i = 0; i < 12; i++)
    {
        var requestId = Id($"approval:other-scope:{i}");
        if (await db.ApprovalRequests.AnyAsync(x => x.Id == requestId)) continue;
        var platform = i < 6;
        var state = states[i % states.Length];
        var requestedAt = now.AddDays(-i - 20);
        db.ApprovalRequests.Add(new ApprovalRequest { Id = requestId,
            RequesterUserId = Id($"user:{45 + i}"), TargetUserId = Id($"user:{(46 + i) % 60}"),
            ActionKey = "rbac.role.assign", ScopeType = platform ? "platform" : "tenant",
            TenantId = platform ? null : Id($"tenant:{i % 3}"),
            RoleId = platform ? roles["Platform Admin"].Id : roles["Company Admin"].Id,
            Status = state, RequestReason = "Synthetic scope-history fixture; no authorization was exercised",
            RequestedAt = requestedAt, ExpiresAt = state == "pending" ? now.AddMinutes(45) : requestedAt.AddHours(1),
            DecidedAt = state == "pending" ? null : requestedAt.AddMinutes(30),
            DecisionReason = state is "rejected" or "cancelled" ? "Synthetic scenario decision" : null,
            CorrelationId = $"fixture-q04-other-{i:000}" });
    }
    await db.SaveChangesAsync();
    for (var i = 0; i < 45; i++)
    {
        var requestId = Id($"approval:{i}");
        var reviewerId = Id($"user:{(i + 2) % 45}");
        if (!await db.ApprovalReviewerAssignments.AnyAsync(x => x.ApprovalRequestId == requestId && x.ReviewerUserId == reviewerId))
            db.ApprovalReviewerAssignments.Add(new ApprovalReviewerAssignment { ApprovalRequestId = requestId,
                ReviewerUserId = reviewerId, AssignedAt = now.AddDays(-i - 2) });
        var state = states[i % states.Length];
        var reviewId = Id($"review:{i}");
        if (state is "approved" or "rejected" && !await db.ApprovalReviews.AnyAsync(x => x.Id == reviewId))
            db.ApprovalReviews.Add(new ApprovalReview { Id = Id($"review:{i}"), ApprovalRequestId = requestId,
                ReviewerUserId = reviewerId, Decision = state, Reason = state == "rejected" ? "Synthetic rejection" : null,
                DecidedAt = now.AddDays(-i - 2).AddMinutes(30), CorrelationId = $"fixture-q04-review-{i:000}" });
    }
    for (var i = 0; i < 12; i++)
    {
        var requestId = Id($"approval:other-scope:{i}");
        var reviewerId = Id($"user:{(i + 10) % 45}");
        if (!await db.ApprovalReviewerAssignments.AnyAsync(x => x.ApprovalRequestId == requestId && x.ReviewerUserId == reviewerId))
            db.ApprovalReviewerAssignments.Add(new ApprovalReviewerAssignment { ApprovalRequestId = requestId,
                ReviewerUserId = reviewerId, AssignedAt = now.AddDays(-i - 20) });
        var state = states[i % states.Length];
        var reviewId = Id($"review:other-scope:{i}");
        if (state is "approved" or "rejected" && !await db.ApprovalReviews.AnyAsync(x => x.Id == reviewId))
            db.ApprovalReviews.Add(new ApprovalReview { Id = reviewId, ApprovalRequestId = requestId,
                ReviewerUserId = reviewerId, Decision = state, Reason = state == "rejected" ? "Synthetic rejection" : null,
                DecidedAt = now.AddDays(-i - 20).AddMinutes(30), CorrelationId = $"fixture-q04-other-review-{i:000}" });
        if (i < 6)
        {
            var secondReviewerId = Id($"user:{(i + 20) % 45}");
            if (!await db.ApprovalReviewerAssignments.AnyAsync(x => x.ApprovalRequestId == requestId && x.ReviewerUserId == secondReviewerId))
                db.ApprovalReviewerAssignments.Add(new ApprovalReviewerAssignment { ApprovalRequestId = requestId,
                    ReviewerUserId = secondReviewerId, AssignedAt = now.AddDays(-i - 20) });
            var secondReviewId = Id($"review:other-scope:second:{i}");
            if (state == "approved" && !await db.ApprovalReviews.AnyAsync(x => x.Id == secondReviewId))
                db.ApprovalReviews.Add(new ApprovalReview { Id = secondReviewId, ApprovalRequestId = requestId,
                    ReviewerUserId = secondReviewerId, Decision = "approved",
                    DecidedAt = now.AddDays(-i - 20).AddMinutes(40), CorrelationId = $"fixture-q04-other-second-review-{i:000}" });
        }
    }
    await db.SaveChangesAsync();
    for (var i = 0; i < 130; i++)
    {
        var key = $"audit:{i}";
        var auditId = Id(key);
        if (await db.AuditEvents.AnyAsync(x => x.Id == auditId)) continue;
        var company = i % 3;
        var projectId = i % 5 == 0 ? (Guid?)null : Id($"project:{company + (i % 2) * 3}");
        db.AuditEvents.Add(new AuditEvent { Id = Id(key), TenantId = Id($"tenant:{company}"), ProjectId = projectId,
            ActorUserId = Id($"user:{i % 45}"), ActorType = "test_fixture",
            Action = new[] { "rbac.role.assign.denied", "approval.request.created", "rbac.permission.grant.denied", "approval.rejected", "rbac.role.revoke.denied" }[i % 5],
            ResourceType = "synthetic_test_scenario", ResourceId = $"fixture-{i:000}",
            Decision = i % 2 == 0 ? "deny" : "allow", Outcome = "synthetic_fixture_only",
            CorrelationId = $"fixture-q04-audit-{i:000}", SafePayload = "{\"synthetic\":true}",
            OccurredAt = now.AddMinutes(-i * 11) });
    }
    await db.SaveChangesAsync();
    await tx.CommitAsync();
    Console.WriteLine($"Seeded or verified synthetic Q-04 fixtures in {database}; no login credentials created. This is isolated test data, not authorized production approval evidence.");
    Console.WriteLine($"Fixture counts: tenants=4, projects=9, users=64, approval_requests=57, audit_events=130. Existing rows were preserved.");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Seed aborted: {ex.GetType().Name}. No credential or connection-string details are printed.");
    return 4;
}
