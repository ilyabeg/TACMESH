using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;
using System.Data;
using Microsoft.Data.Sqlite;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Packages X Users table record definition of each row's fields
/// </summary>
public record PackagesUsersTableRecord(long Package_id, long User_id);

public class PackagesUsersTable : DatabaseTable, IDatabaseTable<PackagesUsersTableRecord, PackagesUsersTableRecord>, IInsertableTable<PackagesUsersTableRecord>
{
    // constructor
    public PackagesUsersTable(DatabaseExecutor executor) : base(executor)
    { }

    public void Insert(PackagesUsersTableRecord insertRecord)
    {
        ArgumentNullException.ThrowIfNull(insertRecord, paramName: nameof(insertRecord));

        string query = """
            insert into packages_users (package_id, user_id)
            values (@package_id, @user_id) 
        """;

        Executor.ExecuteQuery(query, parameters =>
        {
            parameters.Add(parameterName: "@package_id", SqliteType.Integer).Value = insertRecord.Package_id;
            parameters.Add(parameterName: "@user_id", SqliteType.Integer).Value = insertRecord.User_id;
        });
    }

    public List<PackagesUsersTableRecord> Read()
    {
        string query = """
            select package_id, user_id
            from packages_users
        """;

        // field identifiers to access specific colunm values
        //
        string package = nameof(PackagesUsersTableRecord.Package_id);
        string user = nameof(PackagesUsersTableRecord.User_id);

        return Executor.Select(query, (reader) => new PackagesUsersTableRecord(
            Package_id: reader.GetInt64(package),
            User_id: reader.GetInt64(user)
        ));
    }

    public bool Delete(PackagesUsersTableRecord primaryKey)
    {
        ArgumentNullException.ThrowIfNull(primaryKey, paramName: nameof(primaryKey));

        string query = """
            delete from packages_users
            where package_id = @package_id AND user_id = @user_id
        """;

        // execute the query with the provided primary key
        //
        int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
        {
            parameters.Add(parameterName: "@package_id", SqliteType.Integer).Value = primaryKey.Package_id;
            parameters.Add(parameterName: "@user_id", SqliteType.Integer).Value = primaryKey.User_id;
        });
        return rowsUpdated > 0;
    }
}
