using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Vgpt.Domain;
using Vgpt.Infrastructure;
using Vgpt.Application;

namespace Vgpt.Api;

public sealed record LocalLoginRequest(string? Username, string? Password);
public sealed record DevelopmentRegistrationRequest(string? FullName, string? Email, string? Username, string? Password, string? ConfirmPassword);

public static class LocalDevelopmentAuthEndpoints
{
    public static void MapLocalDevelopmentAuthEndpoints(this WebApplication app)
    {
        app.MapGet("/bff/auth/csrf", (HttpContext context, IAntiforgery antiforgery) =>
        {
            SetNoStore(context);
            var tokens = antiforgery.GetAndStoreTokens(context);
            return Results.Ok(new { requestToken = tokens.RequestToken });
        }).AllowAnonymous();

        app.MapPost("/bff/auth/local-register", async (DevelopmentRegistrationRequest? request, HttpContext context, IConfiguration configuration, IAntiforgery antiforgery, VgptDbContext db, IPasswordHasher<User> hasher, ILoggerFactory loggerFactory, IWebHostEnvironment environment, CancellationToken ct) =>
        {
            SetNoStore(context);
            if (configuration.GetValue<bool>("Authentication:IsolatedFixtureMode")) return Results.NotFound();
            try { await antiforgery.ValidateRequestAsync(context); }
            catch (AntiforgeryValidationException exception)
            {
                if (environment.IsDevelopment())
                {
                    var logger = loggerFactory.CreateLogger(nameof(LocalDevelopmentAuthEndpoints));

                    static string OriginAuthority(string? value) =>
                        Uri.TryCreate(value, UriKind.Absolute, out var uri) ? uri.GetLeftPart(UriPartial.Authority) : "absent-or-invalid";

                    logger.LogWarning(
                        "Development registration antiforgery validation failed. ExceptionType={ExceptionType} ExceptionMessage={ExceptionMessage} HasAntiforgeryCookie={HasAntiforgeryCookie} HasRequestTokenHeader={HasRequestTokenHeader} Scheme={Scheme} Host={Host} OriginAuthority={OriginAuthority} RefererAuthority={RefererAuthority}",
                        exception.GetType().FullName,
                        exception.Message,
                        context.Request.Cookies.ContainsKey("__Host-vgpt.csrf"),
                        context.Request.Headers.ContainsKey("X-VGPT-CSRF"),
                        context.Request.Scheme,
                        context.Request.Host.Value,
                        OriginAuthority(context.Request.Headers.Origin),
                        OriginAuthority(context.Request.Headers.Referer));
                }

                return Results.BadRequest(new { error = "The registration request could not be validated." });
            }
            var fullName = request?.FullName?.Trim(); var email = request?.Email?.Trim().ToLowerInvariant(); var username = request?.Username?.Trim(); var password = request?.Password;
            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 200 || string.IsNullOrWhiteSpace(email) || email.Length > 320 || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email) || string.IsNullOrWhiteSpace(username) || username.Length is < 3 or > 64 || !System.Text.RegularExpressions.Regex.IsMatch(username, "^[A-Za-z0-9._-]+$") || password is null || password.Length is < 12 or > 128 || !password.Any(char.IsLetter) || !password.Any(char.IsDigit) || !string.Equals(password, request?.ConfirmPassword, StringComparison.Ordinal))
                return Results.BadRequest(new { error = "Check the registration details and password requirements." });
            if (!context.Request.IsHttps && !IsLoopbackHost(context.Request.Host.Host)) return Results.BadRequest(new { error = "Development registration requires HTTPS or loopback." });
            await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
            var emailTaken = await db.Users.AnyAsync(u => u.Email != null && u.Email.ToLower() == email, ct);
            var usernameNormalized = username.ToUpperInvariant();
            var usernameTaken = await db.DevelopmentUserCredentials.AnyAsync(c => c.UsernameNormalized == usernameNormalized, ct);
            var namespaceCollision = await db.DevelopmentUserCredentials.AnyAsync(c => c.EmailNormalized.ToUpper() == usernameNormalized || c.UsernameNormalized == email.ToUpperInvariant(), ct);
            var configuredUsername = configuration["VGPT_LOCAL_AUTH_USERNAME"];
            var conflictsWithConfiguredUser = !string.IsNullOrWhiteSpace(configuredUsername) && LocalDevelopmentAuthOptions.SecretEquals(configuredUsername.Trim().ToUpperInvariant(), usernameNormalized);
            if (emailTaken || usernameTaken || namespaceCollision || conflictsWithConfiguredUser) return Results.Conflict(new { error = "An account with those details already exists." });
            var now = DateTimeOffset.UtcNow;
            var user = new User { Id = Guid.NewGuid(), IdentityIssuer = LocalDevelopmentAuthOptions.Issuer, IdentitySubject = usernameNormalized, DisplayName = fullName, Email = email, Status = "active", CreatedAt = now, UpdatedAt = now };
            db.Users.Add(user);
            db.DevelopmentUserCredentials.Add(new DevelopmentUserCredential { UserId = user.Id, Username = username, UsernameNormalized = usernameNormalized, EmailNormalized = email, PasswordHash = hasher.HashPassword(user, password), CreatedAt = now });
            try { await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); }
            catch (DbUpdateException) { return Results.Conflict(new { error = "An account with those details already exists." }); }
            return Results.Created("/bff/auth/me", new { registered = true });
        }).AllowAnonymous();

        app.MapPost("/bff/auth/local-login", async (
            LocalLoginRequest? request,
            HttpContext context,
            IConfiguration configuration,
            VgptDbContext db,
            IPasswordHasher<User> hasher,
            IAntiforgery antiforgery,
            ILocalDevelopmentUserProvisioner users,
            LocalDevelopmentSessionStore sessions,
            IAuditWriter audit,
            CancellationToken cancellationToken) =>
        {
            SetNoStore(context);
            if (configuration.GetValue<bool>("Authentication:IsolatedFixtureMode")) return Results.NotFound();
            if (!context.Request.IsHttps && !IsLoopbackHost(context.Request.Host.Host))
                return Results.BadRequest(new { error = "Local development sign-in requires a secure or loopback connection." });

            try
            {
                await antiforgery.ValidateRequestAsync(context);
            }
            catch (AntiforgeryValidationException)
            {
                return Results.BadRequest(new { error = "The sign-in request could not be validated." });
            }

            var options = LocalDevelopmentAuthOptions.FromConfiguration(configuration);
            if (options is null)
                return Results.Json(new { error = "Local development authentication is not configured." }, statusCode: StatusCodes.Status503ServiceUnavailable);

            var username = request?.Username ?? string.Empty;
            var password = request?.Password ?? string.Empty;
            User? user = null;
            var envCredentialMatch = !string.IsNullOrWhiteSpace(options.Username) && !string.IsNullOrEmpty(options.Password) &&
                LocalDevelopmentAuthOptions.SecretEquals(options.Username, username) & LocalDevelopmentAuthOptions.SecretEquals(options.Password, password);
            if (envCredentialMatch) user = await users.ResolveOrCreateAsync(options.Username!, cancellationToken);
            else if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrEmpty(password))
            {
                var normalized = username.Trim().ToUpperInvariant();
                var match = await (from c in db.DevelopmentUserCredentials
                                   join u in db.Users on c.UserId equals u.Id
                                   where c.UsernameNormalized == normalized || (u.Email != null && u.Email.ToLower() == username.Trim().ToLower())
                                   select new { Credential = c, User = u }).SingleOrDefaultAsync(cancellationToken);
                if (match is not null)
                {
                    user = match.User.Status == "active" ? match.User : null;
                    if (user is null || hasher.VerifyHashedPassword(user, match.Credential.PasswordHash, password) == PasswordVerificationResult.Failed) user = null;
                }
            }
            if (user is null)
            {
                await WriteAuthAuditAsync(audit, "authentication.local_login", "failure", null, StatusCodes.Status401Unauthorized, context, cancellationToken);
                return Results.Unauthorized();
            }

            var expiresAt = DateTimeOffset.UtcNow.Add(LocalDevelopmentAuthOptions.SessionLifetime);
            var accessToken = options.CreateAccessToken(user, expiresAt);
            var sessionId = sessions.Add(new LocalDevelopmentSession(user.Id, accessToken, expiresAt));
            var claims = new List<Claim>
            {
                new("iss", LocalDevelopmentAuthOptions.Issuer),
                new("sub", user.IdentitySubject),
                new("name", user.DisplayName ?? user.IdentitySubject),
                new("vgpt_user_id", user.Id.ToString()),
                new("vgpt_local_session", sessionId)
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, VgptAuthenticationSchemes.Cookies));
            try
            {
                await WriteAuthAuditAsync(audit, "authentication.local_login", "success", user.Id, StatusCodes.Status200OK, context, cancellationToken);
                await context.SignInAsync(
                    VgptAuthenticationSchemes.Cookies,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        AllowRefresh = false,
                        IssuedUtc = DateTimeOffset.UtcNow,
                        ExpiresUtc = expiresAt
                    });
            }
            catch
            {
                sessions.Remove(sessionId);
                throw;
            }

            return Results.Ok(new { authenticated = true });
        }).AllowAnonymous();

        app.MapGet("/bff/auth/me", async (
            HttpContext context,
            LocalDevelopmentSessionStore sessions,
            ILocalDevelopmentUserProvisioner users,
            CancellationToken cancellationToken) =>
        {
            SetNoStore(context);
            var sessionId = context.User.FindFirstValue("vgpt_local_session");
            if (!sessions.TryGet(sessionId, out var session))
            {
                await context.SignOutAsync(VgptAuthenticationSchemes.Cookies);
                return Results.Unauthorized();
            }

            var user = await users.FindActiveByIdAsync(session.UserId, cancellationToken);
            if (user is null)
            {
                sessions.Remove(sessionId);
                await context.SignOutAsync(VgptAuthenticationSchemes.Cookies);
                return Results.Unauthorized();
            }

            return Results.Ok(new { user.Id, user.DisplayName, user.Email, user.Status });
        }).RequireAuthorization("BrowserSession");

        app.MapPost("/bff/auth/logout", async (
            HttpContext context,
            LocalDevelopmentSessionStore sessions,
            IAntiforgery antiforgery,
            IAuditWriter audit,
            CancellationToken cancellationToken) =>
        {
            SetNoStore(context);
            try
            {
                await antiforgery.ValidateRequestAsync(context);
            }
            catch (AntiforgeryValidationException)
            {
                return Results.BadRequest(new { error = "The sign-out request could not be validated." });
            }

            var sessionId = context.User.FindFirstValue("vgpt_local_session");
            sessions.TryGet(sessionId, out var session);
            sessions.Remove(sessionId);
            await context.SignOutAsync(VgptAuthenticationSchemes.Cookies);
            await WriteAuthAuditAsync(audit, "authentication.local_logout", "success", session?.UserId, StatusCodes.Status204NoContent, context, cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/tenants", (HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, "/api/tenants", cancellationToken))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/tenants/{tenantId:guid}/members", (Guid tenantId, HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, $"/api/tenants/{tenantId:D}/members{context.Request.QueryString}", cancellationToken))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/projects", (HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, "/api/projects", cancellationToken))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/tenants/{tenantId:guid}/projects/{projectId:guid}/members", (Guid tenantId, Guid projectId, HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, $"/api/tenants/{tenantId:D}/projects/{projectId:D}/members{context.Request.QueryString}", cancellationToken))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/roles", (HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, "/api/roles", cancellationToken))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/permission-definitions", (HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, "/api/permission-definitions", cancellationToken))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/access/me", (HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, "/api/access/me", cancellationToken))
            .RequireAuthorization("BrowserSession");

        app.MapGet("/bff/api/rbac/grants", (HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, $"/api/rbac/grants{context.Request.QueryString}", cancellationToken))
            .RequireAuthorization("BrowserSession");
        app.MapGet("/bff/api/rbac/audit", (HttpContext context, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardGetAsync(context, sessions, clients, $"/api/rbac/audit{context.Request.QueryString}", cancellationToken))
            .RequireAuthorization("BrowserSession");
        app.MapPost("/bff/api/rbac/permission-grants", (RolePermissionGrantCommand command, HttpContext context, IAntiforgery antiforgery, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardPostAsync(context, antiforgery, sessions, clients, "/api/rbac/permission-grants", command, cancellationToken))
            .RequireAuthorization("BrowserSession");
        app.MapPost("/bff/api/rbac/permission-grants/{grantId:guid}/revoke", (Guid grantId, HttpContext context, IAntiforgery antiforgery, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardPostAsync(context, antiforgery, sessions, clients, $"/api/rbac/permission-grants/{grantId:D}/revoke", new { }, cancellationToken))
            .RequireAuthorization("BrowserSession");
        app.MapPost("/bff/api/rbac/permission-grants/revoke-at-scope", (RolePermissionGrantCommand command, HttpContext context, IAntiforgery antiforgery, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardPostAsync(context, antiforgery, sessions, clients, "/api/rbac/permission-grants/revoke-at-scope", command, cancellationToken))
            .RequireAuthorization("BrowserSession");
        app.MapPost("/bff/api/rbac/role-assignments", (RoleAssignmentCommand command, HttpContext context, IAntiforgery antiforgery, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardPostAsync(context, antiforgery, sessions, clients, "/api/rbac/role-assignments", command, cancellationToken))
            .RequireAuthorization("BrowserSession");
        app.MapPost("/bff/api/rbac/role-assignments/revoke", (RoleAssignmentCommand command, HttpContext context, IAntiforgery antiforgery, LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, CancellationToken cancellationToken) =>
            ForwardPostAsync(context, antiforgery, sessions, clients, "/api/rbac/role-assignments/revoke", command, cancellationToken))
            .RequireAuthorization("BrowserSession");
    }

    private static async Task<IResult> ForwardGetAsync(
        HttpContext context,
        LocalDevelopmentSessionStore sessions,
        IHttpClientFactory clients,
        string path,
        CancellationToken cancellationToken)
    {
        SetNoStore(context);
        var sessionId = context.User.FindFirstValue("vgpt_local_session");
        if (!sessions.TryGet(sessionId, out var session))
        {
            await context.SignOutAsync(VgptAuthenticationSchemes.Cookies);
            return Results.Unauthorized();
        }

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", session.AccessToken);
            var configuration = context.RequestServices.GetRequiredService<IConfiguration>();
            if (configuration.GetValue<bool>("Authentication:IsolatedFixtureMode"))
                request.Headers.TryAddWithoutValidation(IsolatedFixtureMode.HeaderName, configuration["VGPT_ISOLATED_FIXTURE_KEY"]);
            using var response = await clients.CreateClient("vgpt-resource-api").SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var status = response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden
                    ? (int)response.StatusCode
                    : StatusCodes.Status503ServiceUnavailable;
                return Results.Json(new { error = status == StatusCodes.Status401Unauthorized ? "unauthenticated" : "request_unavailable" }, statusCode: status);
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return Results.Content(body, response.Content.Headers.ContentType?.ToString() ?? "application/json", statusCode: (int)response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return Results.Json(new { error = "request_unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Results.Json(new { error = "request_unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }

    private static async Task<IResult> ForwardPostAsync(HttpContext context, IAntiforgery antiforgery,
        LocalDevelopmentSessionStore sessions, IHttpClientFactory clients, string path, object requestBody,
        CancellationToken cancellationToken)
    {
        SetNoStore(context);
        try { await antiforgery.ValidateRequestAsync(context); }
        catch (AntiforgeryValidationException)
        {
            return Results.BadRequest(new { error = "The role-management request could not be validated." });
        }

        var sessionId = context.User.FindFirstValue("vgpt_local_session");
        if (!sessions.TryGet(sessionId, out var session))
        {
            await context.SignOutAsync(VgptAuthenticationSchemes.Cookies);
            return Results.Unauthorized();
        }

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = System.Net.Http.Json.JsonContent.Create(requestBody) };
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", session.AccessToken);
            var configuration = context.RequestServices.GetRequiredService<IConfiguration>();
            if (configuration.GetValue<bool>("Authentication:IsolatedFixtureMode"))
                request.Headers.TryAddWithoutValidation(IsolatedFixtureMode.HeaderName, configuration["VGPT_ISOLATED_FIXTURE_KEY"]);
            using var response = await clients.CreateClient("vgpt-resource-api").SendAsync(request, cancellationToken);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                return Results.Json(new { error = response.StatusCode == HttpStatusCode.Unauthorized ? "unauthenticated" : "request_denied" }, statusCode: (int)response.StatusCode);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return response.StatusCode == HttpStatusCode.NoContent
                ? Results.NoContent()
                : Results.Content(body, response.Content.Headers.ContentType?.ToString() ?? "application/json", statusCode: (int)response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return Results.Json(new { error = "request_unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Results.Json(new { error = "request_unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }

    private static async Task WriteAuthAuditAsync(
        IAuditWriter audit,
        string action,
        string outcome,
        Guid? userId,
        int statusCode,
        HttpContext context,
        CancellationToken cancellationToken) =>
        await audit.WriteAsync(
            new AuditWrite(
                "platform", null, null, userId, userId is null ? "system" : "human", action,
                "authentication_session", null, "authn", outcome,
                System.Diagnostics.Activity.Current?.TraceId.ToString(), null, null,
                new Dictionary<string, string?>
                {
                    ["category"] = "authentication_authorization",
                    ["source"] = "api",
                    ["reasonCode"] = $"http_{statusCode}"
                }),
            cancellationToken);

    private static bool IsLoopbackHost(string host)
    {
        if (string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase)) return true;
        return IPAddress.TryParse(host, out var address) && IPAddress.IsLoopback(address);
    }

    private static void SetNoStore(HttpContext context) => context.Response.Headers.CacheControl = "no-store";
}
