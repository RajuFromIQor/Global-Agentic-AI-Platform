using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Vgpt.Application;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public sealed record ApprovalRequestCommand(string ActionKey, PermissionScope Scope, string Reason,
    Guid? TargetUserId = null, Guid? RoleId = null, string? PermissionKey = null,
    int? DefinitionVersion = null, string? Effect = null, Guid? GrantId = null);
public sealed record ApprovalDecisionCommand(string Decision, string? Reason, string? CorrelationId);
public sealed record ApprovalResult(int StatusCode, string Code, Guid? Id = null, object? Data = null);

// No production provider until tenant-bound authority and identity evidence are established.
public interface IBootstrapEvidence
{
    Task<bool> VerifiedAsync(Guid tenant, Guid target, CancellationToken ct);
    Task<bool> AuthorizedAsync(Guid tenant, Guid human, bool reviewer, CancellationToken ct);
}

public sealed class ApprovalWorkflowService(VgptDbContext db, IAuditWriter audit, IConfiguration? configuration = null, IBootstrapEvidence? bootstrap = null)
{
    private static readonly HashSet<string> Actions = new(StringComparer.Ordinal)
    { "rbac.permission.grant", "rbac.permission.revoke", "rbac.role.assign", "rbac.role.revoke", "access.bootstrap.company_admin" };

