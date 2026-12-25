using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

/// <summary>Guard for a separate, loopback-only Q-04 fixture host. Never enable on the normal Development API.</summary>
public static class IsolatedFixtureMode
{
    public const string IdentityIssuer = "vgpt-synthetic-fixture";
    public const string HeaderName = "X-VGPT-ISOLATED-FIXTURE-KEY";

    public static void ValidateStartup(IWebHostEnvironment environment, IConfiguration configuration, string connectionString)
    {
        if (!environment.IsDevelopment()) throw new InvalidOperationException("Isolated fixtures require Development.");
        var database = configuration["VGPT_RBAC_TEST_DATABASE"];
        var parsed = new NpgsqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(database) || !database.StartsWith("vgpt_q04_test_", StringComparison.Ordinal) ||
            configuration["VGPT_DB_NAME"] != database || parsed.Database != database ||
            parsed.Port != 5432 || !IsLoopback(parsed.Host) ||
            configuration.GetValue<bool>("Database:SeedDevelopmentData") ||
            configuration.GetValue<bool>("Q04:PrivilegedExecutionEnabled") ||
            configuration.GetValue<bool>("Q11:AuthorityConfigurationEstablished"))
            throw new InvalidOperationException("Isolated fixture mode requires a dedicated local migrated database and disabled privileged execution.");
        if (string.IsNullOrWhiteSpace(configuration["VGPT_ISOLATED_FIXTURE_KEY"]) || !ValidSecretFormat(configuration["VGPT_ISOLATED_FIXTURE_KEY"]!))
            throw new InvalidOperationException("A random 256-bit isolated fixture key is required.");
        var urls = configuration["urls"] ?? configuration["ASPNETCORE_URLS"];
        if (urls is null || urls.Split(';', StringSplitOptions.RemoveEmptyEntries) is not [var only] ||
            !Uri.TryCreate(only, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
            !IsLoopback(uri.Host) || uri.Port == 7005 ||
            !Uri.TryCreate(configuration["VGPT_LOCAL_API_BASE_URL"], UriKind.Absolute, out var resourceUri) ||
            resourceUri.Scheme != Uri.UriSchemeHttps || resourceUri.Host != uri.Host || resourceUri.Port != uri.Port ||
            configuration.GetSection("Kestrel:Endpoints").GetChildren().Any())
            throw new InvalidOperationException("Isolated fixture mode requires one dedicated loopback HTTPS binding.");
        var keys = configuration["DataProtection:KeyRingPath"] ?? configuration["VGPT_DATA_PROTECTION_KEYS_PATH"];
        if (string.IsNullOrWhiteSpace(keys) || !Path.GetFileName(Path.GetFullPath(keys)).StartsWith("vgpt-q04-test-keys", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Isolated fixture mode requires a dedicated Data Protection key ring.");
    }

    public static async Task ValidateDatabaseAsync(VgptDbContext db, IConfiguration configuration)
    {
        var expected = configuration["VGPT_RBAC_TEST_DATABASE"];
        await db.Database.OpenConnectionAsync();
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SELECT current_database()";
        var actual = (string?)await command.ExecuteScalarAsync();
        if (actual != expected || (await db.Database.GetPendingMigrationsAsync()).Any() ||
            !await db.Users.AsNoTracking().AnyAsync(x => x.IdentityIssuer == IdentityIssuer))
            throw new InvalidOperationException("Isolated fixture database identity, migrations or synthetic records are invalid.");
    }

    public static bool ValidKey(string? supplied, IConfiguration configuration)
    {
        var expected = configuration["VGPT_ISOLATED_FIXTURE_KEY"];
        if (string.IsNullOrEmpty(supplied) || string.IsNullOrEmpty(expected) || !ValidSecretFormat(expected)) return false;
        var a = Encoding.UTF8.GetBytes(supplied);
        var b = Encoding.UTF8.GetBytes(expected);
        return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
    }

    private static bool ValidSecretFormat(string value)
    {
        try
        {
            var bytes = Convert.FromBase64String(value);
            return bytes.Length >= 32 && bytes.Any(x => x != 0);
        }
        catch (FormatException) { return false; }
    }

    public static bool IsLoopback(string? host) => string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase) ||
        IPAddress.TryParse(host, out var address) && IPAddress.IsLoopback(address);
}

public sealed record FixtureSessionRequest(string? Subject);

public static class IsolatedFixtureAuthEndpoints
{
    public static void MapIsolatedFixtureAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/bff/auth/fixture-session", async (FixtureSessionRequest request, HttpContext context,
            IConfiguration configuration, IAntiforgery csrf, VgptDbContext db, LocalDevelopmentSessionStore sessions,
            CancellationToken ct) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            if (!context.Request.IsHttps || context.Connection.RemoteIpAddress is not { } remote || !IPAddress.IsLoopback(remote) ||
                !IsolatedFixtureMode.ValidKey(context.Request.Headers[IsolatedFixtureMode.HeaderName], configuration))
                return Results.Unauthorized();
            try { await csrf.ValidateRequestAsync(context); }
            catch (AntiforgeryValidationException) { return Results.BadRequest(new { error = "invalid_antiforgery" }); }
            if (request.Subject is null || !System.Text.RegularExpressions.Regex.IsMatch(request.Subject, "^fixture-user-[0-9]{1,3}$"))
                return Results.BadRequest(new { error = "invalid_fixture_subject" });
            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.IdentityIssuer == IsolatedFixtureMode.IdentityIssuer &&
                x.IdentitySubject == request.Subject && x.Status == "active", ct);
            if (user is null) return Results.Unauthorized();
            var expires = DateTimeOffset.UtcNow.AddMinutes(30);
            var sessionId = sessions.Add(new LocalDevelopmentSession(user.Id, "dev:" + user.IdentitySubject, expires));
            var claims = new[]
            {
                new System.Security.Claims.Claim("iss", IsolatedFixtureMode.IdentityIssuer),
                new System.Security.Claims.Claim("sub", user.IdentitySubject),
                new System.Security.Claims.Claim("name", user.DisplayName ?? user.IdentitySubject),
                new System.Security.Claims.Claim("vgpt_user_id", user.Id.ToString()),
                new System.Security.Claims.Claim("vgpt_local_session", sessionId),
            };
            var principal = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(claims, VgptAuthenticationSchemes.Cookies));
            await context.SignInAsync(VgptAuthenticationSchemes.Cookies, principal, new AuthenticationProperties
            { IsPersistent = false, AllowRefresh = false, IssuedUtc = DateTimeOffset.UtcNow, ExpiresUtc = expires });
            return Results.Ok(new { authenticated = true });
        }).AllowAnonymous();
    }
}
