using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Users table record definition of each row's fields
/// </summary>
public record UsersTableRecord(long UserId, string UserName, long RoleId, byte[] EcdhKey, byte[] EcdsaKey);

public class UsersTable : DatabaseTable, IDatabaseTable<long, UsersTableRecord>, IInsertableTable<UsersTableRecord>
{
    // constructor
    public UsersTable(DatabaseExecutor executor) : base(executor)
    {

    }

    public void Insert(UsersTableRecord insertRecord)
    {
        throw new NotImplementedException();
    }

    public List<UsersTableRecord> Read()
    {
        throw new NotImplementedException();
    }

    public bool Delete(long primaryKey)
    {
        throw new NotImplementedException();
    }
}
