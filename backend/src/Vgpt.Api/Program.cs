using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Vgpt.Application;
using Vgpt.Api;
using Vgpt.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var isolatedFixtureMode = builder.Configuration.GetValue<bool>("Authentication:IsolatedFixtureMode");
var developmentTestAuth = builder.Environment.IsDevelopment() &&
    (builder.Configuration.GetValue<bool>("Authentication:DevelopmentTestMode") || isolatedFixtureMode);
if (!builder.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("Authentication:DevelopmentTestMode"))
    throw new InvalidOperationException("Development test authentication cannot be enabled outside Development.");
var localDevelopmentAuth = builder.Environment.IsDevelopment()
    ? LocalDevelopmentAuthOptions.FromConfiguration(builder.Configuration)
    : null;

var connectionString = DatabaseConnectionStringFactory.Build(builder.Configuration);
if (isolatedFixtureMode)
    IsolatedFixtureMode.ValidateStartup(builder.Environment, builder.Configuration, connectionString);
builder.Services.AddDbContext<VgptDbContext>(options => options.UseNpgsql(connectionString, o=>o.MigrationsAssembly(typeof(VgptDbContext).Assembly.FullName)));
if (builder.Environment.IsDevelopment())
{
    var keyRingPath = builder.Configuration["DataProtection:KeyRingPath"] ?? Environment.GetEnvironmentVariable("VGPT_DATA_PROTECTION_KEYS_PATH");
    if (!string.IsNullOrWhiteSpace(keyRingPath))
    {
        var fullKeyRingPath = Path.GetFullPath(keyRingPath);
        if (!Directory.Exists(fullKeyRingPath))
            throw new InvalidOperationException("The configured Development Data Protection key-ring directory does not exist.");
        builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(fullKeyRingPath));
    }
}
builder.Services.AddScoped<IPasswordHasher<Vgpt.Domain.User>, PasswordHasher<Vgpt.Domain.User>>();
builder.Services.AddScoped<IAuditWriter, AuditWriter>();
builder.Services.AddScoped<IDatabaseReadinessProbe, EfDatabaseReadinessProbe>();
builder.Services.AddScoped<ILocalDevelopmentUserProvisioner, EfLocalDevelopmentUserProvisioner>();
builder.Services.AddScoped<RoleAccessReadService>();
builder.Services.AddScoped<PermissionAuthorizationService>();
builder.Services.AddScoped<IPermissionEvaluator>(services => services.GetRequiredService<PermissionAuthorizationService>());
builder.Services.AddScoped<RoleManagementCommandService>();
builder.Services.AddScoped<ApprovalWorkflowService>();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<LocalDevelopmentSessionStore>();
    var localApiBaseAddress = builder.Configuration["VGPT_LOCAL_API_BASE_URL"] ?? "https://localhost:7005/";
    if (!Uri.TryCreate(localApiBaseAddress, UriKind.Absolute, out var localApiUri) ||
        localApiUri.Scheme != Uri.UriSchemeHttps)
        throw new InvalidOperationException("VGPT_LOCAL_API_BASE_URL must use HTTPS.");
    builder.Services.AddHttpClient("vgpt-resource-api", client => client.BaseAddress = localApiUri);
}
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-VGPT-CSRF";
    options.FormFieldName = "__RequestVerificationToken";
    options.Cookie.Name = "__Host-vgpt.csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Path = "/";
});

