using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;
using System.Data;
using Microsoft.Data.Sqlite;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Roles table record definition of each row's fields
/// </summary>
public record RolesTableRecord(long Role_id, string Role_name);

public class RolesTable : DatabaseTable, IDatabaseTable<long, RolesTableRecord>
{
    // constructor
    public RolesTable(DatabaseExecutor executor) : base(executor)
    { }

    public List<RolesTableRecord> Read()
    {
        string query = """
            select role_id, role_name
            from roles 
        """;

        // field identifiers to access specific colunm values
        //
        string id = nameof(RolesTableRecord.Role_id);
        string name = nameof(RolesTableRecord.Role_name);

        return Executor.Select(query, (reader) => new RolesTableRecord(
            Role_id: reader.GetInt64(id),
            Role_name: reader.GetString(name)
        ));
    }

    public bool Delete(long primaryKey)
    {
        string query = """
            delete from roles 
            where role_id = @role_id
        """;

        // execute the query with the provided primary key
        //
        int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
        {
            parameters.Add(parameterName: "@role_id", SqliteType.Integer).Value = primaryKey;
        });
        return rowsUpdated > 0;
    }
}
