using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;
using System.Data;
using Microsoft.Data.Sqlite;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Permissions table record definition of each row's fields
/// </summary>
public record PermissionsTableRecord(long Permission_id, string Description);

public class PermissionsTable : DatabaseTable, IDatabaseTable<long, PermissionsTableRecord>
{
    // constructor
    public PermissionsTable(DatabaseExecutor executor) : base(executor)
    { }

    public List<PermissionsTableRecord> Read()
    {
        string query = """
            select permission_id, description
            from permissions 
        """;

        // field identifiers to access specific colunm values
        //
        string id = nameof(PermissionsTableRecord.Permission_id);
        string desc = nameof(PermissionsTableRecord.Description);

        return Executor.Select(query, (reader) => new PermissionsTableRecord(
            Permission_id: reader.GetInt64(id),
            Description: reader.GetString(desc)
        ));
    }

    public bool Delete(long primaryKey)
    {
        string query = """
            delete from permissions 
            where permission_id = @permission_id
        """;

        // execute the query with the provided primary key
        //
        int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
        {
            parameters.Add(parameterName: "@permission_id", SqliteType.Integer).Value = primaryKey;
        });
        return rowsUpdated > 0;
    }
}