const string cookies = VgptAuthenticationSchemes.Cookies;
const string oidc = VgptAuthenticationSchemes.Oidc;
const string bearer = VgptAuthenticationSchemes.EntraBearer;
const string apiBearer = VgptAuthenticationSchemes.ApiBearerSelector;
const string dev = VgptAuthenticationSchemes.DevelopmentTest;
const string localBearer = VgptAuthenticationSchemes.LocalDevelopmentBearer;
var auth = builder.Services.AddAuthentication(options => { options.DefaultScheme=cookies; options.DefaultChallengeScheme=oidc; options.DefaultAuthenticateScheme=cookies; });
auth.AddCookie(cookies, options =>
{
    options.Cookie.Name="__Host-vgpt.session";
    options.Cookie.HttpOnly=true;
    options.Cookie.SecurePolicy=CookieSecurePolicy.Always;
    options.Cookie.SameSite=SameSiteMode.Lax;
    options.Cookie.Path="/";
    options.SlidingExpiration=true;
    options.ExpireTimeSpan=TimeSpan.FromHours(8);
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/bff"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});
auth.AddOpenIdConnect(oidc, options => {
    options.Authority=builder.Configuration["Entra:Authority"] ?? "https://login.microsoftonline.com/not-configured/v2.0";
    options.ClientId=string.IsNullOrWhiteSpace(builder.Configuration["Entra:ClientId"]) ? "not-configured" : builder.Configuration["Entra:ClientId"];
    options.ClientSecret=builder.Configuration["Entra:ClientSecret"];
    options.SignInScheme=cookies;
    options.ResponseType="code";
    options.UsePkce=true;
    options.SaveTokens=false;
    options.GetClaimsFromUserInfoEndpoint=true;
    options.MapInboundClaims=false;
    options.TokenValidationParameters=new TokenValidationParameters { ValidateIssuer=true, ValidateAudience=true, ValidateLifetime=true, ValidateIssuerSigningKey=true, NameClaimType="name", RoleClaimType="roles" };
    options.Scope.Clear(); options.Scope.Add("openid"); options.Scope.Add("profile"); options.Scope.Add("email");
    options.Events.OnRedirectToIdentityProvider = context =>
    {
        var publicOrigin = builder.Configuration["Entra:PublicOrigin"];
        if (Uri.TryCreate(publicOrigin, UriKind.Absolute, out var origin) && origin.Scheme == Uri.UriSchemeHttps)
            context.ProtocolMessage.RedirectUri = new Uri(origin, context.Options.CallbackPath).ToString();
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToIdentityProviderForSignOut = context =>
    {
        var publicOrigin = builder.Configuration["Entra:PublicOrigin"];
        if (Uri.TryCreate(publicOrigin, UriKind.Absolute, out var origin) && origin.Scheme == Uri.UriSchemeHttps)
            context.ProtocolMessage.PostLogoutRedirectUri = new Uri(origin, context.Options.SignedOutCallbackPath).ToString();
        return Task.CompletedTask;
    };
    options.Events.OnTokenValidated = context =>
    {
        if (!ExternalIdIdentityClaims.HasVerifiedIdentity(context.Principal))
            context.Fail("The identity provider did not return a verified email identity.");
        return Task.CompletedTask;
    };
    options.Events.OnRemoteFailure = context =>
    {
        var intent = context.Properties is not null && context.Properties.Items.TryGetValue("vgpt.auth.intent", out var requestedIntent)
            ? requestedIntent
            : "login";
        var target = intent switch { "register" => "/register", "recovery" => "/forgot-password", _ => "/login" };
        var cancelled = string.Equals(context.Request.Query["error"], "access_denied", StringComparison.OrdinalIgnoreCase);
        context.HandleResponse();
        context.Response.Redirect(Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString(target, "auth", cancelled ? "cancelled" : "provider-error"));
        return Task.CompletedTask;
    };
});
auth.AddJwtBearer(bearer, options => {
    options.Authority=builder.Configuration["Entra:Authority"] ?? "https://login.microsoftonline.com/not-configured/v2.0";
    options.Audience=builder.Configuration["Entra:Audience"] ?? builder.Configuration["Entra:ClientId"] ?? "not-configured";
    options.RequireHttpsMetadata=true;
    options.MapInboundClaims=false;
    options.TokenValidationParameters=new TokenValidationParameters { ValidateIssuer=true, ValidateAudience=true, ValidateLifetime=true, ValidateIssuerSigningKey=true, NameClaimType="name", RoleClaimType="roles", ClockSkew=TimeSpan.FromMinutes(1) };
    options.Events.OnTokenValidated = context =>
    {
        if (!ExternalIdIdentityClaims.HasVerifiedIdentity(context.Principal))
            context.Fail("The identity provider did not return a verified email identity.");
        return Task.CompletedTask;
    };
});
if (developmentTestAuth) auth.AddScheme<AuthenticationSchemeOptions, DevelopmentTestAuthenticationHandler>(dev, _=>{});
if (localDevelopmentAuth is not null)
{
    var localKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(localDevelopmentAuth.SigningKey));
    auth.AddJwtBearer(localBearer, options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = LocalDevelopmentAuthOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = LocalDevelopmentAuthOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = localKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "roles"
        };
    });
}
auth.AddPolicyScheme(apiBearer, "Entra or local development bearer", options =>
{
    options.ForwardDefaultSelector = context =>
    {
        var authorization = context.Request.Headers.Authorization.ToString();
        if (developmentTestAuth && authorization.StartsWith("Bearer dev:", StringComparison.Ordinal)) return dev;
        if (localDevelopmentAuth is not null && authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var jwt = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().ReadJwtToken(authorization["Bearer ".Length..]);
                if (string.Equals(jwt.Issuer, LocalDevelopmentAuthOptions.Issuer, StringComparison.Ordinal)) return localBearer;
            }
            catch (Exception exception) when (exception is ArgumentException or FormatException or Microsoft.IdentityModel.Tokens.SecurityTokenException) { }
        }
        return bearer;
    };
});
builder.Services.AddAuthorization(options => {
    options.FallbackPolicy=new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder(developmentTestAuth ? dev : cookies).RequireAuthenticatedUser().Build();
    options.AddPolicy("AuthenticatedApi", p=>p.AddAuthenticationSchemes(apiBearer).RequireAuthenticatedUser());
    options.AddPolicy("BrowserSession", p=>p.AddAuthenticationSchemes(cookies).RequireAuthenticatedUser());
});

