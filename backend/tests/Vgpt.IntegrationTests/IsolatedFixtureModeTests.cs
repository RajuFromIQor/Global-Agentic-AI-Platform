using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using System.Net.Http.Json;
using Vgpt.Api;

namespace Vgpt.IntegrationTests;

public sealed class IsolatedFixtureModeTests
{
    private static IConfiguration Config(string database = "vgpt_q04_test_example",
        string urls = "https://localhost:7443", bool privileged = false) =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["VGPT_RBAC_TEST_DATABASE"] = database,
            ["VGPT_DB_NAME"] = database,
            ["VGPT_ISOLATED_FIXTURE_KEY"] = Convert.ToBase64String(Enumerable.Range(1, 32).Select(x => (byte)x).ToArray()),
            ["urls"] = urls,
            ["VGPT_LOCAL_API_BASE_URL"] = urls + "/",
            ["DataProtection:KeyRingPath"] = Path.Combine(Path.GetTempPath(), "vgpt-q04-test-keys-case"),
            ["Q04:PrivilegedExecutionEnabled"] = privileged.ToString(),
        }).Build();

    [Fact]
    public void Fixture_host_requires_development_and_dedicated_database()
    {
        var isolated = "Host=127.0.0.1;Port=5432;Database=vgpt_q04_test_example;Username=test;Password=test";
        IsolatedFixtureMode.ValidateStartup(new Environment("Development"), Config(), isolated);
        Assert.Throws<InvalidOperationException>(() => IsolatedFixtureMode.ValidateStartup(new Environment("Production"), Config(), isolated));
        Assert.Throws<InvalidOperationException>(() => IsolatedFixtureMode.ValidateStartup(new Environment("Development"), Config("vgpt_dev"),
            "Host=127.0.0.1;Port=5432;Database=vgpt_dev;Username=test;Password=test"));
        Assert.Throws<InvalidOperationException>(() => IsolatedFixtureMode.ValidateStartup(new Environment("Development"), Config(),
            "Host=127.0.0.1;Port=5432;Database=vgpt_dev;Username=test;Password=test"));
        Assert.Throws<InvalidOperationException>(() => IsolatedFixtureMode.ValidateStartup(new Environment("Development"), Config(),
            "Host=remote;Port=5432;Database=vgpt_q04_test_example;Username=test;Password=test"));
    }

    [Fact]
    public void Fixture_host_rejects_nonloopback_or_insecure_binding_and_privileged_execution()
    {
        var isolated = "Host=127.0.0.1;Port=5432;Database=vgpt_q04_test_example;Username=test;Password=test";
        Assert.Throws<InvalidOperationException>(() => IsolatedFixtureMode.ValidateStartup(new Environment("Development"), Config(urls: "http://localhost:7443"), isolated));
        Assert.Throws<InvalidOperationException>(() => IsolatedFixtureMode.ValidateStartup(new Environment("Development"), Config(urls: "https://0.0.0.0:7443"), isolated));
        Assert.Throws<InvalidOperationException>(() => IsolatedFixtureMode.ValidateStartup(new Environment("Development"), Config(privileged: true), isolated));
    }

    [Fact]
    public void Fixture_request_requires_exact_startup_secret()
    {
        var config = Config();
        Assert.True(IsolatedFixtureMode.ValidKey(config["VGPT_ISOLATED_FIXTURE_KEY"], config));
        Assert.False(IsolatedFixtureMode.ValidKey("wrong", config));
        Assert.False(IsolatedFixtureMode.ValidKey(null, config));
        var predictable = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["VGPT_ISOLATED_FIXTURE_KEY"] = Convert.ToBase64String(new byte[32]) }).Build();
        Assert.False(IsolatedFixtureMode.ValidKey(predictable["VGPT_ISOLATED_FIXTURE_KEY"], predictable));
    }

    [Fact]
    public async Task Fixture_session_endpoint_is_absent_in_normal_development_host()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        using var response = await client.PostAsJsonAsync("/bff/auth/fixture-session", new { subject = "fixture-user-0" });
        // The fallback authorization policy challenges unknown paths before returning 404.
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed class Environment(string name) : IWebHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "Vgpt.Api";
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
