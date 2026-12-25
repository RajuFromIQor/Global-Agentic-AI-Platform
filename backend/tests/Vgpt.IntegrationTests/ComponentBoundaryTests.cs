using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Vgpt.Api;
using Vgpt.Application;
using Vgpt.Infrastructure;

namespace Vgpt.IntegrationTests;

public sealed class ComponentBoundaryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public void InnerLayersRemainIndependentOfHostingAndPersistence()
    {
        foreach (var layer in new[] { typeof(Vgpt.Domain.User).Assembly, typeof(IAuditWriter).Assembly })
        {
            foreach (var reference in layer.GetReferencedAssemblies())
            {
                var name = reference.Name!;
                Assert.False(name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal)
                    || name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)
                    || name.StartsWith("Npgsql", StringComparison.Ordinal)
                    || (name.StartsWith("Vgpt.", StringComparison.Ordinal) && name != "Vgpt.Domain"),
                    $"{layer.GetName().Name} depends on {name}");
            }
        }
        Assert.True(typeof(IAuditWriter).IsAssignableFrom(typeof(AuditWriter)));
        Assert.DoesNotContain(typeof(AuditWriter).Assembly.GetReferencedAssemblies(), x => x.Name == "Vgpt.Api");
    }

    [Theory]
    [InlineData("/api/", "AuthenticatedApi", VgptAuthenticationSchemes.ApiBearerSelector)]
    [InlineData("/bff/api/", "BrowserSession", VgptAuthenticationSchemes.Cookies)]
    public async Task ControlPlaneRoutesKeepDistinctAuthenticationBoundaries(string prefix, string policy, string scheme)
    {
        var routes = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>().Where(e => e.RoutePattern.RawText!.StartsWith(prefix, StringComparison.Ordinal)
                && e.RoutePattern.RawText != "/api/auth/login").ToArray();
        foreach (var path in new[] { "tenants", "projects" })
            Assert.Contains(routes, e => e.RoutePattern.RawText == prefix + path);

        var provider = factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();
        foreach (var route in routes)
        {
            Assert.Null(route.Metadata.GetMetadata<IAllowAnonymous>());
            var metadata = route.Metadata.GetOrderedMetadata<IAuthorizeData>();
            Assert.Contains(metadata, item => item.Policy == policy);
            var effective = await AuthorizationPolicy.CombineAsync(provider, metadata,
                route.Metadata.GetOrderedMetadata<AuthorizationPolicy>());
            Assert.NotNull(effective);
            Assert.Equal(scheme, Assert.Single(effective.AuthenticationSchemes.Distinct()));
            Assert.Contains(effective.Requirements, r => r is DenyAnonymousAuthorizationRequirement);
        }
    }
}