var app = builder.Build();
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthentication();
app.Use(async (context, next) =>
{
    await next();
    if (!context.Request.Path.StartsWithSegments("/api")) return;
    var actor = context.User.Identity?.IsAuthenticated == true ? "human" : "system";
    var issuer = context.User.FindFirst("iss")?.Value ?? builder.Configuration["Entra:Authority"];
    var subject = context.User.FindFirst("sub")?.Value;
    Guid? userId = null;
    if (actor == "human" && !string.IsNullOrWhiteSpace(issuer) && !string.IsNullOrWhiteSpace(subject))
    {
        var db=context.RequestServices.GetRequiredService<VgptDbContext>();
        userId=await db.Users.AsNoTracking().Where(u=>u.IdentityIssuer==issuer&&u.IdentitySubject==subject).Select(u=>(Guid?)u.Id).SingleOrDefaultAsync(context.RequestAborted);
    }
    var audit=context.RequestServices.GetRequiredService<IAuditWriter>();
    var action=context.Response.StatusCode is 401 or 403 ? "authorization.denied" : context.Request.Path.StartsWithSegments("/api/auth/login") ? "authentication.login_started" : "api.authentication_outcome";
    var outcome=context.Response.StatusCode switch { 401=>"unauthenticated",403=>"denied",>=200 and <400=>"success",_=>"failure" };
    await audit.WriteAsync(new AuditWrite("platform",null,null,userId,actor,action,"api_endpoint",context.Request.Path.Value,"authz",outcome,System.Diagnostics.Activity.Current?.TraceId.ToString(),null,null,new Dictionary<string,string?> { ["category"]="authentication_authorization",["reasonCode"]=$"http_{context.Response.StatusCode}" }),context.RequestAborted);
});
app.UseAuthorization();
if (isolatedFixtureMode)
{
    await using var fixtureScope = app.Services.CreateAsyncScope();
    await IsolatedFixtureMode.ValidateDatabaseAsync(fixtureScope.ServiceProvider.GetRequiredService<VgptDbContext>(), app.Configuration);
}
if (app.Environment.IsDevelopment())
{
    app.MapLocalDevelopmentAuthEndpoints();
    if (isolatedFixtureMode) app.MapIsolatedFixtureAuthEndpoints();
}
else app.MapExternalIdAuthEndpoints();
app.MapRoleManagementEndpoints();
app.MapApprovalWorkflowEndpoints();
app.MapHealthChecks("/health").AllowAnonymous();
app.MapGet("/health/ready", async (IDatabaseReadinessProbe probe, CancellationToken cancellationToken) =>
{
    try
    {
        await probe.CheckAsync(cancellationToken);
        return Results.Ok(new { status = "ready" });
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
        throw;
    }
    catch
    {
        return Results.Json(new { status = "unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}).AllowAnonymous();
app.MapGet("/api/auth/login", (HttpContext context, string? returnUrl) => {
    var authority=builder.Configuration["Entra:Authority"];
    var clientId=builder.Configuration["Entra:ClientId"];
    if(string.IsNullOrWhiteSpace(authority)||authority.Contains('{')||string.IsNullOrWhiteSpace(clientId)) return Results.Problem("Microsoft Entra authentication is not configured.",statusCode:StatusCodes.Status503ServiceUnavailable);
    return Results.Challenge(new AuthenticationProperties { RedirectUri=IsLocalPath(returnUrl) ? returnUrl : "/api/auth/me" }, [oidc]);
}).AllowAnonymous();
app.MapPost("/api/auth/logout", async (HttpContext context) => { await context.SignOutAsync(cookies); return Results.NoContent(); }).RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/auth/me", async (ClaimsPrincipal principal, VgptDbContext db, CancellationToken ct) => {
    var user=await ResolveUserAsync(principal,db,builder.Configuration,ct);
    if (user is null) return Results.Unauthorized();
    return Results.Ok(new { user.Id, user.DisplayName, user.Email, user.Status });
}).RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/tenants", async (ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, CancellationToken ct) => {
    var user=await ResolveUserAsync(principal,db,builder.Configuration,ct);
    if(user is null)return Results.Unauthorized();
    var rows=await (from m in db.TenantMemberships.AsNoTracking() join t in db.Tenants.AsNoTracking() on m.TenantId equals t.Id where m.UserId==user.Id&&m.Status=="active"&&t.Status=="active" select new { t.Id,t.Name,t.Status,MembershipStatus=m.Status }).ToListAsync(ct);
    var permitted = new List<object>();
    foreach (var row in rows)
        if ((await authorization.EvaluateAsync(user.Id, "company.profile.read", new PermissionScope("tenant", row.Id), ct)).Allowed) permitted.Add(row);
    return Results.Ok(permitted);
}).RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/projects", async (ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, CancellationToken ct) => {
    var user=await ResolveUserAsync(principal,db,builder.Configuration,ct);
    if(user is null)return Results.Unauthorized();
    var rows=await (from m in db.ProjectMemberships.AsNoTracking() join p in db.Projects.AsNoTracking() on new {m.TenantId,m.ProjectId} equals new {p.TenantId,ProjectId=p.Id} join tm in db.TenantMemberships.AsNoTracking() on new {m.TenantId,m.UserId} equals new {tm.TenantId,tm.UserId} where m.UserId==user.Id&&m.Status=="active"&&p.Status=="active"&&tm.Status=="active" select new {p.Id,m.TenantId,p.Name,p.Description,p.Status,MembershipStatus=m.Status}).ToListAsync(ct);
    var permitted = new List<object>();
    foreach (var row in rows)
        if ((await authorization.EvaluateAsync(user.Id, "project.metadata.read", new PermissionScope("project", row.TenantId, row.Id), ct)).Allowed) permitted.Add(row);
    return Results.Ok(permitted);
}).RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/roles", async (RoleAccessReadService roles, CancellationToken ct) =>
    Results.Ok(await roles.GetCatalogueAsync(ct)))
    .RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/permission-definitions", async (VgptDbContext db, CancellationToken ct) =>
    Results.Ok(await db.PermissionDefinitions.AsNoTracking().OrderBy(x => x.PermissionKey).ThenByDescending(x => x.Version)
        .Select(x => new { permissionKey = x.PermissionKey, version = x.Version, resourceType = x.ResourceType, action = x.Action, compatibleScopes = x.CompatibleScopes, enabled = x.IsEnabled, requiresHumanApproval = x.RequiresHumanApproval, description = x.Description }).ToListAsync(ct)))
    .RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/access/me", async (ClaimsPrincipal principal, VgptDbContext db, RoleAccessReadService roles, CancellationToken ct) => {
    var user = await ResolveUserAsync(principal, db, builder.Configuration, ct);
    if (user is null) return Results.Unauthorized();
    return Results.Ok(await roles.GetCurrentUserAccessAsync(user.Id, ct));
}).RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/tenants/{tenantId:guid}/members", async (Guid tenantId, int? page, int? pageSize, ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, RoleAccessReadService roles, CancellationToken ct) => {
    var user = await ResolveUserAsync(principal, db, builder.Configuration, ct);
    if (user is null) return Results.Unauthorized();
    var decision = await authorization.EvaluateAsync(user.Id, "company.members.read", new PermissionScope("tenant", tenantId), ct);
    if (!decision.Allowed) return Results.Problem("Company membership access is denied.", statusCode: StatusCodes.Status403Forbidden);
    return Results.Ok(await roles.GetCompanyMembersAsync(tenantId, page ?? 1, pageSize ?? 50, ct));
}).RequireAuthorization("AuthenticatedApi");
app.MapGet("/api/tenants/{tenantId:guid}/projects/{projectId:guid}/members", async (Guid tenantId, Guid projectId, int? page, int? pageSize, ClaimsPrincipal principal, VgptDbContext db, PermissionAuthorizationService authorization, RoleAccessReadService roles, CancellationToken ct) => {
    var user = await ResolveUserAsync(principal, db, builder.Configuration, ct);
    if (user is null) return Results.Unauthorized();
    var decision = await authorization.EvaluateAsync(user.Id, "project.members.read", new PermissionScope("project", tenantId, projectId), ct);
    if (!decision.Allowed) return Results.Problem("Project membership access is denied.", statusCode: StatusCodes.Status403Forbidden);
    return Results.Ok(await roles.GetProjectMembersAsync(tenantId, projectId, page ?? 1, pageSize ?? 50, ct));
}).RequireAuthorization("AuthenticatedApi");
if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Database:SeedDevelopmentData"))
{
    await using var scope=app.Services.CreateAsyncScope();
    await DevelopmentSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<VgptDbContext>());
}
app.Run();

