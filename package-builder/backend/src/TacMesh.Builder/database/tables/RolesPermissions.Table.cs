using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Roles X Permissions table record definition of each row's fields
/// </summary>
public record RolesPermissionsTableRecord(long RoleId, long PermissionId);

public class RolesPermissionsTable : DatabaseTable, IDatabaseTable<RolesPermissionsTableRecord, RolesPermissionsTableRecord>
{
    // constructor
    public RolesPermissionsTable(DatabaseExecutor executor) : base(executor)
    {

    }

    public List<RolesPermissionsTableRecord> Read()
    {
        throw new NotImplementedException();
    }

    public bool Delete(RolesPermissionsTableRecord primaryKey)
    {
        throw new NotImplementedException();
    }
}