    public async Task<ApprovalResult> CreateAsync(Guid actor, ApprovalRequestCommand command, string correlationId, CancellationToken ct)
    {
        if (command.Scope is null || !Actions.Contains(command.ActionKey) || !ValidScope(command.Scope) || string.IsNullOrWhiteSpace(command.Reason) || command.Reason.Length > 512)
            return new(400, "invalid_request");
        if (command.TargetUserId == actor) return new(403, "self_target_denied");
        if (!await db.Users.AnyAsync(x => x.Id == actor && x.Status == "active", ct)) return new(401, "inactive_requester");
        if (command.Scope.Type == "tenant" && !await (from m in db.TenantMemberships join t in db.Tenants on m.TenantId equals t.Id where m.TenantId == command.Scope.TenantId && m.UserId == actor && m.Status == "active" && t.Status == "active" select m.Id).AnyAsync(ct))
            return new(403, "requester_not_member");
        if (command.Scope.Type == "project" && !await (from m in db.ProjectMemberships join p in db.Projects on new { m.TenantId, m.ProjectId } equals new { p.TenantId, ProjectId = p.Id } join t in db.Tenants on p.TenantId equals t.Id where m.TenantId == command.Scope.TenantId && m.ProjectId == command.Scope.ProjectId && m.UserId == actor && m.Status == "active" && p.Status == "active" && t.Status == "active" select m.Id).AnyAsync(ct))
            return new(403, "requester_not_member");
        if (command.TargetUserId is Guid target && !await db.Users.AnyAsync(x => x.Id == target && x.Status == "active", ct))
            return new(400, "target_user_unavailable");
        if (command.RoleId is Guid roleId && !await db.Roles.AnyAsync(x => x.Id == roleId && x.Scope == command.Scope.Type, ct))
            return new(400, "role_scope_mismatch");
        if (command.ActionKey.Contains("permission", StringComparison.Ordinal) &&
            (string.IsNullOrWhiteSpace(command.PermissionKey) || command.DefinitionVersion is null || command.Effect is not ("allow" or "deny")))
            return new(400, "permission_target_required");
        if (command.ActionKey == "rbac.permission.revoke" && command.GrantId is null)
            return new(400, "grant_target_required");
        if (command.ActionKey is "rbac.role.assign" or "rbac.role.revoke" && (command.TargetUserId is null || command.RoleId is null))
            return new(400, "role_target_required");
        if (command.ActionKey == "rbac.role.assign" && !await HasTargetMembership(command.TargetUserId!.Value, command.Scope, ct))
            return new(403, "active_target_membership_required");
        if (command.ActionKey == "rbac.role.revoke" && !await HasAssignment(command.TargetUserId!.Value, command.RoleId!.Value, command.Scope, ct))
            return new(404, "role_assignment_not_found");
        if (command.ActionKey == "rbac.permission.revoke" && !await db.RolePermissionGrants.AnyAsync(x => x.Id == command.GrantId && x.RevokedAt == null && x.ScopeType == command.Scope.Type && x.TenantId == command.Scope.TenantId && x.ProjectId == command.Scope.ProjectId, ct))
            return new(404, "active_grant_not_found");
        if (command.ActionKey == "access.bootstrap.company_admin" &&
            (command.Scope.Type != "tenant" || command.TargetUserId is not Guid member ||
             !await HasTargetMembership(member, command.Scope, ct) ||
             !await db.Roles.AnyAsync(r => r.Id == command.RoleId && r.Name == "Company Admin", ct)))
            return new(403, "invalid_bootstrap_target");
        var request = new ApprovalRequest { Id = Guid.NewGuid(), RequesterUserId = actor, TargetUserId = command.TargetUserId,
            ActionKey = command.ActionKey, ScopeType = command.Scope.Type, TenantId = command.Scope.TenantId,
            ProjectId = command.Scope.ProjectId, RoleId = command.RoleId, PermissionKey = command.PermissionKey,
            DefinitionVersion = command.DefinitionVersion, Effect = command.Effect, GrantId = command.GrantId,
            RequestReason = command.Reason, RequestedAt = DateTimeOffset.UtcNow, ExpiresAt = DateTimeOffset.UtcNow.AddHours(1),
            CorrelationId = Correlation(correlationId) };
        if (!await Authorized(actor, request, ct)) return new(403, "request_authority_denied");
        var eligible = await EligibleReviewerCandidates(request, ct);
        var required = command.Scope.Type == "platform" ? 2 : 1;
        if (eligible.Count < required) return new(409, "eligible_reviewer_quorum_unavailable");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        db.ApprovalRequests.Add(request);
        db.ApprovalReviewerAssignments.AddRange(eligible.Select(reviewer => new ApprovalReviewerAssignment
        { ApprovalRequestId = request.Id, ReviewerUserId = reviewer, AssignedAt = DateTimeOffset.UtcNow }));
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { ConstraintName: "approval_requests_pending_uq" }) { await tx.RollbackAsync(ct); db.ChangeTracker.Clear(); return new(409, "duplicate_pending_request"); }
        await WriteAudit(actor, request, "approval.request.created", "allow", "request_created", ct);
        await tx.CommitAsync(ct);
        return new(201, "approval_pending", request.Id);
    }

    public Task<ApprovalResult> DecideAsync(Guid reviewer, Guid requestId, ApprovalDecisionCommand command, CancellationToken ct) =>
        RunWithConcurrencyRetry(() => DecideOnceAsync(reviewer, requestId, command, ct));

    private async Task<ApprovalResult> DecideOnceAsync(Guid reviewer, Guid requestId, ApprovalDecisionCommand command, CancellationToken ct)
    {
        if (command.Decision is not ("approved" or "rejected") || command.Decision == "rejected" && string.IsNullOrWhiteSpace(command.Reason) || command.Reason?.Length > 512)
            return new(400, "invalid_decision");
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var request = await db.ApprovalRequests.FromSqlInterpolated($"SELECT * FROM approval_requests WHERE id={requestId} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (request is null) return new(404, "approval_not_found");
        if (request.Status != "pending") { await WriteAudit(reviewer, request, "approval.decision.denied", "deny", "approval_not_pending", ct); await tx.CommitAsync(ct); return new(409, "approval_not_pending"); }
        var now = DateTimeOffset.UtcNow;
        if (request.ExpiresAt <= now) { request.Status = "expired"; request.DecidedAt = now; await WriteAudit(reviewer, request, "approval.expired", "deny", "expired", ct); await tx.CommitAsync(ct); return new(409, "approval_expired"); }
        if (reviewer == request.RequesterUserId || reviewer == request.TargetUserId) { await WriteAudit(reviewer, request, "approval.decision.denied", "deny", "separation_of_duties_denied", ct); await tx.CommitAsync(ct); return new(403, "separation_of_duties_denied"); }
        if (await db.ApprovalReviews.AnyAsync(x => x.ApprovalRequestId == requestId && x.ReviewerUserId == reviewer, ct)) { await WriteAudit(reviewer, request, "approval.decision.denied", "deny", "reviewer_already_decided", ct); await tx.CommitAsync(ct); return new(409, "reviewer_already_decided"); }
        if (!await EligibleReviewer(reviewer, request, ct)) { await WriteAudit(reviewer, request, "approval.decision.denied", "deny", "reviewer_not_authorized", ct); await tx.CommitAsync(ct); return new(403, "reviewer_not_authorized"); }
        var correlation = Correlation(command.CorrelationId);
        db.ApprovalReviews.Add(new ApprovalReview { Id=Guid.NewGuid(), ApprovalRequestId=request.Id, ReviewerUserId=reviewer,
            Decision=command.Decision, Reason=command.Decision == "rejected" ? command.Reason!.Trim() : command.Reason?.Trim(), DecidedAt=now, CorrelationId=correlation });
        await db.SaveChangesAsync(ct);
        if (command.Decision == "rejected") { request.Status="rejected"; request.DecidedAt=now; request.DecisionReason=command.Reason!.Trim(); }
        else
        {
            var needed = request.ScopeType == "platform" ? 2 : 1;
            var approved = await db.ApprovalReviews.CountAsync(x => x.ApprovalRequestId == request.Id && x.Decision == "approved", ct);
            if (approved >= needed) { request.Status="approved"; request.DecidedAt=now; }
        }
        await WriteAudit(reviewer, request, "approval." + command.Decision, command.Decision == "approved" ? "allow" : "deny", command.Decision, ct);
        await tx.CommitAsync(ct);
        return new(200, request.Status, request.Id);
    }

    public Task<ApprovalResult> CancelAsync(Guid actor, Guid requestId, string reason, CancellationToken ct) =>
        RunWithConcurrencyRetry(() => CancelOnceAsync(actor, requestId, reason, ct));

    private async Task<ApprovalResult> CancelOnceAsync(Guid actor, Guid requestId, string reason, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 512) return new(400, "reason_required");
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var request = await db.ApprovalRequests.FromSqlInterpolated($"SELECT * FROM approval_requests WHERE id={requestId} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (request is null) return new(404, "approval_not_found");
        if (request.RequesterUserId != actor) { await WriteAudit(actor, request, "approval.cancel.denied", "deny", "requester_required", ct); await tx.CommitAsync(ct); return new(403, "requester_required"); }
        if (request.ExpiresAt <= DateTimeOffset.UtcNow && request.Status == "pending") { request.Status="expired"; request.DecidedAt=DateTimeOffset.UtcNow; await WriteAudit(actor, request, "approval.expired","deny","expired",ct); await tx.CommitAsync(ct); return new(409,"approval_expired"); }
        if (request.Status != "pending") { await WriteAudit(actor, request, "approval.cancel.denied", "deny", "approval_not_pending", ct); await tx.CommitAsync(ct); return new(409, "approval_not_pending"); }
        request.Status="cancelled"; request.DecidedAt=DateTimeOffset.UtcNow; request.DecisionReason=reason.Trim();
        await WriteAudit(actor, request, "approval.cancelled", "allow", "cancelled", ct); await tx.CommitAsync(ct);
        return new(200, "cancelled", request.Id);
    }

    public Task<List<ApprovalRequest>> HistoryAsync(Guid actor, string scopeType, Guid? tenantId, Guid? projectId, CancellationToken ct)
    {
        if (scopeType == "platform") return db.ApprovalRequests.AsNoTracking().Where(x => x.ScopeType==scopeType && x.RequesterUserId==actor).OrderByDescending(x=>x.RequestedAt).Take(100).ToListAsync(ct);
        return db.ApprovalRequests.AsNoTracking().Where(x => x.ScopeType==scopeType && x.TenantId==tenantId && x.ProjectId==projectId && x.RequesterUserId==actor).OrderByDescending(x=>x.RequestedAt).Take(100).ToListAsync(ct);
    }

    public async Task<ApprovalResult> ListAsync(Guid actor, string? state, string? scopeType, Guid? tenantId, Guid? projectId, CancellationToken ct)
    {
        if (state is not null && state is not ("pending" or "approved" or "rejected" or "expired" or "cancelled"))
            return new(400, "invalid_state");
        if (scopeType is not null && !ValidScope(new PermissionScope(scopeType, tenantId, projectId)))
            return new(400, "invalid_scope");
        var candidates = await db.ApprovalRequests.AsNoTracking()
            .Where(x => x.RequesterUserId == actor || db.ApprovalReviewerAssignments.Any(a => a.ApprovalRequestId == x.Id && a.ReviewerUserId == actor))
            .Where(x => (state == null || x.Status == state) && (scopeType == null || x.ScopeType == scopeType) &&
                        (scopeType == "platform" || tenantId == null || x.TenantId == tenantId) &&
                        (projectId == null || x.ProjectId == projectId))
            .OrderByDescending(x => x.RequestedAt).Take(200).ToListAsync(ct);
        var visible = new List<ApprovalRequest>();
        foreach (var item in candidates)
        {
            if (item.RequesterUserId == actor || await EligibleReviewer(actor, item, ct)) visible.Add(item);
        }
        return new(200, "approval_requests", Data: visible);
    }

    public async Task<ApprovalResult> GetAsync(Guid actor, Guid id, CancellationToken ct)
    {
        var item = await db.ApprovalRequests.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return new(404, "approval_not_found");
        if (item.RequesterUserId != actor && !await EligibleReviewer(actor, item, ct)) return new(403, "approval_access_denied");
        var reviews = await db.ApprovalReviews.AsNoTracking().Where(x => x.ApprovalRequestId == id)
            .OrderBy(x => x.DecidedAt).Select(x => new { x.ReviewerUserId, x.Decision, x.Reason, x.DecidedAt, x.CorrelationId }).ToListAsync(ct);
        var pending = item.Status == "pending" && item.ExpiresAt > DateTimeOffset.UtcNow;
        var mine = actor == item.RequesterUserId;
        var canReview = pending && !mine && actor != item.TargetUserId && reviews.All(x => x.ReviewerUserId != actor);
        var canExecute = mine && item.Status == "approved" && item.ExecutedAt == null &&
            item.ExpiresAt > DateTimeOffset.UtcNow && 
            configuration?.GetValue<bool>("Q04:PrivilegedExecutionEnabled") == true &&
            configuration.GetValue<bool>("Q11:AuthorityConfigurationEstablished") && await Authorized(actor, item, ct);
        return new(200, "approval_request", id, new { request = item, reviews, canReview, canCancel = mine && pending, canExecute });
    }

    public Task<ApprovalResult> ExecuteApprovedAsync(Guid actor, Guid requestId, CancellationToken ct) =>
        RunWithConcurrencyRetry(() => ExecuteApprovedOnceAsync(actor, requestId, ct));

    private async Task<ApprovalResult> ExecuteApprovedOnceAsync(Guid actor, Guid requestId, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var request = await db.ApprovalRequests.FromSqlInterpolated($"SELECT * FROM approval_requests WHERE id={requestId} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (request is null) return new(404, "approval_not_found");
        if (configuration?.GetValue<bool>("Q04:PrivilegedExecutionEnabled") != true ||
            configuration.GetValue<bool>("Q11:AuthorityConfigurationEstablished") != true)
            return await Deny("approval_execution_authority_not_configured", 503);
        if (request.RequesterUserId != actor) return await Deny("requester_required", 403);
        if (request.Status != "approved" || request.ExecutedAt is not null) return await Deny("approval_not_executable", 409);
        if (request.ExpiresAt <= DateTimeOffset.UtcNow) { request.Status = "expired"; request.DecidedAt = DateTimeOffset.UtcNow; await WriteAudit(actor, request, "approval.expired", "deny", "expired", ct); await tx.CommitAsync(ct); return new(409, "approval_expired"); }
        var requiredReviews = request.ScopeType == "platform" ? 2 : 1;
        var reviews = await db.ApprovalReviews.Where(x => x.ApprovalRequestId == request.Id && x.Decision == "approved").Select(x => x.ReviewerUserId).ToListAsync(ct);
        if (reviews.Distinct().Count() < requiredReviews || reviews.Contains(actor) || request.TargetUserId is Guid target && reviews.Contains(target)) return await Deny("approval_separation_or_quorum_failed", 403);
        foreach (var reviewer in reviews)
            if (!await EligibleReviewer(reviewer, request, ct)) return await Deny("reviewer_authority_changed", 403);
        if (!await db.Users.AnyAsync(x => x.Id == actor && x.Status == "active", ct)) return await Deny("inactive_requester", 401);
        if (request.TargetUserId == actor) return await Deny("self_target_denied", 403);
        if (!ValidScope(new PermissionScope(request.ScopeType, request.TenantId, request.ProjectId))) return await Deny("invalid_scope", 403);
        
        var scope = new PermissionScope(request.ScopeType, request.TenantId, request.ProjectId);
        if (!await Authorized(actor, request, ct)) return await Deny("requester_authority_changed", 403);

        switch (request.ActionKey)
        {
            case "rbac.permission.grant":
            {
                if (request.RoleId is not Guid roleId || request.PermissionKey is null || request.DefinitionVersion is not int version || request.Effect is not ("allow" or "deny")) return await Deny("invalid_permission_request", 400);
                var role = await db.Roles.SingleOrDefaultAsync(x => x.Id == roleId && x.Scope == request.ScopeType, ct);
                var definition = await db.PermissionDefinitions.SingleOrDefaultAsync(x => x.PermissionKey == request.PermissionKey && x.Version == version && x.IsEnabled && x.CompatibleScopes.Contains(request.ScopeType), ct);
                if (role is null || definition is null) return await Deny("permission_target_changed", 409);
                if (request.Effect == "allow" && !await HasExactAuthority(actor, request.PermissionKey, scope, ct)) return await Deny("actor_authority_ceiling", 403);
                if (await db.RolePermissionGrants.AnyAsync(x => x.RoleId == roleId && x.PermissionKey == request.PermissionKey && x.DefinitionVersion == version && x.ScopeType == request.ScopeType && x.TenantId == request.TenantId && x.ProjectId == request.ProjectId && x.RevokedAt == null, ct)) return await Deny("grant_already_exists", 409);
                var grant = new RolePermissionGrant { Id = Guid.NewGuid(), RoleId = roleId, RoleScope = role.Scope, PermissionKey = request.PermissionKey, DefinitionVersion = version, Effect = request.Effect, ScopeType = request.ScopeType, TenantId = request.TenantId, ProjectId = request.ProjectId, GrantedByUserId = actor, GrantedAt = DateTimeOffset.UtcNow };
                db.RolePermissionGrants.Add(grant);
                break;
            }
            case "rbac.permission.revoke":
            {
                if (request.GrantId is not Guid grantId) return await Deny("grant_target_required", 400);
                var grant = await db.RolePermissionGrants.SingleOrDefaultAsync(x => x.Id == grantId && x.RevokedAt == null && x.ScopeType == request.ScopeType && x.TenantId == request.TenantId && x.ProjectId == request.ProjectId, ct);
                if (grant is null) return await Deny("grant_target_changed", 409);
                grant.RevokedAt = DateTimeOffset.UtcNow; grant.RevokedByUserId = actor;
                break;
            }
            case "access.bootstrap.company_admin":
            {
                if (await db.TenantMembershipRoles.AnyAsync(a => a.TenantId == scope.TenantId && a.RoleId == request.RoleId, ct))
                    return await Deny("bootstrap_already_used",409);
                await AddAssignment(actor, request.TargetUserId!.Value, request.RoleId!.Value, scope, ct);
                break;
            }
            case "rbac.role.assign":
            {
                if (request.TargetUserId is not Guid targetId || request.RoleId is not Guid roleId || !await db.Users.AnyAsync(x => x.Id == targetId && x.Status == "active", ct)) return await Deny("target_unavailable", 409);
                var role = await db.Roles.SingleOrDefaultAsync(x => x.Id == roleId && x.Scope == request.ScopeType, ct);
                if (role is null || !await HasTargetMembership(targetId, scope, ct)) return await Deny("target_membership_or_role_changed", 409);
                if (role.Name == "Company Admin") return await Deny("verified_bootstrap_evidence_unavailable", 403);
                if (!await RoleWithinAuthority(actor, roleId, scope, ct)) return await Deny("actor_authority_ceiling", 403);
                if (await HasAssignment(targetId, roleId, scope, ct)) return await Deny("role_already_assigned", 409);
                await AddAssignment(actor, targetId, roleId, scope, ct);
                break;
            }
            case "rbac.role.revoke":
            {
                if (request.TargetUserId is not Guid targetId || request.RoleId is not Guid roleId)
                    return await Deny("role_assignment_changed", 409);

                if (!await RoleWithinAuthority(actor, roleId, scope, ct))
                    return await Deny("actor_authority_ceiling", 403);

                var role = await db.Roles.AsNoTracking()
                    .SingleOrDefaultAsync(x => x.Id == roleId && x.Scope == request.ScopeType, ct);
                if (role is null)
                    return await Deny("role_assignment_changed", 409);

                if (role.Name == "Company Admin" && scope.Type == "tenant")
                {
                    var tenantId = scope.TenantId!.Value;

                    var targetHasActiveCompanyAdmin = await (
                        from assignment in db.TenantMembershipRoles
                        join membership in db.TenantMemberships
                            on new { assignment.TenantId, assignment.MembershipId }
                            equals new { membership.TenantId, MembershipId = membership.Id }
                        where assignment.TenantId == tenantId
                              && assignment.RoleId == roleId
                              && assignment.RoleScope == "tenant"
                              && membership.UserId == targetId
                              && membership.Status == "active"
                        select assignment.MembershipId
                    ).AnyAsync(ct);

                    if (targetHasActiveCompanyAdmin)
                    {
                        var activeCompanyAdminCount = await (
                            from assignment in db.TenantMembershipRoles
                            join membership in db.TenantMemberships
                                on new { assignment.TenantId, assignment.MembershipId }
                                equals new { membership.TenantId, MembershipId = membership.Id }
                            where assignment.TenantId == tenantId
                                  && assignment.RoleId == roleId
                                  && assignment.RoleScope == "tenant"
                                  && membership.Status == "active"
                            select assignment.MembershipId
                        ).CountAsync(ct);

                        if (activeCompanyAdminCount <= 1)
                            return await Deny("last_active_company_admin_protected", 409);
                    }
                }

                if (!await RemoveAssignment(targetId, roleId, scope, ct))
                    return await Deny("role_assignment_changed", 409);
                break;
            }
            default: return await Deny("unsupported_action", 400);
        }
        request.ExecutedAt = DateTimeOffset.UtcNow;
        await WriteAudit(actor, request, "approval.operation.executed", "allow", "executed", ct);
        await tx.CommitAsync(ct);
        return new(200, "executed", request.Id);

        async Task<ApprovalResult> Deny(string code, int status)
        {
            await WriteAudit(actor, request, "approval.operation.execution.denied", "deny", code, ct);
            await tx.CommitAsync(ct);
            return new(status, code);
        }
    }

    private async Task<ApprovalResult> RunWithConcurrencyRetry(Func<Task<ApprovalResult>> operation)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex) when (IsRetryableConcurrencyConflict(ex))
            {
                // These operations have database-only effects in one transaction. On serialization or
                // uniqueness conflicts, discard rolled-back tracked state and re-read the locked request.
                db.ChangeTracker.Clear();
                if (attempt == 1) return new(409, "approval_concurrency_conflict");
            }
        }
        return new(409, "approval_concurrency_conflict");
    }

    private static bool IsRetryableConcurrencyConflict(Exception error)
    {
        for (Exception? current = error; current is not null; current = current.InnerException)
            if (current is Npgsql.PostgresException postgres &&
                postgres.SqlState is Npgsql.PostgresErrorCodes.SerializationFailure or Npgsql.PostgresErrorCodes.UniqueViolation)
                return true;
        return false;
    }

    private async Task<bool> HasExactAuthority(Guid userId, string key, PermissionScope scope, CancellationToken ct)
    {
        if (!await db.Users.AnyAsync(x => x.Id == userId && x.Status == "active", ct)) return false;
        if (scope.Type == "tenant" && !await (from m in db.TenantMemberships join t in db.Tenants on m.TenantId equals t.Id where m.UserId == userId && m.TenantId == scope.TenantId && m.Status == "active" && t.Status == "active" select m.Id).AnyAsync(ct)) return false;
        if (scope.Type == "project" && !await (from m in db.ProjectMemberships join p in db.Projects on new { m.TenantId, m.ProjectId } equals new { p.TenantId, ProjectId = p.Id } join t in db.Tenants on p.TenantId equals t.Id where m.UserId == userId && m.TenantId == scope.TenantId && m.ProjectId == scope.ProjectId && m.Status == "active" && p.Status == "active" && t.Status == "active" select m.Id).AnyAsync(ct)) return false;
        var roles = await AssignedRoles(userId, scope, ct);
        var version = await db.PermissionDefinitions.Where(d => d.PermissionKey == key)
            .OrderByDescending(d => d.Version).FirstOrDefaultAsync(ct);
        if (version == null || !version.CompatibleScopes.Contains(scope.Type) ||
            (!version.IsEnabled && !(version.RequiresHumanApproval && key is "rbac.role.assign" or "rbac.permission.grant"))) return false;
        var effects = await db.RolePermissionGrants.Where(x => roles.Contains(x.RoleId) && x.PermissionKey == key &&
            x.RevokedAt == null && x.DefinitionVersion == version.Version && x.ScopeType == scope.Type &&
            x.TenantId == scope.TenantId && x.ProjectId == scope.ProjectId).Select(x => x.Effect).ToListAsync(ct);
        return effects.Contains("allow") && !effects.Contains("deny");
    }

    private async Task<List<Guid>> AssignedRoles(Guid userId, PermissionScope scope, CancellationToken ct) => scope.Type switch
    {
        "platform" => await db.PlatformRoleAssignments.Where(x => x.UserId == userId).Select(x => x.RoleId).ToListAsync(ct),
        "tenant" => await (from a in db.TenantMembershipRoles join m in db.TenantMemberships on new { a.TenantId, a.MembershipId } equals new { m.TenantId, MembershipId = m.Id } where m.UserId == userId && m.TenantId == scope.TenantId && m.Status == "active" select a.RoleId).ToListAsync(ct),
        "project" => await (from a in db.ProjectMembershipRoles join m in db.ProjectMemberships on new { a.TenantId, a.ProjectId, a.MembershipId } equals new { m.TenantId, m.ProjectId, MembershipId = m.Id } where m.UserId == userId && m.TenantId == scope.TenantId && m.ProjectId == scope.ProjectId && m.Status == "active" select a.RoleId).ToListAsync(ct),
        _ => []
    };

    private async Task<bool> HasTargetMembership(Guid userId, PermissionScope scope, CancellationToken ct) => scope.Type switch
    {
        "platform" => true,
        "tenant" => await (from m in db.TenantMemberships join t in db.Tenants on m.TenantId equals t.Id where m.UserId == userId && m.TenantId == scope.TenantId && m.Status == "active" && t.Status == "active" select m.Id).AnyAsync(ct),
        "project" => await db.TenantMemberships.AnyAsync(m => m.TenantId == scope.TenantId && m.UserId == userId && m.Status == "active", ct) && await (from m in db.ProjectMemberships join p in db.Projects on new { m.TenantId, m.ProjectId } equals new { p.TenantId, ProjectId = p.Id } join t in db.Tenants on p.TenantId equals t.Id where m.UserId == userId && m.TenantId == scope.TenantId && m.ProjectId == scope.ProjectId && m.Status == "active" && p.Status == "active" && t.Status == "active" select m.Id).AnyAsync(ct),
        _ => false
    };

    private async Task<bool> RoleWithinAuthority(Guid actor, Guid roleId, PermissionScope scope, CancellationToken ct)
    {
        var target = await db.RolePermissionGrants.Where(x => x.RoleId == roleId && x.RevokedAt == null && x.Effect == "allow" && x.ScopeType == scope.Type && x.TenantId == scope.TenantId && x.ProjectId == scope.ProjectId).Select(x => x.PermissionKey).Distinct().ToListAsync(ct);
        foreach (var key in target) if (!await HasExactAuthority(actor, key, scope, ct)) return false;
        return true;
    }

    private async Task<bool> HasAssignment(Guid userId, Guid roleId, PermissionScope scope, CancellationToken ct) => scope.Type switch
    {
        "platform" => await db.PlatformRoleAssignments.AnyAsync(x => x.UserId == userId && x.RoleId == roleId, ct),
        "tenant" => await (from a in db.TenantMembershipRoles join m in db.TenantMemberships on new { a.TenantId, a.MembershipId } equals new { m.TenantId, MembershipId = m.Id } where m.UserId == userId && m.TenantId == scope.TenantId && a.RoleId == roleId select a.MembershipId).AnyAsync(ct),
        "project" => await (from a in db.ProjectMembershipRoles join m in db.ProjectMemberships on new { a.TenantId, a.ProjectId, a.MembershipId } equals new { m.TenantId, m.ProjectId, MembershipId = m.Id } where m.UserId == userId && m.TenantId == scope.TenantId && m.ProjectId == scope.ProjectId && a.RoleId == roleId select a.MembershipId).AnyAsync(ct),
        _ => false
    };

    private async Task AddAssignment(Guid actor, Guid target, Guid role, PermissionScope scope, CancellationToken ct)
    {
        if (scope.Type == "platform") db.PlatformRoleAssignments.Add(new PlatformRoleAssignment { UserId = target, RoleId = role, RoleScope = "platform", AssignedByUserId = actor, AssignedAt = DateTimeOffset.UtcNow });
        else if (scope.Type == "tenant") { var membershipId = await db.TenantMemberships.Where(x => x.UserId == target && x.TenantId == scope.TenantId && x.Status == "active").Select(x => x.Id).SingleAsync(ct); db.TenantMembershipRoles.Add(new TenantMembershipRole { TenantId = scope.TenantId!.Value, MembershipId = membershipId, RoleId = role, RoleScope = "tenant", AssignedByUserId = actor, AssignedAt = DateTimeOffset.UtcNow }); }
        else { var membershipId = await db.ProjectMemberships.Where(x => x.UserId == target && x.TenantId == scope.TenantId && x.ProjectId == scope.ProjectId && x.Status == "active").Select(x => x.Id).SingleAsync(ct); db.ProjectMembershipRoles.Add(new ProjectMembershipRole { TenantId = scope.TenantId!.Value, ProjectId = scope.ProjectId!.Value, MembershipId = membershipId, RoleId = role, RoleScope = "project", AssignedByUserId = actor, AssignedAt = DateTimeOffset.UtcNow }); }
    }

    private async Task<bool> RemoveAssignment(Guid target, Guid role, PermissionScope scope, CancellationToken ct)
    {
        if (scope.Type == "platform") { var row = await db.PlatformRoleAssignments.SingleOrDefaultAsync(x => x.UserId == target && x.RoleId == role, ct); if (row is null) return false; db.PlatformRoleAssignments.Remove(row); return true; }
        if (scope.Type == "tenant") { var row = await (from a in db.TenantMembershipRoles join m in db.TenantMemberships on new { a.TenantId, a.MembershipId } equals new { m.TenantId, MembershipId = m.Id } where m.UserId == target && m.TenantId == scope.TenantId && a.RoleId == role select a).SingleOrDefaultAsync(ct); if (row is null) return false; db.TenantMembershipRoles.Remove(row); return true; }
        if (scope.Type == "project") { var row = await (from a in db.ProjectMembershipRoles join m in db.ProjectMemberships on new { a.TenantId, a.ProjectId, a.MembershipId } equals new { m.TenantId, m.ProjectId, MembershipId = m.Id } where m.UserId == target && m.TenantId == scope.TenantId && m.ProjectId == scope.ProjectId && a.RoleId == role select a).SingleOrDefaultAsync(ct); if (row is null) return false; db.ProjectMembershipRoles.Remove(row); return true; }
        return false;
    }

    private async Task<bool> EligibleReviewer(Guid user, ApprovalRequest request, CancellationToken ct)
    {
        if (!await db.ApprovalReviewerAssignments.AnyAsync(x => x.ApprovalRequestId == request.Id && x.ReviewerUserId == user, ct)) return false;
        return user != request.RequesterUserId && user != request.TargetUserId && await Authorized(user, request, ct);
    }

    private async Task<bool> Authorized(Guid user, ApprovalRequest r, CancellationToken ct)
    {
        var scope = new PermissionScope(r.ScopeType, r.TenantId, r.ProjectId);
        if (r.ActionKey == "access.bootstrap.company_admin")
            return bootstrap != null && scope.Type == "tenant" && scope.TenantId is Guid tenant &&
                r.TargetUserId is Guid target && target != user &&
                await db.Roles.AnyAsync(x => x.Id == r.RoleId && x.Scope == "tenant" && x.Name == "Company Admin", ct) &&
                await db.Users.CountAsync(x => (x.Id == target || x.Id == user) && x.Status == "active", ct) == 2 &&
                await HasTargetMembership(target, scope, ct) && await HasTargetMembership(user, scope, ct) &&
                !await db.TenantMembershipRoles.AnyAsync(a => a.TenantId == tenant && a.RoleId == r.RoleId, ct) &&
                !await db.ApprovalRequests.AnyAsync(a => a.TenantId == tenant && a.ActionKey == r.ActionKey && a.ExecutedAt != null, ct) &&
                await bootstrap.VerifiedAsync(tenant,target,ct) && await bootstrap.AuthorizedAsync(tenant,user,user != r.RequesterUserId,ct);
        var permission = r.ActionKey.StartsWith("rbac.permission.", StringComparison.Ordinal);
        if (r.RoleId is not Guid role || !await HasTargetMembership(user, scope, ct) ||
            !await HasExactAuthority(user, permission ? "rbac.permission.grant" : "rbac.role.assign", scope, ct)) return false;
        if (!permission) return await RoleWithinAuthority(user, role, scope, ct);
        if (r.PermissionKey == null || await HasAssignment(user, role, scope, ct) ||
            !await HasExactAuthority(user, r.PermissionKey, scope, ct)) return false;
        if (r.ActionKey == "rbac.permission.grant")
            return r.GrantId == null && await db.PermissionDefinitions.AnyAsync(d => d.PermissionKey == r.PermissionKey &&
                d.Version == r.DefinitionVersion && d.IsEnabled && !d.RequiresHumanApproval &&
                !db.PermissionDefinitions.Any(v => v.PermissionKey == d.PermissionKey && v.Version > d.Version), ct);
        return await db.RolePermissionGrants.AnyAsync(g => g.Id == r.GrantId && g.RoleId == role &&
            g.PermissionKey == r.PermissionKey && g.DefinitionVersion == r.DefinitionVersion && g.Effect == r.Effect &&
            g.ScopeType == scope.Type && g.TenantId == scope.TenantId && g.ProjectId == scope.ProjectId && g.RevokedAt == null, ct);
    }

    private async Task<List<Guid>> EligibleReviewerCandidates(ApprovalRequest request, CancellationToken ct)
    {
        var key = request.ActionKey.Contains("permission", StringComparison.Ordinal) ? "rbac.permission.grant" : "rbac.role.assign";
        IQueryable<Guid> candidates = request.ScopeType switch
        {
            "platform" => from a in db.PlatformRoleAssignments
                          join u in db.Users on a.UserId equals u.Id
                          join g in db.RolePermissionGrants on a.RoleId equals g.RoleId
                          where u.Status == "active" && g.PermissionKey == key && g.RevokedAt == null && g.Effect == "allow" && g.ScopeType == "platform"
                          select u.Id,
            "tenant" => from a in db.TenantMembershipRoles
                        join m in db.TenantMemberships on new { a.TenantId, a.MembershipId } equals new { m.TenantId, MembershipId = m.Id }
                        join t in db.Tenants on m.TenantId equals t.Id
                        join u in db.Users on m.UserId equals u.Id
                        join g in db.RolePermissionGrants on a.RoleId equals g.RoleId
                        where m.TenantId == request.TenantId && m.Status == "active" && t.Status == "active" && u.Status == "active" && g.PermissionKey == key && g.RevokedAt == null && g.Effect == "allow" && g.ScopeType == "tenant" && g.TenantId == request.TenantId && g.ProjectId == null
                        select u.Id,
            "project" => from a in db.ProjectMembershipRoles
                         join m in db.ProjectMemberships on new { a.TenantId, a.ProjectId, a.MembershipId } equals new { m.TenantId, m.ProjectId, MembershipId = m.Id }
                         join p in db.Projects on new { m.TenantId, m.ProjectId } equals new { p.TenantId, ProjectId = p.Id }
                         join t in db.Tenants on p.TenantId equals t.Id
                         join u in db.Users on m.UserId equals u.Id
                         join g in db.RolePermissionGrants on a.RoleId equals g.RoleId
                         where m.TenantId == request.TenantId && m.ProjectId == request.ProjectId && m.Status == "active" && p.Status == "active" && t.Status == "active" && u.Status == "active" && g.PermissionKey == key && g.RevokedAt == null && g.Effect == "allow" && g.ScopeType == "project" && g.TenantId == request.TenantId && g.ProjectId == request.ProjectId
                         select u.Id,
            _ => db.Users.Where(_ => false).Select(x => x.Id)
        };
        if (request.ActionKey == "access.bootstrap.company_admin")
            candidates = db.TenantMemberships.Where(x => x.TenantId == request.TenantId && x.Status == "active").Select(x => x.UserId);
        var ids = await candidates.Distinct().Where(x => x != request.RequesterUserId && x != request.TargetUserId).ToListAsync(ct);
        var result = new List<Guid>();
        foreach (var id in ids) if (await Authorized(id, request, ct)) result.Add(id);
        return result;
    }

    private Task WriteAudit(Guid actor, ApprovalRequest request, string action, string decision, string outcome, CancellationToken ct) =>
        audit.WriteAsync(new AuditWrite(request.ScopeType=="platform"?"platform":"tenant",request.TenantId,request.ProjectId,actor,"human",action,"approval_request",request.Id.ToString("D"),decision,outcome,request.CorrelationId,null,null,
            new Dictionary<string,string?>{{"category","authentication_authorization"},{"source","api"},{"scopeType",request.ScopeType},{"tenantId",request.TenantId?.ToString("D")},{"projectId",request.ProjectId?.ToString("D")},{"targetUserId",request.TargetUserId?.ToString("D")},{"actionKey",request.ActionKey},{"roleId",request.RoleId?.ToString("D")},{"permissionKey",request.PermissionKey},{"resultCode",outcome}}),ct);
    private static string Correlation(string? id) => string.IsNullOrWhiteSpace(id) ? ActivityTraceId.CreateRandom().ToString() : id[..Math.Min(id.Length,64)];
    private static bool ValidScope(PermissionScope s) => s.ResourceType == null && s.ResourceId == null && s.Type switch { "platform"=>s.TenantId is null&&s.ProjectId is null,"tenant"=>s.TenantId is not null&&s.ProjectId is null,"project"=>s.TenantId is not null&&s.ProjectId is not null,_=>false };
}
