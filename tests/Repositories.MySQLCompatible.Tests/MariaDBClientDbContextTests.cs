using MicroOrm.Dapper.Repositories.DbContext;
using Repositories.Base;
using Xunit;

namespace Repositories.MySQLCompatible.Tests;

public class MariaDBClientDbContextTests(MariaDBClientDatabaseFixture fixture) : BaseDbContextTests, IClassFixture<MariaDBClientDatabaseFixture>
{
    private readonly IDapperDbContext _context = fixture.Db;

    protected override IDapperDbContext CreateContext()
    {
        return _context;
    }
}
