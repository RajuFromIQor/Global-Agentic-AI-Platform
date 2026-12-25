using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using Vgpt.Application;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public static class ApprovalWorkflowEndpoints
{
    public static void MapApprovalWorkflowEndpoints(this WebApplication app)
    {
        app.MapPost("/api/approvals", async (ApprovalRequestCommand command, ClaimsPrincipal user, VgptDbContext db,
            IConfiguration config, ApprovalWorkflowService service, HttpContext http, CancellationToken ct) =>
            await WithActor(user, db, config, ct, actor => service.CreateAsync(actor, command, Correlation(http), ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapPost("/api/approvals/{id:guid}/decision", async (Guid id, ApprovalDecisionCommand command, ClaimsPrincipal user,
            VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
            await WithActor(user, db, config, ct, actor => service.DecideAsync(actor, id, command, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapPost("/api/approvals/{id:guid}/cancel", async (Guid id, CancelApprovalCommand command, ClaimsPrincipal user,
            VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
            await WithActor(user, db, config, ct, actor => service.CancelAsync(actor, id, command.Reason, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapPost("/api/approvals/{id:guid}/execute", async (Guid id, ClaimsPrincipal user, VgptDbContext db,
            IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
            await WithActor(user, db, config, ct, actor => service.ExecuteApprovedAsync(actor, id, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapGet("/api/approvals", async (string? state, string? scopeType, Guid? tenantId, Guid? projectId,
            ClaimsPrincipal user, VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
            await WithActor(user, db, config, ct, actor => service.ListAsync(actor, state, scopeType, tenantId, projectId, ct)))
            .RequireAuthorization("AuthenticatedApi");
        app.MapGet("/api/approvals/{id:guid}", async (Guid id, ClaimsPrincipal user, VgptDbContext db,
            IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
            await WithActor(user, db, config, ct, actor => service.GetAsync(actor, id, ct)))
            .RequireAuthorization("AuthenticatedApi");

            app.MapPost("/bff/api/approvals", async (ApprovalRequestCommand command, HttpContext http, IAntiforgery csrf,
                VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
                await BrowserWithActor(http, csrf, db, config, ct, actor => service.CreateAsync(actor, command, Correlation(http), ct)))
                .RequireAuthorization("BrowserSession");
            app.MapPost("/bff/api/approvals/{id:guid}/decision", async (Guid id, ApprovalDecisionCommand command, HttpContext http,
                IAntiforgery csrf, VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
                await BrowserWithActor(http, csrf, db, config, ct, actor => service.DecideAsync(actor, id, command, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapPost("/bff/api/approvals/{id:guid}/cancel", async (Guid id, CancelApprovalCommand command, HttpContext http,
                IAntiforgery csrf, VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
                await BrowserWithActor(http, csrf, db, config, ct, actor => service.CancelAsync(actor, id, command.Reason, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapPost("/bff/api/approvals/{id:guid}/execute", async (Guid id, HttpContext http, IAntiforgery csrf,
                VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
                await BrowserWithActor(http, csrf, db, config, ct, actor => service.ExecuteApprovedAsync(actor, id, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapGet("/bff/api/approvals", async (string? state, string? scopeType, Guid? tenantId, Guid? projectId,
                ClaimsPrincipal user, VgptDbContext db, IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
                await WithActor(user, db, config, ct, actor => service.ListAsync(actor, state, scopeType, tenantId, projectId, ct)))
                .RequireAuthorization("BrowserSession");
            app.MapGet("/bff/api/approvals/{id:guid}", async (Guid id, ClaimsPrincipal user, VgptDbContext db,
                IConfiguration config, ApprovalWorkflowService service, CancellationToken ct) =>
                await WithActor(user, db, config, ct, actor => service.GetAsync(actor, id, ct)))
                .RequireAuthorization("BrowserSession");
    }

    private static async Task<IResult> WithActor(ClaimsPrincipal principal, VgptDbContext db, IConfiguration config,
        CancellationToken ct, Func<Guid, Task<ApprovalResult>> action)
    {
        var id = await ResolveActor(principal, db, config, ct);
        return id is null ? Results.Unauthorized() : ToResult(await action(id.Value));
    }

    private static async Task<IResult> BrowserWithActor(HttpContext http, IAntiforgery csrf, VgptDbContext db,
        IConfiguration config, CancellationToken ct, Func<Guid, Task<ApprovalResult>> action)
    {
        http.Response.Headers.CacheControl = "no-store";
        try { await csrf.ValidateRequestAsync(http); }
        catch (AntiforgeryValidationException) { return Results.BadRequest(new { error = "approval_request_validation_failed" }); }
        return await WithActor(http.User, db, config, ct, action);
    }

    private static async Task<Guid?> ResolveActor(ClaimsPrincipal principal, VgptDbContext db, IConfiguration config, CancellationToken ct)
    {
        if (principal.Identity?.IsAuthenticated != true) return null;
        if (principal.FindFirst("vgpt_auth_provider")?.Value == "local-development" &&
            Guid.TryParse(principal.FindFirst("vgpt_user_id")?.Value, out var localId))
            return await db.Users.Where(x => x.Id == localId && x.Status == "active" && x.IdentityIssuer == LocalDevelopmentAuthOptions.Issuer && x.IdentitySubject == principal.FindFirst("sub")!.Value)
                .Select(x => (Guid?)x.Id).SingleOrDefaultAsync(ct);
        var issuer = principal.FindFirst("iss")?.Value ?? principal.FindFirst("sub")?.Issuer ?? config["Entra:Authority"];
        var subject = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(subject)) return null;
        return await db.Users.Where(x => x.IdentityIssuer == issuer && x.IdentitySubject == subject && x.Status == "active")
            .Select(x => (Guid?)x.Id).SingleOrDefaultAsync(ct);
    }

    private static string Correlation(HttpContext context) =>
        System.Diagnostics.Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

    private static IResult ToResult(ApprovalResult result) => result.StatusCode switch
    {
        200 => Results.Ok(result.Data ?? new { id = result.Id, code = result.Code }),
        201 => Results.Created($"/api/approvals/{result.Id:D}", new { id = result.Id, code = result.Code }),
        400 => Results.BadRequest(new { error = result.Code }),
        401 => Results.Unauthorized(),
        403 => Results.Problem(title: "Approval operation denied.", statusCode: 403, extensions: new Dictionary<string, object?> { ["code"] = result.Code }),
        404 => Results.NotFound(new { error = result.Code }),
        409 => Results.Conflict(new { error = result.Code }),
        503 => Results.Problem(title: "Approval execution is not enabled for this environment.", statusCode: 503, extensions: new Dictionary<string, object?> { ["code"] = result.Code }),
        _ => Results.Problem(statusCode: result.StatusCode),
    };
}

public sealed record CancelApprovalCommand(string Reason);
