using TacMesh.Core.database;
using TacMesh.Core.database.tables;
using TacMesh.Core.interfaces.database;
using System.Data;
using Microsoft.Data.Sqlite;

namespace TacMesh.Builder.database.tables;

/// <summary>
/// Users table record definition of each row's fields
/// </summary>
public record UsersTableRecord(long User_id, string User_name, long Role_id, byte[] Ecdh_key, byte[] Ecdsa_key);

public class UsersTable : DatabaseTable, IDatabaseTable<long, UsersTableRecord>, IInsertableTable<UsersTableRecord>
{
    // constructor
    public UsersTable(DatabaseExecutor executor) : base(executor)
    { }

    public void Insert(UsersTableRecord insertRecord)
    {
        if (insertRecord == null || insertRecord.User_name == null ||
            insertRecord.Ecdh_key == null || insertRecord.Ecdsa_key == null)
            throw new ArgumentException("[Users Table] All arguments must not be null.");

        string query = """
            insert into users (user_id, user_name, role_id, ecdh_key, ecdsa_key)
            values (@user_id, @user_name, @role_id, @ecdh_key, @ecdsa_key) 
        """;

        Executor.ExecuteQuery(query, parameters =>
        {
            parameters.Add(parameterName: "@user_id", SqliteType.Integer).Value = insertRecord.User_id;
            parameters.Add(parameterName: "@user_name", SqliteType.Text).Value = insertRecord.User_name;
            parameters.Add(parameterName: "@role_id", SqliteType.Integer).Value = insertRecord.Role_id;
            parameters.Add(parameterName: "@ecdh_key", SqliteType.Blob).Value = insertRecord.Ecdh_key;
            parameters.Add(parameterName: "@ecdsa_key", SqliteType.Blob).Value = insertRecord.Ecdsa_key;
        });
    }

    public List<UsersTableRecord> Read()
    {
        string query = """
            select user_id, user_name, role_id, ecdh_key, ecdsa_key
            from users 
        """;

        // field identifiers to access specific colunm values
        //
        string id = nameof(UsersTableRecord.User_id);
        string name = nameof(UsersTableRecord.User_name);
        string role = nameof(UsersTableRecord.Role_id);
        string ecdh = nameof(UsersTableRecord.Ecdh_key);
        string ecdsa = nameof(UsersTableRecord.Ecdsa_key);

        return Executor.Select(query, (reader) => new UsersTableRecord(
            User_id: reader.GetInt64(id),
            User_name: reader.GetString(name),
            Role_id: reader.GetInt64(role),
            Ecdh_key: reader.GetFieldValue<byte[]>(ecdh),
            Ecdsa_key: reader.GetFieldValue<byte[]>(ecdsa)
        ));
    }

    public bool Delete(long primaryKey)
    {
        string query = """
            delete from users 
            where user_id = @user_id
        """;

        // execute the query with the provided primary key
        //
        int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
        {
            parameters.Add(parameterName: "@user_id", SqliteType.Integer).Value = primaryKey;
        });
        return rowsUpdated > 0;
    }
}
