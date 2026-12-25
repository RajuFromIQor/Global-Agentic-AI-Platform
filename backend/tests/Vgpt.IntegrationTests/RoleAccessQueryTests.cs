using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Vgpt.Api;
using Vgpt.Infrastructure;

namespace Vgpt.IntegrationTests;

public sealed class RoleAccessQueryTests
{
    // Exercise actual Npgsql translation. Suppress I/O only after EF builds each command.
    private sealed class OfflineConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(DbConnection connection,
            ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class EmptyResults : DbCommandInterceptor
    {
        public List<string> Queries { get; } = [];
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Queries.Add(command.CommandText);
            return ValueTask.FromResult(InterceptionResult<DbDataReader>.SuppressWithResult(new DataTable().CreateDataReader()));
        }
    }

    [Fact]
    public async Task Account_without_memberships_can_load_all_assignment_scopes_without_privileges()
    {
        var results = new EmptyResults();
        using var db = new VgptDbContext(new DbContextOptionsBuilder<VgptDbContext>()
            .UseNpgsql("Host=localhost;Database=offline").AddInterceptors(new OfflineConnection(), results).Options);
        var service = new RoleAccessReadService(db, new PermissionAuthorizationService(db));
        var access = await service.GetCurrentUserAccessAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Empty(access.PlatformAssignments);
        Assert.Empty(access.CompanyAssignments);
        Assert.Empty(access.ProjectAssignments);
        Assert.Empty(access.EffectivePermissions);
        foreach (var table in new[] { "platform_role_assignments", "tenant_membership_roles", "project_membership_roles" })
            Assert.Contains(results.Queries, sql => sql.Contains(table) && sql.Contains("ORDER BY"));
    }
}
