using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vgpt.Api;

namespace Vgpt.IntegrationTests;

public sealed class DatabaseReadinessEndpointTests
{
    [Fact]
    public async Task Readiness_returns_200_when_database_probe_succeeds()
    {
        using var factory = new ReadinessApiFactory(databaseUnavailable: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        using var response = await client.GetAsync("/health/ready");

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"status\":\"ready\"}", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Readiness_returns_503_without_internal_details_when_database_probe_fails()
    {
        using var factory = new ReadinessApiFactory(databaseUnavailable: true);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        using var response = await client.GetAsync("/health/ready");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("{\"status\":\"unavailable\"}", body);
        Assert.DoesNotContain("simulated provider detail", body, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class ReadinessApiFactory(bool databaseUnavailable) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDatabaseReadinessProbe>();
                services.AddSingleton<IDatabaseReadinessProbe>(new FixedDatabaseReadinessProbe(databaseUnavailable));
                services.AddDataProtection().UseEphemeralDataProtectionProvider();
            });
        }
    }

    private sealed class FixedDatabaseReadinessProbe(bool databaseUnavailable) : IDatabaseReadinessProbe
    {
        public Task CheckAsync(CancellationToken cancellationToken) => databaseUnavailable
            ? Task.FromException(new InvalidOperationException("simulated provider detail"))
            : Task.CompletedTask;
    }
}
