using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Permissions table record definition of each row's fields
/// </summary>
public record PermissionsTableRecord(long RoleId, string RoleName);

public class PermissionsTable : DatabaseTable, IDatabaseTable<long, PermissionsTableRecord>
{
    // constructor
    public PermissionsTable(DatabaseExecutor executor) : base(executor)
    {

    }

    public List<PermissionsTableRecord> Read()
    {
        throw new NotImplementedException();
    }

    public bool Delete(long primaryKey)
    {
        throw new NotImplementedException();
    }
}
