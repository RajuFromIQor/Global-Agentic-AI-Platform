using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Collections.Concurrent;
using Vgpt.Api;
using Vgpt.Application;

namespace Vgpt.IntegrationTests;

public sealed class ApiAuthenticationTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;
    private readonly ApiFactory _factory;
    public ApiAuthenticationTests(ApiFactory factory) { _factory=factory; _client=factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect=false }); }

    [Fact]
    public async Task Health_endpoint_is_available_without_authentication()
    {
        using var response=await _client.GetAsync("/health");
        Assert.Equal(System.Net.HttpStatusCode.OK,response.StatusCode);
    }

    [Theory]
    [InlineData("/api/auth/me")]
    [InlineData("/api/tenants")]
    [InlineData("/api/projects")]
    [InlineData("/api/roles")]
    [InlineData("/api/access/me")]
    [InlineData("/api/permission-definitions")]
    [InlineData("/api/rbac/grants?scopeType=platform")]
    [InlineData("/api/tenants/00000000-0000-0000-0000-000000000001/members")]
    [InlineData("/api/tenants/00000000-0000-0000-0000-000000000001/projects/00000000-0000-0000-0000-000000000002/members")]
    public async Task Protected_endpoints_reject_missing_tokens(string path)
    {
        using var response=await _client.GetAsync(path);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized,response.StatusCode);
        Assert.Contains(_factory.Services.GetRequiredService<RecordingAuditWriter>().Events,x=>x.Action=="authorization.denied"&&x.Outcome=="unauthenticated");
    }

    [Theory]
    [InlineData("/bff/api/roles")]
    [InlineData("/bff/api/access/me")]
    [InlineData("/bff/api/permission-definitions")]
    [InlineData("/bff/api/rbac/grants?scopeType=platform")]
    [InlineData("/bff/api/tenants/00000000-0000-0000-0000-000000000001/members")]
    [InlineData("/bff/api/tenants/00000000-0000-0000-0000-000000000001/projects/00000000-0000-0000-0000-000000000002/members")]
    public async Task Role_and_access_BFF_endpoints_reject_missing_browser_sessions(string path)
    {
        using var response = await _client.GetAsync(path);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/rbac/permission-grants")]
    [InlineData("/api/rbac/permission-grants/00000000-0000-0000-0000-000000000001/revoke")]
    [InlineData("/api/rbac/permission-grants/revoke-at-scope")]
    [InlineData("/api/rbac/role-assignments")]
    [InlineData("/api/rbac/role-assignments/revoke")]
    public async Task Role_management_commands_reject_missing_bearer_tokens(string path)
    {
        using var response = await _client.PostAsJsonAsync(path, new
        {
            roleId = "10000000-0000-0000-0000-000000000004",
            targetUserId = "00000000-0000-0000-0000-000000000002",
            permissionKey = "project.metadata.read",
            definitionVersion = 1,
            effect = "allow",
            scope = new { type = "project", tenantId = "00000000-0000-0000-0000-000000000003", projectId = "00000000-0000-0000-0000-000000000004" },
        });
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/bff/api/rbac/permission-grants")]
    [InlineData("/bff/api/rbac/permission-grants/00000000-0000-0000-0000-000000000001/revoke")]
    [InlineData("/bff/api/rbac/permission-grants/revoke-at-scope")]
    [InlineData("/bff/api/rbac/role-assignments")]
    [InlineData("/bff/api/rbac/role-assignments/revoke")]
    public async Task Role_management_BFF_commands_reject_missing_browser_sessions(string path)
    {
        using var response = await _client.PostAsJsonAsync(path, new
        {
            roleId = "10000000-0000-0000-0000-000000000004",
            targetUserId = "00000000-0000-0000-0000-000000000002",
            permissionKey = "project.metadata.read",
            definitionVersion = 1,
            effect = "allow",
            scope = new { type = "project", tenantId = "00000000-0000-0000-0000-000000000003", projectId = "00000000-0000-0000-0000-000000000004" },
        });
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Development_test_authentication_rejects_malformed_test_identities()
    {
        using var request=new HttpRequestMessage(HttpMethod.Get,"/api/tenants");
        request.Headers.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer","dev: ");
        using var response=await _client.SendAsync(request);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized,response.StatusCode);
    }

    [Fact]
    public async Task Login_reports_missing_Entra_configuration_without_claiming_authentication_succeeded()
    {
        using var response=await _client.GetAsync("/api/auth/login");
        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable,response.StatusCode);
    }

    [Theory]
    [InlineData("/bff/auth/login")]
    [InlineData("/bff/auth/register")]
    [InlineData("/bff/auth/forgot-password")]
    public async Task External_ID_entry_points_fail_closed_when_provider_configuration_is_missing(string path)
    {
        using var factory = new ProductionExternalIdApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var response = await client.GetAsync(path);
        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public void External_ID_identity_requires_stable_issuer_subject_email_and_verified_email_claim()
    {
        var verified = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
        [
            new System.Security.Claims.Claim("iss", "https://issuer.example/"),
            new System.Security.Claims.Claim("sub", "stable-subject"),
            new System.Security.Claims.Claim("email", "person@example.test"),
            new System.Security.Claims.Claim("email_verified", "true"),
        ], "test"));
        var unverified = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
        [
            new System.Security.Claims.Claim("iss", "https://issuer.example/"),
            new System.Security.Claims.Claim("sub", "stable-subject"),
            new System.Security.Claims.Claim("email", "person@example.test"),
            new System.Security.Claims.Claim("email_verified", "false"),
        ], "test"));

        Assert.True(ExternalIdIdentityClaims.HasVerifiedIdentity(verified));
        Assert.False(ExternalIdIdentityClaims.HasVerifiedIdentity(unverified));
    }
}

public sealed class ProductionExternalIdApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Authentication:DevelopmentTestMode"] = "false",
        }));
    }
}

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Authentication:DevelopmentTestMode"] = "true",
        }));
        builder.ConfigureTestServices(services=>{
            services.RemoveAll<IAuditWriter>();
            services.AddSingleton<RecordingAuditWriter>();
            services.AddSingleton<IAuditWriter>(provider=>provider.GetRequiredService<RecordingAuditWriter>());
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
        });
    }

}

public sealed class RecordingAuditWriter : IAuditWriter
{
    private readonly ConcurrentQueue<AuditWrite> _events=[];
    public IReadOnlyCollection<AuditWrite> Events => _events.ToArray();
    public Task WriteAsync(AuditWrite entry, CancellationToken cancellationToken=default) { _events.Enqueue(entry); return Task.CompletedTask; }
}
