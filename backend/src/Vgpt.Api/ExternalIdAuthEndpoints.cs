using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public static class ExternalIdIdentityClaims
{
    public static bool HasVerifiedIdentity(ClaimsPrincipal? principal)
    {
        if (principal?.Identity?.IsAuthenticated != true) return false;
        var issuer = principal.FindFirst("iss")?.Value ?? principal.FindFirst("sub")?.Issuer;
        var subject = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = principal.FindFirst("email")?.Value;
        var verified = principal.FindFirst("email_verified")?.Value;
        return !string.IsNullOrWhiteSpace(issuer) && !string.IsNullOrWhiteSpace(subject) &&
               !string.IsNullOrWhiteSpace(email) && string.Equals(verified, "true", StringComparison.OrdinalIgnoreCase);
    }
}

public static class ExternalIdAuthEndpoints
{
    public static void MapExternalIdAuthEndpoints(this WebApplication app)
    {
        const string cookies = VgptAuthenticationSchemes.Cookies;
        const string oidc = VgptAuthenticationSchemes.Oidc;

        app.MapGet("/bff/auth/csrf", (HttpContext context, IAntiforgery antiforgery) =>
        {
            NoStore(context);
            var tokens = antiforgery.GetAndStoreTokens(context);
            return Results.Ok(new { requestToken = tokens.RequestToken });
        }).AllowAnonymous();

        MapChallenge("/bff/auth/login", "login");
        MapChallenge("/bff/auth/register", "register");
        MapChallenge("/bff/auth/forgot-password", "recovery");

        app.MapGet("/bff/auth/complete", async (HttpContext context, ClaimsPrincipal principal, VgptDbContext db, CancellationToken ct) =>
        {
            NoStore(context);
            var user = await ResolveOrProvisionAsync(principal, db, ct);
            if (user is null) return Results.Redirect("/login?auth=profile-unavailable");
            var returnUrl = context.Request.Query["returnUrl"].ToString();
            return Results.LocalRedirect(SafeReturnUrl(returnUrl) ? returnUrl : "/");
        }).RequireAuthorization("BrowserSession");

        app.MapGet("/bff/auth/me", async (HttpContext context, ClaimsPrincipal principal, VgptDbContext db, CancellationToken ct) =>
        {
            NoStore(context);
            var user = await ResolveOrProvisionAsync(principal, db, ct);
            if (user is null) return Results.Unauthorized();
            return Results.Ok(new { user.Id, user.DisplayName, user.Email, user.Status });
        }).RequireAuthorization("BrowserSession");

        app.MapPost("/bff/auth/logout", async (HttpContext context, IAntiforgery antiforgery) =>
        {
            NoStore(context);
            try { await antiforgery.ValidateRequestAsync(context); }
            catch (AntiforgeryValidationException) { return Results.BadRequest(new { error = "The sign-out request could not be validated." }); }
            return Results.SignOut(new AuthenticationProperties { RedirectUri = "/login?auth=signed-out" }, [cookies, oidc]);
        }).RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/tenants", async (ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, CancellationToken ct) =>
        {
            var user = await ResolveOrProvisionAsync(principal, db, ct);
            if (user is null) return Results.Unauthorized();
            var rows = await (from m in db.TenantMemberships.AsNoTracking()
                              join t in db.Tenants.AsNoTracking() on m.TenantId equals t.Id
                              where m.UserId == user.Id && m.Status == "active" && t.Status == "active"
                              select new { t.Id, t.Name, t.Status, MembershipStatus = m.Status }).ToListAsync(ct);
            var permitted = new List<object>();
            foreach (var row in rows)
                if ((await authorization.EvaluateAsync(user.Id, "company.profile.read", new PermissionScope("tenant", row.Id), ct)).Allowed) permitted.Add(row);
            return Results.Ok(permitted);
        }).RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/tenants/{tenantId:guid}/members", async (Guid tenantId, int? page, int? pageSize, ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, RoleAccessReadService roles, CancellationToken ct) =>
        {
            var user = await ResolveOrProvisionAsync(principal, db, ct);
            if (user is null) return Results.Unauthorized();
            var decision = await authorization.EvaluateAsync(user.Id, "company.members.read", new PermissionScope("tenant", tenantId), ct);
            if (!decision.Allowed) return Results.Problem("Company membership access is denied.", statusCode: StatusCodes.Status403Forbidden);
            return Results.Ok(await roles.GetCompanyMembersAsync(tenantId, page ?? 1, pageSize ?? 50, ct));
        }).RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/projects", async (ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, CancellationToken ct) =>
        {
            var user = await ResolveOrProvisionAsync(principal, db, ct);
            if (user is null) return Results.Unauthorized();
            var rows = await (from m in db.ProjectMemberships.AsNoTracking()
                              join p in db.Projects.AsNoTracking() on new { m.TenantId, m.ProjectId } equals new { p.TenantId, ProjectId = p.Id }
                              join tm in db.TenantMemberships.AsNoTracking() on new { m.TenantId, m.UserId } equals new { tm.TenantId, tm.UserId }
                              where m.UserId == user.Id && m.Status == "active" && p.Status == "active" && tm.Status == "active"
                              select new { p.Id, m.TenantId, p.Name, p.Description, p.Status, MembershipStatus = m.Status }).ToListAsync(ct);
            var permitted = new List<object>();
            foreach (var row in rows)
                if ((await authorization.EvaluateAsync(user.Id, "project.metadata.read", new PermissionScope("project", row.TenantId, row.Id), ct)).Allowed) permitted.Add(row);
            return Results.Ok(permitted);
        }).RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/tenants/{tenantId:guid}/projects/{projectId:guid}/members", async (Guid tenantId, Guid projectId, int? page, int? pageSize, ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, RoleAccessReadService roles, CancellationToken ct) =>
        {
            var user = await ResolveOrProvisionAsync(principal, db, ct);
            if (user is null) return Results.Unauthorized();
            var decision = await authorization.EvaluateAsync(user.Id, "project.members.read", new PermissionScope("project", tenantId, projectId), ct);
            if (!decision.Allowed) return Results.Problem("Project membership access is denied.", statusCode: StatusCodes.Status403Forbidden);
            return Results.Ok(await roles.GetProjectMembersAsync(tenantId, projectId, page ?? 1, pageSize ?? 50, ct));
        }).RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/roles", async (RoleAccessReadService roles, CancellationToken ct) =>
            Results.Ok(await roles.GetCatalogueAsync(ct)))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/permission-definitions", async (VgptDbContext db, CancellationToken ct) =>
            Results.Ok(await db.PermissionDefinitions.AsNoTracking().OrderBy(x => x.PermissionKey).ThenByDescending(x => x.Version)
                .Select(x => new { permissionKey = x.PermissionKey, version = x.Version, resourceType = x.ResourceType, action = x.Action, compatibleScopes = x.CompatibleScopes, enabled = x.IsEnabled, requiresHumanApproval = x.RequiresHumanApproval, description = x.Description }).ToListAsync(ct)))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/access/me", async (ClaimsPrincipal principal, VgptDbContext db, RoleAccessReadService roles, CancellationToken ct) =>
        {
            var user = await ResolveOrProvisionAsync(principal, db, ct);
            if (user is null) return Results.Unauthorized();
            return Results.Ok(await roles.GetCurrentUserAccessAsync(user.Id, ct));
        }).RequireAuthorization("BrowserSession");

        void MapChallenge(string route, string intent)
        {
            app.MapGet(route, (HttpContext context, string? returnUrl, IConfiguration configuration) =>
            {
                NoStore(context);
                if (!IsConfigured(configuration))
                    return Results.Problem("Production authentication is not configured.", statusCode: StatusCodes.Status503ServiceUnavailable);

                var destination = SafeReturnUrl(returnUrl) ? returnUrl! : "/";
                var callback = QueryHelpers.AddQueryString("/bff/auth/complete", "returnUrl", destination);
                var properties = new AuthenticationProperties { RedirectUri = callback };
                properties.Items["vgpt.auth.intent"] = intent;
                return Results.Challenge(properties, [oidc]);
            }).AllowAnonymous();
        }
    }

    public static bool IsConfigured(IConfiguration configuration)
    {
        var authorityText = configuration["Entra:Authority"];
        var publicOriginText = configuration["Entra:PublicOrigin"];
        var clientId = configuration["Entra:ClientId"];
        var clientSecret = configuration["Entra:ClientSecret"];
        var validPublicOrigin = Uri.TryCreate(publicOriginText, UriKind.Absolute, out var publicOrigin) &&
                               publicOrigin.Scheme == Uri.UriSchemeHttps && publicOrigin.AbsolutePath == "/" &&
                               string.IsNullOrEmpty(publicOrigin.Query) && string.IsNullOrEmpty(publicOrigin.Fragment);
        return Uri.TryCreate(authorityText, UriKind.Absolute, out var authority) &&
               authority.Scheme == Uri.UriSchemeHttps &&
               authority.Host.EndsWith(".ciamlogin.com", StringComparison.OrdinalIgnoreCase) &&
               !authorityText!.Contains("not-configured", StringComparison.OrdinalIgnoreCase) &&
               validPublicOrigin &&
               Guid.TryParse(clientId, out _) &&
               !string.IsNullOrWhiteSpace(clientSecret) && !clientSecret.Contains("not-configured", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<Vgpt.Domain.User?> ResolveOrProvisionAsync(ClaimsPrincipal principal, VgptDbContext db, CancellationToken ct)
    {
        if (!ExternalIdIdentityClaims.HasVerifiedIdentity(principal)) return null;
        var issuer = principal.FindFirst("iss")?.Value ?? principal.FindFirst("sub")!.Issuer;
        var subject = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        var existing = await db.Users.SingleOrDefaultAsync(x => x.IdentityIssuer == issuer && x.IdentitySubject == subject, ct);
        if (existing is not null) return existing.Status == "active" ? existing : null;

        var user = new Vgpt.Domain.User
        {
            Id = Guid.NewGuid(), IdentityIssuer = issuer, IdentitySubject = subject,
            DisplayName = principal.FindFirst("name")?.Value,
            Email = principal.FindFirst("email")?.Value,
            Status = "active", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow,
        };
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
            return user;
        }
        catch (DbUpdateException exception) when (exception.InnerException is Npgsql.PostgresException { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation })
        {
            db.Entry(user).State = EntityState.Detached;
            var raced = await db.Users.SingleOrDefaultAsync(x => x.IdentityIssuer == issuer && x.IdentitySubject == subject, ct);
            return raced?.Status == "active" ? raced : null;
        }
    }

    private static bool SafeReturnUrl(string? value) => !string.IsNullOrWhiteSpace(value) && value.StartsWith('/') &&
        !value.StartsWith("//", StringComparison.Ordinal) && !value.Contains('\\');

    private static void NoStore(HttpContext context)
    {
        context.Response.Headers.CacheControl = "no-store";
        context.Response.Headers.Pragma = "no-cache";
    }
}
