using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;
using System.Data;
using Microsoft.Data.Sqlite;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Roles X Permissions table record definition of each row's fields
/// </summary>
public record RolesPermissionsTableRecord(long Role_id, long Permission_id);

public class RolesPermissionsTable : DatabaseTable, IDatabaseTable<RolesPermissionsTableRecord, RolesPermissionsTableRecord>
{
    // constructor
    public RolesPermissionsTable(DatabaseExecutor executor) : base(executor)
    { }

    public List<RolesPermissionsTableRecord> Read()
    {
        string query = """
            select role_id, permission_id
            from roles_permissions 
        """;

        // field identifiers to access specific colunm values
        //
        string role = nameof(RolesPermissionsTableRecord.Role_id);
        string permission = nameof(RolesPermissionsTableRecord.Permission_id);

        return Executor.Select(query, (reader) => new RolesPermissionsTableRecord(
            Role_id: reader.GetInt64(role),
            Permission_id: reader.GetInt64(permission)
        ));
    }

    public bool Delete(RolesPermissionsTableRecord primaryKey)
    {
        ArgumentNullException.ThrowIfNull(primaryKey, paramName: nameof(primaryKey));

        string query = """
            delete from roles_permissions 
            where role_id = @role_id AND permission_id = @permission_id
        """;

        // execute the query with the provided primary key
        //
        int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
        {
            parameters.Add(parameterName: "@role_id", SqliteType.Integer).Value = primaryKey.Role_id;
            parameters.Add(parameterName: "@permission_id", SqliteType.Integer).Value = primaryKey.Permission_id;
        });
        return rowsUpdated > 0;
    }
}
