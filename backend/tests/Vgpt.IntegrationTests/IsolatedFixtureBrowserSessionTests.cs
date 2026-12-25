using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vgpt.Api;

namespace Vgpt.IntegrationTests;

public sealed class IsolatedFixtureBrowserSessionTests
{
    [Fact]
    public async Task Fixture_session_requires_secret_and_existing_active_identity_then_uses_normal_authorization()
    {
        var database = Environment.GetEnvironmentVariable("VGPT_RBAC_TEST_DATABASE");
        var user = Environment.GetEnvironmentVariable("VGPT_DB_USER");
        var password = Environment.GetEnvironmentVariable("VGPT_DB_PASSWORD");
        if (string.IsNullOrWhiteSpace(database) || !database.StartsWith("vgpt_q04_test_", StringComparison.Ordinal) ||
            Environment.GetEnvironmentVariable("VGPT_DB_NAME") != database || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
            throw Xunit.Sdk.SkipException.ForSkip("Set isolated VGPT_RBAC_TEST_DATABASE, VGPT_DB_NAME and process-only VGPT_DB credentials.");

        using var factory = new FixtureApiFactory(database, user, password);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        { BaseAddress = new Uri("https://localhost:7443"), AllowAutoRedirect = false, HandleCookies = true });
        using var csrfResponse = await client.GetAsync("/bff/auth/csrf");
        Assert.Equal(HttpStatusCode.OK, csrfResponse.StatusCode);
        var csrf = (await csrfResponse.Content.ReadFromJsonAsync<CsrfResult>())!.RequestToken;

        using var missingKey = new HttpRequestMessage(HttpMethod.Post, "/bff/auth/fixture-session")
        { Content = JsonContent.Create(new { subject = "fixture-user-0" }) };
        missingKey.Headers.Add("X-VGPT-CSRF", csrf);
        using var missingKeyResponse = await client.SendAsync(missingKey);
        Assert.Equal(HttpStatusCode.Unauthorized, missingKeyResponse.StatusCode);

        using var disabled = new HttpRequestMessage(HttpMethod.Post, "/bff/auth/fixture-session")
        { Content = JsonContent.Create(new { subject = "fixture-user-63" }) };
        disabled.Headers.Add("X-VGPT-CSRF", csrf);
        disabled.Headers.Add(IsolatedFixtureMode.HeaderName, factory.Secret);
        using var disabledResponse = await client.SendAsync(disabled);
        Assert.Equal(HttpStatusCode.Unauthorized, disabledResponse.StatusCode);

        using var login = new HttpRequestMessage(HttpMethod.Post, "/bff/auth/fixture-session")
        { Content = JsonContent.Create(new { subject = "fixture-user-0" }) };
        login.Headers.Add("X-VGPT-CSRF", csrf);
        login.Headers.Add(IsolatedFixtureMode.HeaderName, factory.Secret);
        using var loginResponse = await client.SendAsync(login);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.Contains("__Host-vgpt.session=", Assert.Single(loginResponse.Headers.GetValues("Set-Cookie")));
        using var me = await client.GetAsync("/bff/auth/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);

        using var deniedApi = new HttpRequestMessage(HttpMethod.Get, "/api/tenants") { Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "dev:fixture-user-0") } };
        using var deniedApiResponse = await client.SendAsync(deniedApi);
        Assert.Equal(HttpStatusCode.Unauthorized, deniedApiResponse.StatusCode);
        using var allowedApi = new HttpRequestMessage(HttpMethod.Get, "/api/tenants") { Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "dev:fixture-user-0") } };
        allowedApi.Headers.Add(IsolatedFixtureMode.HeaderName, factory.Secret);
        using var allowedApiResponse = await client.SendAsync(allowedApi);
        Assert.Equal(HttpStatusCode.OK, allowedApiResponse.StatusCode);
        var body = await allowedApiResponse.Content.ReadAsStringAsync();
        Assert.Contains("Northstar Insurance", body);
        Assert.DoesNotContain("Quiet Holdings", body);
    }

    private sealed record CsrfResult(string RequestToken);

    private sealed class LoopbackStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, following) =>
            {
                context.Connection.RemoteIpAddress = IPAddress.Loopback;
                return following();
            });
            next(app);
        };
    }

    private sealed class FixtureApiFactory(string database, string username, string password) : WebApplicationFactory<Program>
    {
        public string Secret { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        private readonly string _keys = Path.Combine(Path.GetTempPath(), "vgpt-q04-test-keys-integration");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            Directory.CreateDirectory(_keys);
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Vgpt"] = "",
                ["Authentication:IsolatedFixtureMode"] = "true",
                ["Authentication:DevelopmentTestMode"] = "false",
                ["VGPT_DB_HOST"] = "127.0.0.1",
                ["VGPT_DB_PORT"] = "5432",
                ["VGPT_DB_NAME"] = database,
                ["VGPT_RBAC_TEST_DATABASE"] = database,
                ["VGPT_DB_USER"] = username,
                ["VGPT_DB_PASSWORD"] = password,
                ["VGPT_ISOLATED_FIXTURE_KEY"] = Secret,
                ["VGPT_LOCAL_API_BASE_URL"] = "https://localhost:7443/",
                ["DataProtection:KeyRingPath"] = _keys,
                ["Database:SeedDevelopmentData"] = "false",
                ["Q04:PrivilegedExecutionEnabled"] = "false",
                ["Q11:AuthorityConfigurationEstablished"] = "false",
                ["urls"] = "https://localhost:7443",
            }));
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IStartupFilter, LoopbackStartupFilter>();
                services.AddDataProtection().UseEphemeralDataProtectionProvider();
            });
        }
    }
}
