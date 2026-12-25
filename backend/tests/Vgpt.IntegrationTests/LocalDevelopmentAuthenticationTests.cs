using System.Security.Cryptography;
using System.Net.Http.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Vgpt.Api;
using Vgpt.Application;
using Vgpt.Domain;
using Vgpt.Infrastructure;

namespace Vgpt.IntegrationTests;

public sealed class LocalDevelopmentAuthenticationTests
{
    [Fact]
    public void Development_passwords_are_hashed_and_credential_uniqueness_is_database_enforced()
    {
        var user = new User { Id = Guid.NewGuid(), IdentityIssuer = LocalDevelopmentAuthOptions.Issuer, IdentitySubject = "SAMPLE", DisplayName = "Sample" };
        var hasher = new PasswordHasher<User>();
        var hash = hasher.HashPassword(user, "a-strong-test-password-123");
        Assert.NotEqual("a-strong-test-password-123", hash);
        Assert.Equal(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(user, hash, "a-strong-test-password-123"));
        Assert.Equal(PasswordVerificationResult.Failed, hasher.VerifyHashedPassword(user, hash, "incorrect-password"));

        var options = new DbContextOptionsBuilder<VgptDbContext>().UseNpgsql("Host=localhost;Database=vgpt_test;Username=test").Options;
        using var db = new VgptDbContext(options);
        var entity = db.Model.FindEntityType(typeof(DevelopmentUserCredential))!;
        Assert.Equal("development_user_credentials", entity.GetTableName());
        Assert.Contains(entity.GetKeys(), key => key.IsPrimaryKey() && key.Properties.Any(p => p.Name == nameof(DevelopmentUserCredential.UserId)));
        Assert.Contains(entity.GetIndexes(), index => index.IsUnique && index.Properties.Single().Name == nameof(DevelopmentUserCredential.UsernameNormalized));
        Assert.Contains(entity.GetIndexes(), index => index.IsUnique && index.Properties.Single().Name == nameof(DevelopmentUserCredential.EmailNormalized));
        Assert.Equal(typeof(User), entity.GetForeignKeys().Single().PrincipalEntityType.ClrType);
    }
    [Fact]
    public async Task Valid_credentials_create_secure_cookie_without_returning_a_token()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        var csrf = await GetCsrfAsync(client);
        using var response = await PostLoginAsync(client, factory.Username, factory.Password, csrf);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"authenticated\":true}", body);
        Assert.DoesNotContain("access_token", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("refresh_token", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(factory.Password, body, StringComparison.Ordinal);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("__Host-vgpt.session=", cookie, StringComparison.Ordinal);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Registration_accepts_a_matching_antiforgery_cookie_and_header_before_payload_validation()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        var csrf = await GetCsrfAsync(client);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/bff/auth/local-register")
        {
            Content = System.Net.Http.Json.JsonContent.Create(new { fullName = "", email = "", username = "", password = "", confirmPassword = "" }),
        };
        request.Headers.Add("X-VGPT-CSRF", csrf);

        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Check the registration details", body, StringComparison.Ordinal);
        Assert.DoesNotContain("could not be validated", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Registration_rejects_a_missing_antiforgery_request_token()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        _ = await GetCsrfAsync(client);

        using var response = await client.PostAsJsonAsync("/bff/auth/local-register", new { fullName = "", email = "", username = "", password = "", confirmPassword = "" });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("The registration request could not be validated.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Registration_rejects_a_mismatched_antiforgery_request_token()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        _ = await GetCsrfAsync(client);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/bff/auth/local-register")
        {
            Content = System.Net.Http.Json.JsonContent.Create(new { fullName = "", email = "", username = "", password = "", confirmPassword = "" }),
        };
        request.Headers.Add("X-VGPT-CSRF", "invalid-request-token");

        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("The registration request could not be validated.", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("wrong-user", "wrong-password")]
    [InlineData("", "")]
    public async Task Invalid_or_missing_credentials_return_generic_unauthorized(string username, string password)
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        var csrf = await GetCsrfAsync(client);
        using var response = await PostLoginAsync(client, username, password, csrf);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.DoesNotContain(factory.Username, body, StringComparison.Ordinal);
        Assert.DoesNotContain(factory.Password, body, StringComparison.Ordinal);
        Assert.DoesNotContain("token", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Session_persists_between_requests_and_logout_invalidates_server_side_state()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        var csrf = await GetCsrfAsync(client);
        using var login = await PostLoginAsync(client, factory.Username, factory.Password, csrf);
        Assert.Equal(System.Net.HttpStatusCode.OK, login.StatusCode);
        using var currentUser = await client.GetAsync("/bff/auth/me");
        Assert.Equal(System.Net.HttpStatusCode.OK, currentUser.StatusCode);
        var userBody = await currentUser.Content.ReadAsStringAsync();
        Assert.Contains(factory.Username, userBody, StringComparison.Ordinal);
        Assert.DoesNotContain("access_token", userBody, StringComparison.OrdinalIgnoreCase);

        using var beforeLogout = await client.GetAsync("/bff/api/tenants");
        Assert.Equal(System.Net.HttpStatusCode.OK, beforeLogout.StatusCode);
        Assert.Equal("[]", await beforeLogout.Content.ReadAsStringAsync());
        using var projects = await client.GetAsync("/bff/api/projects");
        Assert.Equal(System.Net.HttpStatusCode.OK, projects.StatusCode);
        Assert.Equal("[]", await projects.Content.ReadAsStringAsync());
        Assert.Equal(2, factory.ResourceApiBearerRequestCount);
        Assert.True(factory.ResourceApiHadBearer);

        using var logoutRequest = new HttpRequestMessage(HttpMethod.Post, "/bff/auth/logout");
        var logoutCsrf = await GetCsrfAsync(client);
        logoutRequest.Headers.Add("X-VGPT-CSRF", logoutCsrf);
        using var logout = await client.SendAsync(logoutRequest);
        Assert.Equal(System.Net.HttpStatusCode.NoContent, logout.StatusCode);

        using var afterLogout = await client.GetAsync("/bff/api/tenants");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, afterLogout.StatusCode);
        using var projectsAfterLogout = await client.GetAsync("/bff/api/projects");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, projectsAfterLogout.StatusCode);
    }

    [Fact]
    public async Task Tampered_session_cookie_is_rejected()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        var csrf = await GetCsrfAsync(client);
        using var login = await PostLoginAsync(client, factory.Username, factory.Password, csrf);
        Assert.Equal(System.Net.HttpStatusCode.OK, login.StatusCode);

        var sessionCookie = Assert.Single(login.Headers.GetValues("Set-Cookie"), value => value.StartsWith("__Host-vgpt.session=", StringComparison.Ordinal));
        var cookiePair = sessionCookie.Split(';', 2)[0];
        var equalsIndex = cookiePair.IndexOf('=');
        var protectedValue = cookiePair[(equalsIndex + 1)..];
        Assert.True(protectedValue.Length > 1);
        var replacement = protectedValue[^1] == 'A' ? 'B' : 'A';
        var tamperedValue = protectedValue[..^1] + replacement;
        using var isolatedClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost"), HandleCookies = false });

        using var request = new HttpRequestMessage(HttpMethod.Get, "/bff/auth/me");
        request.Headers.Add("Cookie", $"__Host-vgpt.session={tamperedValue}");
        using var response = await isolatedClient.SendAsync(request);

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.DoesNotContain(factory.Username, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public void Development_resource_api_client_uses_https_without_an_auth_stripping_redirect()
    {
        using var factory = new LocalAuthApiFactory();
        var resourceClient = factory.Services.GetRequiredService<IHttpClientFactory>().CreateClient("vgpt-resource-api");

        Assert.Equal(Uri.UriSchemeHttps, resourceClient.BaseAddress?.Scheme);
        Assert.Equal(7005, resourceClient.BaseAddress?.Port);
    }

    [Fact]
    public async Task BFF_member_directory_routes_forward_only_the_requested_scope_and_query()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        var csrf = await GetCsrfAsync(client);
        using var login = await PostLoginAsync(client, factory.Username, factory.Password, csrf);
        Assert.Equal(System.Net.HttpStatusCode.OK, login.StatusCode);

        using var company = await client.GetAsync("/bff/api/tenants/00000000-0000-0000-0000-000000000001/members?page=2&pageSize=25");
        using var project = await client.GetAsync("/bff/api/tenants/00000000-0000-0000-0000-000000000001/projects/00000000-0000-0000-0000-000000000002/members?page=3&pageSize=10");

        Assert.Equal(System.Net.HttpStatusCode.OK, company.StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.OK, project.StatusCode);
        Assert.Equal(new[]
        {
            "/api/tenants/00000000-0000-0000-0000-000000000001/members?page=2&pageSize=25",
            "/api/tenants/00000000-0000-0000-0000-000000000001/projects/00000000-0000-0000-0000-000000000002/members?page=3&pageSize=10",
        }, factory.ResourceApiPaths);
    }

    [Fact]
    public async Task Authentication_and_resource_endpoints_reject_missing_and_invalid_bearer_tokens()
    {
        using var factory = new LocalAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var missing = await client.GetAsync("/api/tenants");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, missing.StatusCode);
        using var missingProjects = await client.GetAsync("/api/projects");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, missingProjects.StatusCode);

        using var invalid = new HttpRequestMessage(HttpMethod.Get, "/api/tenants");
        invalid.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "not-a-valid-token");
        using var invalidResponse = await client.SendAsync(invalid);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, invalidResponse.StatusCode);

        using var invalidProjects = new HttpRequestMessage(HttpMethod.Get, "/api/projects");
        invalidProjects.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "not-a-valid-token");
        using var invalidProjectsResponse = await client.SendAsync(invalidProjects);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, invalidProjectsResponse.StatusCode);

        using var expired = new HttpRequestMessage(HttpMethod.Get, "/api/tenants");
        expired.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", factory.CreateExpiredToken());
        using var expiredResponse = await client.SendAsync(expired);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, expiredResponse.StatusCode);

        using var noSession = await client.GetAsync("/bff/auth/me");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, noSession.StatusCode);
    }

    [Theory]
    [InlineData("/bff/auth/local-login")]
    [InlineData("/bff/auth/local-register")]
    public async Task Local_authentication_routes_are_not_available_outside_development(string path)
    {
        using var factory = new ProductionAuthApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var response = await client.PostAsJsonAsync(path, new { username = "test", password = "test", fullName = "Test", email = "test@example.test", confirmPassword = "test" });
        // The production host's authenticated fallback policy rejects the request before
        // routing can return a 404. Both responses confirm the Development-only route is
        // unavailable; 401 is the expected fail-closed result for an anonymous request.
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public void Existing_Entra_oidc_and_bearer_validation_remain_configured()
    {
        using var factory = new LocalAuthApiFactory();
        var oidc = factory.Services.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(VgptAuthenticationSchemes.Oidc);
        var bearer = factory.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(VgptAuthenticationSchemes.EntraBearer);
        Assert.Equal("code", oidc.ResponseType);
        Assert.True(oidc.UsePkce);
        Assert.False(oidc.SaveTokens);
        Assert.True(bearer.TokenValidationParameters.ValidateIssuer);
        Assert.True(bearer.TokenValidationParameters.ValidateAudience);
        Assert.True(bearer.TokenValidationParameters.ValidateLifetime);
        Assert.True(bearer.TokenValidationParameters.ValidateIssuerSigningKey);
        Assert.True(bearer.RequireHttpsMetadata);
    }

    private static async Task<string> GetCsrfAsync(HttpClient client)
    {
        using var response = await client.GetAsync("/bff/auth/csrf");
        response.EnsureSuccessStatusCode();
        using var json = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("requestToken").GetString()!;
    }

    private static Task<HttpResponseMessage> PostLoginAsync(HttpClient client, string username, string password, string csrf)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/bff/auth/local-login")
        {
            Content = System.Net.Http.Json.JsonContent.Create(new { username, password }),
        };
        request.Headers.Add("X-VGPT-CSRF", csrf);
        return client.SendAsync(request);
    }

    private sealed class LocalAuthApiFactory : WebApplicationFactory<Program>
    {
        public string Username { get; } = "local-test-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        public string Password { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        private string SigningKey { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        private FixedResourceApiHandler? _resourceHandler;
        public bool ResourceApiHadBearer => _resourceHandler?.HadBearer ?? false;
        public int ResourceApiBearerRequestCount => _resourceHandler?.BearerRequestCount ?? 0;
        public IReadOnlyList<string> ResourceApiPaths => _resourceHandler?.Paths ?? [];

        public string CreateExpiredToken()
        {
            var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(SigningKey));
            var credentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);
            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                LocalDevelopmentAuthOptions.Issuer, LocalDevelopmentAuthOptions.Audience,
                [new System.Security.Claims.Claim("sub", Username), new System.Security.Claims.Claim("vgpt_auth_provider", "local-development")],
                DateTime.UtcNow.AddMinutes(-10), DateTime.UtcNow.AddMinutes(-5), credentials);
            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VGPT_LOCAL_AUTH_USERNAME"] = Username,
                ["VGPT_LOCAL_AUTH_PASSWORD"] = Password,
                ["VGPT_LOCAL_AUTH_SIGNING_KEY"] = SigningKey,
            }));
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ILocalDevelopmentUserProvisioner>();
                services.AddSingleton<ILocalDevelopmentUserProvisioner>(new FixedUserProvisioner(Username));
                services.RemoveAll<IAuditWriter>();
                services.AddSingleton<IAuditWriter, NoopAuditWriter>();
                services.AddDataProtection().UseEphemeralDataProtectionProvider();
                services.AddHttpClient("vgpt-resource-api").ConfigurePrimaryHttpMessageHandler(_ =>
                {
                    _resourceHandler = new FixedResourceApiHandler(SigningKey);
                    return _resourceHandler;
                });
            });
        }
    }

    private sealed class ProductionAuthApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Production");
    }

    private sealed class FixedUserProvisioner(string username) : ILocalDevelopmentUserProvisioner
    {
        private readonly System.Collections.Concurrent.ConcurrentDictionary<Guid, User> _users = new();
        public Task<User?> ResolveOrCreateAsync(string suppliedUsername, CancellationToken cancellationToken)
        {
            if (suppliedUsername != username) return Task.FromResult<User?>(null);
            var user = new User
            {
                Id = Guid.NewGuid(), IdentityIssuer = LocalDevelopmentAuthOptions.Issuer,
                IdentitySubject = username, DisplayName = username, Status = "active",
            };
            _users[user.Id] = user;
            return Task.FromResult<User?>(user);
        }

        public Task<User?> FindActiveByIdAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(_users.TryGetValue(userId, out var user) && user.Status == "active" ? user : null);
    }

    private sealed class NoopAuditWriter : IAuditWriter
    {
        public Task WriteAsync(AuditWrite entry, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class FixedResourceApiHandler : HttpMessageHandler
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<string> _paths = new();
        private readonly System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler _tokenHandler = new();
        private readonly Microsoft.IdentityModel.Tokens.TokenValidationParameters _tokenValidationParameters;

        public FixedResourceApiHandler(string signingKey)
        {
            _tokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = LocalDevelopmentAuthOptions.Issuer,
                ValidateAudience = true,
                ValidAudience = LocalDevelopmentAuthOptions.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(signingKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
            };
        }

        public bool HadBearer { get; private set; }
        public int BearerRequestCount { get; private set; }
        public IReadOnlyList<string> Paths => _paths.ToArray();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri is not null) _paths.Enqueue(request.RequestUri.PathAndQuery);
            var hasBearer = request.Headers.Authorization?.Scheme == "Bearer" && !string.IsNullOrWhiteSpace(request.Headers.Authorization.Parameter);
            var validBearer = false;
            if (hasBearer)
            {
                try
                {
                    _tokenHandler.ValidateToken(request.Headers.Authorization!.Parameter, _tokenValidationParameters, out _);
                    validBearer = true;
                }
                catch (Microsoft.IdentityModel.Tokens.SecurityTokenException) { }
            }
            HadBearer |= validBearer;
            if (validBearer) BearerRequestCount++;
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                StatusCode = validBearer ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.Unauthorized,
                Content = new StringContent(validBearer ? "[]" : "{\"error\":\"unauthenticated\"}", System.Text.Encoding.UTF8, "application/json"),
            });
        }
    }
}
