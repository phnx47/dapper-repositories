using System;
using MicroOrm.Dapper.Repositories.Attributes.Joins;

namespace MicroOrm.Dapper.Repositories.SqlGenerator;

public partial class SqlGenerator<TEntity>
    where TEntity : class
{
    private static string GetTableNameWithSchemaPrefix(string? tableName, string? tableSchema, SqlProvider sqlProvider, string startQuotationMark = "",
        string endQuotationMark = "")
    {
        return string.IsNullOrEmpty(tableSchema)
            ? startQuotationMark + tableName + endQuotationMark
            : sqlProvider == SqlProvider.SQLite
                ? startQuotationMark + tableSchema + "." + tableName + endQuotationMark
                : startQuotationMark + tableSchema + endQuotationMark + "." + startQuotationMark + tableName + endQuotationMark;
    }

    private string GetTableNameWithQuotes(JoinAttributeBase attrJoin, SqlPropertyMetadata[] props, string tableName)
    {
        switch (Provider)
        {
            case SqlProvider.MSSQL:
                tableName = "[" + tableName + "]";
                attrJoin.TableName = GetTableNameWithSchemaPrefix(attrJoin.TableName, attrJoin.TableSchema, Provider, "[", "]");
                attrJoin.Key = "[" + attrJoin.Key + "]";
                attrJoin.ExternalKey = "[" + attrJoin.ExternalKey + "]";
                attrJoin.TableAlias = string.IsNullOrEmpty(attrJoin.TableAlias) ? string.Empty : "[" + attrJoin.TableAlias + "]";
                foreach (var prop in props)
                {
                    prop.ColumnName = "[" + prop.CleanColumnName + "]";
                }

                break;

            case SqlProvider.MySQL:
            case SqlProvider.MariaDB:
            case SqlProvider.SQLite:
                tableName = "`" + tableName + "`";
                attrJoin.TableName = GetTableNameWithSchemaPrefix(attrJoin.TableName, attrJoin.TableSchema, Provider, "`", "`");
                attrJoin.Key = "`" + attrJoin.Key + "`";
                attrJoin.ExternalKey = "`" + attrJoin.ExternalKey + "`";
                attrJoin.TableAlias = string.IsNullOrEmpty(attrJoin.TableAlias) ? string.Empty : "`" + attrJoin.TableAlias + "`";
                foreach (var prop in props)
                {
                    prop.ColumnName = "`" + prop.CleanColumnName + "`";
                }

                break;

            case SqlProvider.PostgreSQL:
                tableName = "\"" + tableName + "\"";
                attrJoin.TableName = GetTableNameWithSchemaPrefix(attrJoin.TableName, attrJoin.TableSchema, Provider, "\"", "\"");
                attrJoin.Key = "\"" + attrJoin.Key + "\"";
                attrJoin.ExternalKey = "\"" + attrJoin.ExternalKey + "\"";
                attrJoin.TableAlias = string.IsNullOrEmpty(attrJoin.TableAlias) ? string.Empty : "\"" + attrJoin.TableAlias + "\"";
                foreach (var prop in props)
                {
                    prop.ColumnName = "\"" + prop.CleanColumnName + "\"";
                }

                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(Provider));
        }

        return tableName;
    }
}
