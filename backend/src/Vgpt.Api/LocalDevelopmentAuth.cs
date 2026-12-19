using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public static class VgptAuthenticationSchemes
{
    public const string Cookies = "vgpt.cookies";
    public const string Oidc = "vgpt.oidc";
    public const string EntraBearer = "vgpt.bearer";
    public const string ApiBearerSelector = "vgpt.api-bearer";
    public const string DevelopmentTest = "vgpt.development-test";
    public const string LocalDevelopmentBearer = "vgpt.local-development-bearer";
}

public sealed record LocalDevelopmentAuthOptions(string? Username, string? Password, string SigningKey)
{
    public const string Issuer = "https://vgpt.local-development.invalid/";
    public const string Audience = "vgpt-api-local-development";
    public static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);

    public static LocalDevelopmentAuthOptions? FromConfiguration(IConfiguration configuration)
    {
        var username = configuration["VGPT_LOCAL_AUTH_USERNAME"];
        var password = configuration["VGPT_LOCAL_AUTH_PASSWORD"];
        var signingKey = configuration["VGPT_LOCAL_AUTH_SIGNING_KEY"];
        if (string.IsNullOrEmpty(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
            return null;

        return new LocalDevelopmentAuthOptions(username, password, signingKey);
    }

    public static bool SecretEquals(string expected, string provided)
    {
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var providedBytes = Encoding.UTF8.GetBytes(provided);
        try
        {
            return expectedBytes.Length == providedBytes.Length &&
                   CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(expectedBytes);
            CryptographicOperations.ZeroMemory(providedBytes);
        }
    }

    public string CreateAccessToken(User user, DateTimeOffset expiresAt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims:
            [
            new Claim(JwtRegisteredClaimNames.Sub, user.IdentitySubject),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new Claim("name", user.DisplayName ?? user.IdentitySubject),
                new Claim("vgpt_user_id", user.Id.ToString()),
                new Claim("vgpt_auth_provider", "local-development")
            ],
            notBefore: DateTime.UtcNow,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public sealed record LocalDevelopmentSession(Guid UserId, string AccessToken, DateTimeOffset ExpiresAt);

public sealed class LocalDevelopmentSessionStore
{
    private readonly ConcurrentDictionary<string, LocalDevelopmentSession> _sessions = new(StringComparer.Ordinal);

    public string Add(LocalDevelopmentSession session)
    {
        var id = Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        _sessions[id] = session;
        return id;
    }

    public bool TryGet(string? id, out LocalDevelopmentSession session)
    {
        session = default!;
        if (string.IsNullOrWhiteSpace(id) || !_sessions.TryGetValue(id, out var found)) return false;
        if (found.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            _sessions.TryRemove(id, out _);
            return false;
        }

        session = found;
        return true;
    }

    public bool Remove(string? id) => !string.IsNullOrWhiteSpace(id) && _sessions.TryRemove(id, out _);
}

public interface ILocalDevelopmentUserProvisioner
{
    Task<User?> ResolveOrCreateAsync(string username, CancellationToken cancellationToken);
    Task<User?> FindActiveByIdAsync(Guid userId, CancellationToken cancellationToken);
}

public sealed class EfLocalDevelopmentUserProvisioner(VgptDbContext db) : ILocalDevelopmentUserProvisioner
{
    public Task<User?> FindActiveByIdAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Id == userId && x.Status == "active", cancellationToken);

    public async Task<User?> ResolveOrCreateAsync(string username, CancellationToken cancellationToken)
    {
        var user = await db.Users.SingleOrDefaultAsync(
            x => x.IdentityIssuer == LocalDevelopmentAuthOptions.Issuer && x.IdentitySubject == username,
            cancellationToken);
        if (user is not null) return user.Status == "active" ? user : null;

        user = new User
        {
            Id = Guid.NewGuid(),
            IdentityIssuer = LocalDevelopmentAuthOptions.Issuer,
            IdentitySubject = username,
            DisplayName = username,
            Status = "active",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return user;
    }
}
