using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Repositories.MySQLCompatible.Tests;

public class MariaDBConnectorRepositoriesTests(MariaDBConnectorDatabaseFixture fixture) : RepositoriesTests<MariaDBConnectorDatabaseFixture>(fixture)
{
    [Fact]
    public async Task CancellationTokenSource_Cancel()
    {
        using var cts = new CancellationTokenSource();

        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Db.Address.FindAllAsync(cts.Token));
    }
}
