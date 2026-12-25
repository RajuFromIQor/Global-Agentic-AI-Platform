using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Vgpt.Api;

/// <summary>Builds the API connection string without logging or persisting credential values.</summary>
public static class DatabaseConnectionStringFactory
{
    public static string Build(IConfiguration configuration)
    {
        var raw = configuration.GetConnectionString("Vgpt");
        if (!string.IsNullOrWhiteSpace(raw))
        {
            var parsed = new NpgsqlConnectionStringBuilder(raw);
            if (!string.IsNullOrWhiteSpace(parsed.Password)) return raw;
        }

        // ASP.NET configuration includes both User Secrets and environment variables.
        // Environment variables retain their normal higher precedence, while split VGPT_DB_*
        // settings work without being copied into a plaintext appsettings connection string.
        var user = configuration["VGPT_DB_USER"];
        var password = configuration["VGPT_DB_PASSWORD"];
        if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(password))
        {
            var port = int.TryParse(configuration["VGPT_DB_PORT"], out var configuredPort) ? configuredPort : 5432;
            return new NpgsqlConnectionStringBuilder
            {
                Host = configuration["VGPT_DB_HOST"] ?? "127.0.0.1",
                Port = port,
                Database = configuration["VGPT_DB_NAME"] ?? "vgpt_dev",
                Username = user,
                Password = password,
                Timeout = 5,
                IncludeErrorDetail = false,
            }.ConnectionString;
        }

        // Preserve prior support for non-password development configurations.
        if (!string.IsNullOrWhiteSpace(raw)) return raw;

        return new NpgsqlConnectionStringBuilder
        {
            Host = configuration["VGPT_DB_HOST"] ?? "127.0.0.1",
            Port = int.TryParse(configuration["VGPT_DB_PORT"], out var defaultPort) ? defaultPort : 5432,
            Database = configuration["VGPT_DB_NAME"] ?? "vgpt_dev",
            Username = user ?? string.Empty,
            Password = password ?? string.Empty,
            Timeout = 5,
            IncludeErrorDetail = false,
        }.ConnectionString;
    }
}
