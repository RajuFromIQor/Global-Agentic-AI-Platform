using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;

namespace Vgpt.Infrastructure;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<VgptDbContext>
{
    public VgptDbContext CreateDbContext(string[] args)
    {
        var username=Environment.GetEnvironmentVariable("VGPT_DB_USER");
        var password=Environment.GetEnvironmentVariable("VGPT_DB_PASSWORD");
        var connection=new NpgsqlConnectionStringBuilder {
            Host=Environment.GetEnvironmentVariable("VGPT_DB_HOST") ?? "127.0.0.1",
            Port=int.TryParse(Environment.GetEnvironmentVariable("VGPT_DB_PORT"),out var port)?port:5432,
            Database=Environment.GetEnvironmentVariable("VGPT_DB_NAME") ?? "vgpt_dev",
            Username=string.IsNullOrWhiteSpace(username)?"design_time":username,
            Password=password ?? "",
            IncludeErrorDetail=false
        }.ConnectionString;
        var options = new DbContextOptionsBuilder<VgptDbContext>()
            .UseNpgsql(connection, o=>o.MigrationsAssembly(typeof(VgptDbContext).Assembly.FullName))
            .Options;
        return new VgptDbContext(options);
    }
}
