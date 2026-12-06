using MicroOrm.Dapper.Repositories.DbContext;
using Repositories.Base;
using Xunit;

namespace Repositories.MySQLCompatible.Tests;

public class MariaDBConnectorDbContextTests(MariaDBConnectorDatabaseFixture fixture) : BaseDbContextTests, IClassFixture<MariaDBConnectorDatabaseFixture>
{
    private readonly IDapperDbContext _context = fixture.Db;

    protected override IDapperDbContext CreateContext()
    {
        return _context;
    }
}
