using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;
using System.Data;
using Microsoft.Data.Sqlite;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Packages table record definition of each row's fields
/// </summary>
public record PackagesTableRecord(long Package_id, double Version, string Dem_file, byte[] Signature);

public class PackagesTable : DatabaseTable, IDatabaseTable<long, PackagesTableRecord>, IInsertableTable<PackagesTableRecord>
{
    // constructor
    public PackagesTable(DatabaseExecutor executor) : base(executor)
    { }

    public void Insert(PackagesTableRecord insertRecord)
    {
        if (insertRecord == null || insertRecord.Dem_file == null || insertRecord.Signature == null)
            throw new ArgumentException("[Packages Table] All arguments must not be null.");

        string query = """
            insert into packages (package_id, version, dem_file, signature)
            values (@package_id, @version, @dem_file, @signature) 
        """;

        Executor.ExecuteQuery(query, parameters =>
        {
            parameters.Add(parameterName: "@package_id", SqliteType.Integer).Value = insertRecord.Package_id;
            parameters.Add(parameterName: "@version", SqliteType.Real).Value = insertRecord.Version;
            parameters.Add(parameterName: "@dem_file", SqliteType.Text).Value = insertRecord.Dem_file;
            parameters.Add(parameterName: "@signature", SqliteType.Blob).Value = insertRecord.Signature;
        });
    }

    public List<PackagesTableRecord> Read()
    {
        string query = """
            select package_id, version, dem_file, signature
            from packages
        """;

        // field identifiers to access specific colunm values
        //
        string id = nameof(PackagesTableRecord.Package_id);
        string version = nameof(PackagesTableRecord.Version);
        string dem = nameof(PackagesTableRecord.Dem_file);
        string signature = nameof(PackagesTableRecord.Signature);

        return Executor.Select(query, (reader) => new PackagesTableRecord(
            Package_id: reader.GetInt64(id),
            Version: reader.GetDouble(version),
            Dem_file: reader.GetString(dem),
            Signature: reader.GetFieldValue<byte[]>(signature)
        ));
    }

    public bool Delete(long primaryKey)
    {
        string query = """
            delete from packages
            where package_id = @package_id
        """;

        // execute the query with the provided primary key
        //
        int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
        {
            parameters.Add(parameterName: "@package_id", SqliteType.Integer).Value = primaryKey;
        });
        return rowsUpdated > 0;
    }
}
