using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public static class RoleManagementEndpoints
{
    public static void MapRoleManagementEndpoints(this WebApplication app)
    {
        app.MapGet("/api/rbac/audit", ReadAuditAsync).RequireAuthorization("AuthenticatedApi");
        if (!app.Environment.IsDevelopment())
            app.MapGet("/bff/api/rbac/audit", ReadAuditAsync).RequireAuthorization("BrowserSession");
        app.MapGet("/api/rbac/grants", async (string scopeType, Guid? tenantId, Guid? projectId, ClaimsPrincipal principal,
            VgptDbContext db, IConfiguration configuration, PermissionAuthorizationService permissions, RoleAccessReadService reader, CancellationToken ct) =>
            await ReadGrantsAsync(scopeType, tenantId, projectId, principal, db, configuration, permissions, reader, ct))
            .RequireAuthorization("AuthenticatedApi");
        if (!app.Environment.IsDevelopment())
        {
            app.MapGet("/bff/api/rbac/grants", async (string scopeType, Guid? tenantId, Guid? projectId, ClaimsPrincipal principal,
                VgptDbContext db, IConfiguration configuration, PermissionAuthorizationService permissions, RoleAccessReadService reader, CancellationToken ct) =>
                await ReadGrantsAsync(scopeType, tenantId, projectId, principal, db, configuration, permissions, reader, ct))
                .RequireAuthorization("BrowserSession");
        }

        app.MapPost("/api/rbac/permission-grants", async (RolePermissionGrantCommand command, ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
            await ExecuteApiAsync(principal, db, configuration, ct, actor => service.GrantPermissionAsync(actor, command, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapPost("/api/rbac/permission-grants/{grantId:guid}/revoke", async (Guid grantId, ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
            await ExecuteApiAsync(principal, db, configuration, ct, actor => service.RevokePermissionAsync(actor, grantId, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapPost("/api/rbac/permission-grants/revoke-at-scope", async (RolePermissionGrantCommand command, ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
            await ExecuteApiAsync(principal, db, configuration, ct, actor => service.RevokePermissionAtScopeAsync(actor, command, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapPost("/api/rbac/role-assignments", async (RoleAssignmentCommand command, ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
            await ExecuteApiAsync(principal, db, configuration, ct, actor => service.AssignRoleAsync(actor, command, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapPost("/api/rbac/role-assignments/revoke", async (RoleAssignmentCommand command, ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
            await ExecuteApiAsync(principal, db, configuration, ct, actor => service.RevokeRoleAsync(actor, command, ct)))
            .RequireAuthorization("AuthenticatedApi");

        if (!app.Environment.IsDevelopment())
        {
            app.MapPost("/bff/api/rbac/permission-grants", async (RolePermissionGrantCommand command, HttpContext context, IAntiforgery antiforgery, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
                await ExecuteBrowserAsync(context, antiforgery, db, configuration, ct, actor => service.GrantPermissionAsync(actor, command, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapPost("/bff/api/rbac/permission-grants/{grantId:guid}/revoke", async (Guid grantId, HttpContext context, IAntiforgery antiforgery, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
                await ExecuteBrowserAsync(context, antiforgery, db, configuration, ct, actor => service.RevokePermissionAsync(actor, grantId, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapPost("/bff/api/rbac/permission-grants/revoke-at-scope", async (RolePermissionGrantCommand command, HttpContext context, IAntiforgery antiforgery, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
                await ExecuteBrowserAsync(context, antiforgery, db, configuration, ct, actor => service.RevokePermissionAtScopeAsync(actor, command, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapPost("/bff/api/rbac/role-assignments", async (RoleAssignmentCommand command, HttpContext context, IAntiforgery antiforgery, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
                await ExecuteBrowserAsync(context, antiforgery, db, configuration, ct, actor => service.AssignRoleAsync(actor, command, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapPost("/bff/api/rbac/role-assignments/revoke", async (RoleAssignmentCommand command, HttpContext context, IAntiforgery antiforgery, VgptDbContext db, IConfiguration configuration, RoleManagementCommandService service, CancellationToken ct) =>
                await ExecuteBrowserAsync(context, antiforgery, db, configuration, ct, actor => service.RevokeRoleAsync(actor, command, ct)))
                .RequireAuthorization("BrowserSession");
        }
    }

    private static async Task<IResult> ReadAuditAsync(string scopeType, Guid? tenantId, Guid? projectId,
        int? page, ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration,
        PermissionAuthorizationService permissions, CancellationToken ct)
    {
        var valid = scopeType switch
        {
            "platform" => tenantId is null && projectId is null,
            "tenant" => tenantId is not null && projectId is null,
            "project" => tenantId is not null && projectId is not null,
            _ => false
        };
        if (!valid) return Results.BadRequest(new { error = "invalid_scope" });
        var actor = await ResolveActorIdAsync(principal, db, configuration, ct);
        if (actor is null) return Results.Unauthorized();
        var key = scopeType switch { "platform" => "platform.audit.read", "tenant" => "company.audit.read", _ => "project.audit.read" };
        if (!(await permissions.EvaluateAsync(actor.Value, key, new PermissionScope(scopeType, tenantId, projectId), ct)).Allowed)
            return Results.Problem(title: "Audit access denied.", statusCode: StatusCodes.Status403Forbidden);
        var index = Math.Max(1, page ?? 1);
        const int size = 50;
        if (scopeType == "platform")
        {
            var rows = await db.PlatformAuditEvents.AsNoTracking().OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id)
                .Skip((index - 1) * size).Take(size + 1)
                .Select(x => new { x.Id, x.ActorUserId, x.Action, x.ResourceType, x.ResourceId, x.Decision, x.Outcome, x.CorrelationId, x.OccurredAt, x.TargetTenantId })
                .ToListAsync(ct);
            return Results.Ok(new { items = rows.Take(size), page = index, hasMore = rows.Count > size });
        }
        var events = await db.AuditEvents.AsNoTracking()
            .Where(x => x.TenantId == tenantId && (scopeType == "tenant" ? x.ProjectId == null : x.ProjectId == projectId))
            .OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id)
            .Skip((index - 1) * size).Take(size + 1)
            .Select(x => new { x.Id, x.ActorUserId, x.TenantId, x.ProjectId, x.Action, x.ResourceType, x.ResourceId, x.Decision, x.Outcome, x.CorrelationId, x.OccurredAt })
            .ToListAsync(ct);
        return Results.Ok(new { items = events.Take(size), page = index, hasMore = events.Count > size });
    }

    private static async Task<IResult> ReadGrantsAsync(string scopeType, Guid? tenantId, Guid? projectId,
        ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration, PermissionAuthorizationService permissions,
        RoleAccessReadService reader, CancellationToken ct)
    {
        var scope = new PermissionScope(scopeType, tenantId, projectId);
        var valid = scopeType switch
        {
            "platform" => tenantId is null && projectId is null,
            "tenant" => tenantId is not null && projectId is null,
            "project" => tenantId is not null && projectId is not null,
            _ => false,
        };
        if (!valid) return Results.BadRequest(new { error = "invalid_scope" });
        var actorId = await ResolveActorIdAsync(principal, db, configuration, ct);
        if (actorId is null) return Results.Unauthorized();
        var decision = await permissions.EvaluateAsync(actorId.Value, "rbac.catalog.read", scope, ct);
        if (!decision.Allowed) return Results.Problem(title: "Permission matrix access denied.", statusCode: StatusCodes.Status403Forbidden,
            extensions: new Dictionary<string, object?> { ["code"] = decision.ReasonCode });
        return Results.Ok(await reader.GetPermissionGrantsAsync(scope, ct));
    }

    private static async Task<IResult> ExecuteApiAsync(ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration,
        CancellationToken ct, Func<Guid, Task<RoleMutationResult>> action)
    {
        var actorId = await ResolveActorIdAsync(principal, db, configuration, ct);
        return actorId is null ? Results.Unauthorized() : ToResult(await action(actorId.Value));
    }

    private static async Task<IResult> ExecuteBrowserAsync(HttpContext context, IAntiforgery antiforgery, VgptDbContext db,
        IConfiguration configuration, CancellationToken ct, Func<Guid, Task<RoleMutationResult>> action)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { await antiforgery.ValidateRequestAsync(context); }
        catch (AntiforgeryValidationException) { return Results.BadRequest(new { error = "The role-management request could not be validated." }); }
        var actorId = await ResolveActorIdAsync(context.User, db, configuration, ct);
        return actorId is null ? Results.Unauthorized() : ToResult(await action(actorId.Value));
    }

    private static IResult ToResult(RoleMutationResult result) => result.StatusCode switch
    {
        StatusCodes.Status201Created => Results.Json(new { id = result.Id, code = result.Code }, statusCode: result.StatusCode),
        StatusCodes.Status204NoContent => Results.NoContent(),
        StatusCodes.Status400BadRequest => Results.BadRequest(new { error = result.Code }),
        StatusCodes.Status403Forbidden => Results.Problem(title: "Role management action denied.", statusCode: result.StatusCode, extensions: new Dictionary<string, object?> { ["code"] = result.Code }),
        StatusCodes.Status404NotFound => Results.NotFound(new { error = result.Code }),
        StatusCodes.Status409Conflict => Results.Conflict(new { error = result.Code }),
        _ => Results.Problem(statusCode: result.StatusCode),
    };

    private static async Task<Guid?> ResolveActorIdAsync(ClaimsPrincipal principal, VgptDbContext db, IConfiguration configuration, CancellationToken ct)
    {
        if (principal.Identity?.IsAuthenticated != true) return null;
        if (principal.FindFirst("vgpt_auth_provider")?.Value == "local-development" &&
            Guid.TryParse(principal.FindFirst("vgpt_user_id")?.Value, out var localUserId))
        {
            var localSubject = principal.FindFirst("sub")?.Value;
            return await db.Users.AsNoTracking().Where(x => x.Id == localUserId && x.IdentityIssuer == LocalDevelopmentAuthOptions.Issuer && x.IdentitySubject == localSubject && x.Status == "active")
                .Select(x => (Guid?)x.Id).SingleOrDefaultAsync(ct);
        }

        var issuer = principal.FindFirst("iss")?.Value ?? principal.FindFirst("sub")?.Issuer ?? configuration["Entra:Authority"];
        var subject = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(subject)) return null;
        return await db.Users.AsNoTracking().Where(x => x.IdentityIssuer == issuer && x.IdentitySubject == subject && x.Status == "active")
            .Select(x => (Guid?)x.Id).SingleOrDefaultAsync(ct);
    }
}

