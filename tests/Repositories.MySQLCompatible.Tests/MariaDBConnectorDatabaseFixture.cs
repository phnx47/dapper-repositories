using MicroOrm.Dapper.Repositories.SqlGenerator;
using MySqlConnector;
using Repositories.Base;

namespace Repositories.MySQLCompatible.Tests;

public class MariaDBConnectorDatabaseFixture()
    : DatabaseFixture(new TestDbContext(new MySqlConnection($"Server=localhost;Port=3307;Uid=root;Pwd={DotEnv.GetTestDbPass()}"), SqlProvider.MariaDB));
