using Microsoft.Extensions.Configuration;
using Npgsql;
using Vgpt.Api;

namespace Vgpt.UnitTests;

public sealed class DatabaseConnectionStringFactoryTests
{
    [Fact]
    public void Split_secret_configuration_is_used_when_connection_string_has_no_password()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Vgpt"] = "Host=127.0.0.1;Port=5432;Database=vgpt_dev;Username=postgres",
            ["VGPT_DB_USER"] = "secret-user",
            ["VGPT_DB_PASSWORD"] = "secret-password",
        }).Build();

        var builder = new NpgsqlConnectionStringBuilder(DatabaseConnectionStringFactory.Build(configuration));

        Assert.Equal("secret-user", builder.Username);
        Assert.Equal("secret-password", builder.Password);
        Assert.Equal("vgpt_dev", builder.Database);
        Assert.Equal("127.0.0.1", builder.Host);
        Assert.Equal(5432, builder.Port);
    }

    [Fact]
    public void Complete_connection_string_keeps_its_existing_precedence()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Vgpt"] = "Host=db.example;Port=5433;Database=service;Username=connection-user;Password=connection-password",
            ["VGPT_DB_USER"] = "split-user",
            ["VGPT_DB_PASSWORD"] = "split-password",
        }).Build();

        var builder = new NpgsqlConnectionStringBuilder(DatabaseConnectionStringFactory.Build(configuration));

        Assert.Equal("connection-user", builder.Username);
        Assert.Equal("connection-password", builder.Password);
        Assert.Equal("service", builder.Database);
    }
}