static (string? Issuer, string? Subject) Identity(ClaimsPrincipal principal) =>
    (principal.FindFirst("iss")?.Value ?? principal.FindFirst("sub")?.Issuer, principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);

static async Task<Vgpt.Domain.User?> ResolveUserAsync(ClaimsPrincipal principal, VgptDbContext db, IConfiguration config, CancellationToken ct)
{
    var (issuer,subject)=Identity(principal);
    if (principal.FindFirst("vgpt_auth_provider")?.Value == "local-development" &&
        Guid.TryParse(principal.FindFirst("vgpt_user_id")?.Value, out var localUserId) &&
        !string.IsNullOrWhiteSpace(subject))
    {
        var localUser = await db.Users.SingleOrDefaultAsync(
            x => x.Id == localUserId && x.IdentityIssuer == LocalDevelopmentAuthOptions.Issuer && x.IdentitySubject == subject,
            ct);
        return localUser?.Status == "active" ? localUser : null;
    }
    issuer ??=config["Entra:Authority"];
    if(string.IsNullOrWhiteSpace(issuer)||string.IsNullOrWhiteSpace(subject)) return null;
    var existing=await db.Users.SingleOrDefaultAsync(x=>x.IdentityIssuer==issuer&&x.IdentitySubject==subject,ct);
    if(existing is not null) return existing.Status=="active" ? existing : null;
    var user=new Vgpt.Domain.User { Id=Guid.NewGuid(),IdentityIssuer=issuer,IdentitySubject=subject,DisplayName=principal.FindFirst("name")?.Value,Email=principal.FindFirst("email")?.Value,Status="active",CreatedAt=DateTimeOffset.UtcNow,UpdatedAt=DateTimeOffset.UtcNow };
    db.Users.Add(user);
    try
    {
        await db.SaveChangesAsync(ct);
        return user;
    }
    catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
    {
        db.Entry(user).State = EntityState.Detached;
        var concurrent = await db.Users.SingleOrDefaultAsync(x => x.IdentityIssuer == issuer && x.IdentitySubject == subject, ct);
        return concurrent?.Status == "active" ? concurrent : null;
    }
}

static bool IsLocalPath(string? value) => !string.IsNullOrWhiteSpace(value) && value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal) && !value.Contains('\\');

public partial class Program { }
