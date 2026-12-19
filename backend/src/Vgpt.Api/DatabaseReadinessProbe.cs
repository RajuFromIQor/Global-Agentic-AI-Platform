using Microsoft.EntityFrameworkCore;
using Vgpt.Infrastructure;

namespace Vgpt.Api;

public interface IDatabaseReadinessProbe
{
    Task CheckAsync(CancellationToken cancellationToken);
}

public sealed class EfDatabaseReadinessProbe(VgptDbContext db) : IDatabaseReadinessProbe
{
    public async Task CheckAsync(CancellationToken cancellationToken)
    {
        var result = await db.Database
            .SqlQueryRaw<int>("SELECT 1 AS \"Value\"")
            .SingleAsync(cancellationToken);

        if (result != 1)
            throw new InvalidOperationException("Database readiness query returned an unexpected result.");
    }
}
