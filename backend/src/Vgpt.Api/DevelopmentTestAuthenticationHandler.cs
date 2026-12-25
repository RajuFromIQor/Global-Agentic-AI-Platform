using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public sealed class DevelopmentTestAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
    UrlEncoder encoder, IConfiguration configuration, VgptDbContext db) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.Authorization.ToString().StartsWith("Bearer dev:", StringComparison.Ordinal)) return AuthenticateResult.NoResult();
        var subject=Request.Headers.Authorization.ToString()["Bearer dev:".Length..].Trim();
        if (subject.Length is 0 or > 200) return AuthenticateResult.Fail("Invalid development test identity.");
        var isolated = configuration.GetValue<bool>("Authentication:IsolatedFixtureMode");
        var issuer = isolated ? IsolatedFixtureMode.IdentityIssuer : "https://vgpt-development-test.invalid/";
        if (isolated)
        {
            if (!Request.IsHttps || Context.Connection.RemoteIpAddress is not { } remote || !System.Net.IPAddress.IsLoopback(remote))
                return AuthenticateResult.Fail("Isolated test API requires loopback HTTPS.");
            if (!IsolatedFixtureMode.ValidKey(Request.Headers[IsolatedFixtureMode.HeaderName], configuration))
                return AuthenticateResult.Fail("Isolated test authorization is required.");
            if (!await db.Users.AsNoTracking().AnyAsync(x => x.IdentityIssuer == issuer && x.IdentitySubject == subject && x.Status == "active"))
                return AuthenticateResult.Fail("Isolated test identity is unavailable.");
        }
        var claims=new[] { new Claim("sub",subject), new Claim("iss",issuer), new Claim("name","Development Test Identity"), new Claim("email",$"{subject}@example.invalid") };
        var identity=new ClaimsIdentity(claims, Scheme.Name);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name));
    }
}
