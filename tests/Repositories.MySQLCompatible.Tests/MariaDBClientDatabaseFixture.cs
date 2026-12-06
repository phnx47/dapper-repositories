using MicroOrm.Dapper.Repositories.SqlGenerator;
using MySql.Data.MySqlClient;
using Repositories.Base;

namespace Repositories.MySQLCompatible.Tests;

public class MariaDBClientDatabaseFixture()
    : DatabaseFixture(new TestDbContext(new MySqlConnection($"Server=localhost;Port=3307;Uid=root;Pwd={DotEnv.GetTestDbPass()}"), SqlProvider.MariaDB));
