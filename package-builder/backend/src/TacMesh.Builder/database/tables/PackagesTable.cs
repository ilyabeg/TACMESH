using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Packages table record definition of each row's fields
/// </summary>
public record PackagesTableRecord(long PackageId, double Version, string DemFile, byte[] Signature);

public class PackagesTable : DatabaseTable, IDatabaseTable<long, PackagesTableRecord>, IInsertableTable<PackagesTableRecord>
{
    // constructor
    public PackagesTable(DatabaseExecutor executor) : base(executor)
    {

    }

    public void Insert(PackagesTableRecord insertRecord)
    {
        throw new NotImplementedException();
    }

    public List<PackagesTableRecord> Read()
    {
        throw new NotImplementedException();
    }

    public bool Delete(long primaryKey)
    {
        throw new NotImplementedException();
    }
}
