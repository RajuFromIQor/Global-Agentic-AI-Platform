using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Vgpt.Api;

public sealed class DevelopmentTestAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.Authorization.ToString().StartsWith("Bearer dev:", StringComparison.Ordinal)) return Task.FromResult(AuthenticateResult.NoResult());
        var subject=Request.Headers.Authorization.ToString()["Bearer dev:".Length..].Trim();
        if (subject.Length is 0 or > 200) return Task.FromResult(AuthenticateResult.Fail("Invalid development test identity."));
        var claims=new[] { new Claim("sub",subject), new Claim("iss","https://vgpt-development-test.invalid/"), new Claim("name","Development Test Identity"), new Claim("email",$"{subject}@example.invalid") };
        var identity=new ClaimsIdentity(claims, Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}
