using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Packages X Users table record definition of each row's fields
/// </summary>
public record PackagesUsersTableRecord(long PackageId, long UserId);

public class PackagesUsersTable : DatabaseTable, IDatabaseTable<PackagesUsersTableRecord, PackagesUsersTableRecord>, IInsertableTable<PackagesUsersTableRecord>
{
    // constructor
    public PackagesUsersTable(DatabaseExecutor executor) : base(executor)
    {

    }

    public void Insert(PackagesUsersTableRecord insertRecord)
    {
        throw new NotImplementedException();
    }

    public List<PackagesUsersTableRecord> Read()
    {
        throw new NotImplementedException();
    }

    public bool Delete(PackagesUsersTableRecord primaryKey)
    {
        throw new NotImplementedException();
    }
}
