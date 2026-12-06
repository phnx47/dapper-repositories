using System;
using MicroOrm.Dapper.Repositories.SqlGenerator;
using MicroOrm.Dapper.Repositories.SqlGenerator.Filters;
using TestClasses;
using Xunit;

namespace SqlGenerator.Tests;

public class MariaDBGeneratorTests
{
    private const SqlProvider _sqlConnector = SqlProvider.MariaDB;

    [Fact]
    public void Insert_QuoMarks()
    {
        var sqlGenerator = new SqlGenerator<Address>(_sqlConnector, true);
        var sqlQuery = sqlGenerator.GetInsert(new Address());

        Assert.Equal("INSERT INTO `Addresses` (`Street`, `CityId`) VALUES (@Street, @CityId); SELECT CONVERT(LAST_INSERT_ID(), SIGNED INTEGER) AS `Id`",
            sqlQuery.GetSql());
    }

    [Fact]
    public static void SelectByIdJoin()
    {
        var sqlGenerator = new SqlGenerator<Address>(_sqlConnector, true);
        var sqlQuery = sqlGenerator.GetSelectById(1, null, q => q.Users);
        Assert.Equal(
            "SELECT `Addresses`.`Id`, `Addresses`.`Street`, `Addresses`.`CityId`, `Users`.`Id`, `Users`.`Name`, `Users`.`AddressId`, `Users`.`PhoneId`, " +
            "`Users`.`OfficePhoneId`, `Users`.`Deleted`, `Users`.`UpdatedAt` FROM `Addresses` " +
            "LEFT JOIN `Users` ON `Addresses`.`Id` = `Users`.`AddressId` WHERE `Addresses`.`Id` = @Id", sqlQuery.GetSql());
    }

    [Fact]
    public void SelectOrderByWithTableIdentifier_QuoMarks()
    {
        var sqlGenerator = new SqlGenerator<City>(_sqlConnector, true);
        var filterData = new FilterData();
        var data = filterData.OrderInfo ?? new OrderInfo();
        data.Columns = ["Cities.Name"];
        data.Direction = OrderInfo.SortDirection.ASC;
        filterData.OrderInfo = data;

        var sqlQuery = sqlGenerator.GetSelectAll(x => x.Identifier == Guid.Empty, filterData);
        Assert.Equal("SELECT `Cities`.`Identifier`, `Cities`.`Name` FROM `Cities` WHERE `Cities`.`Identifier` = @Identifier_p0 ORDER BY `Cities`.`Name` ASC",
            sqlQuery.GetSql());
    }

    [Fact]
    public static void UpdateWithJoin()
    {
        var sqlGenerator = new SqlGenerator<User>(_sqlConnector);
        var model = new User { Addresses = new Address() };
        var sqlQuery = sqlGenerator.GetUpdate(model, x => x.Addresses);
        var sql = sqlQuery.GetSql();
        Assert.Equal(
            "UPDATE Users LEFT JOIN Addresses ON Users.AddressId = Addresses.Id SET Users.Name = @UserName, Users.AddressId = @UserAddressId, Users.PhoneId = @UserPhoneId, Users.OfficePhoneId = @UserOfficePhoneId, Users.Deleted = @UserDeleted, Users.UpdatedAt = @UserUpdatedAt, Addresses.Street = @AddressStreet, Addresses.CityId = @AddressCityId WHERE Users.Id = @UserId",
            sql);
    }
}
