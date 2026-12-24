using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Roles table record definition of each row's fields
/// </summary>
public record RolesTableRecord(long RoleId, string RoleName);

public class RolesTable : DatabaseTable, IDatabaseTable<long, RolesTableRecord>
{
    // constructor
    public RolesTable(DatabaseExecutor executor) : base(executor)
    {

    }

    public List<RolesTableRecord> Read()
    {
        throw new NotImplementedException();
    }

    public bool Delete(long primaryKey)
    {
        throw new NotImplementedException();
    }
}
