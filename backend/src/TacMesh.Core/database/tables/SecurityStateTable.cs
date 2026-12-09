using Microsoft.Data.Sqlite;
using System.Data;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Core.database.tables
{    
    internal class SecurityStateTable : 
        DatabaseTable, 
        IDatabaseTable<string, SecurityStateRecord>,
        IUpsertableTable<SecurityStateUpsertRecord>
    {
        // constructor
        public SecurityStateTable(DatabaseExecutor executer) : base(executer) {}

        /// <summary>
        /// Security State Table updater. Inserts a new or updates and existing security state row if the 
        /// node_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        /// <param name="upsertRecord">The povided insertion parameters record</param>
        public void Upsert(SecurityStateUpsertRecord upsertRecord)
        {
            if (string.IsNullOrWhiteSpace(upsertRecord.Node_id))
                throw new ArgumentException(message: "[NodeDatabase] node_id must not be null!");

            // build the update query
            //
            string query = """
                insert into security_state (node_id, key_state, sender_counter)
                values (
                    @node_id, 
                    @key_state, -- defaults to NULL value on INSERT (allowed for key state)
                    COALESCE(@sender_counter, 0) -- defaults to 0 if unprovided sender counter on INSERT
                )
                on conflict (node_id)
                do update set -- runs only if INSERT failed
                    key_state = COALESCE(@key_state, key_state),
                    sender_counter = MAX(COALESCE(@sender_counter, sender_counter), sender_counter) -- ensure max value only
            """;

            // execute the query with the provided params
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@node_id", SqliteType.Text).Value = upsertRecord.Node_id;
                parameters.Add(parameterName: "@key_state", SqliteType.Blob).Value = (object?)upsertRecord.Key_state ?? DBNull.Value;
                parameters.Add(parameterName: "@sender_counter", SqliteType.Integer).Value = (object?)upsertRecord.Sender_counter ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Reads all of the security state records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<SecurityStateRecord> Read()
        {
            string query = """
                select node_id, key_state, sender_counter
                from security_state
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(SecurityStateRecord.Node_id);
            string key = nameof(SecurityStateRecord.Key_state);
            string sender = nameof(SecurityStateRecord.Sender_counter);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Executor.Select(query, (reader) => new SecurityStateRecord(
                Node_id: reader.GetString(id),
                Key_state: reader.IsDBNull(key) ? null : reader.GetFieldValue<byte[]>(key), // ensure null if DBNull
                Sender_counter: reader.GetInt64(sender)
            ));
        }

        /// <summary>
        /// Table row deleter. deletes a row from the table based on the provided primary key.
        /// </summary>
        /// <param name="primaryKey">The primary key of the row to delete</param>
        /// <returns>True if successfuly deleted, False otherwise</returns>
        public bool Delete(string primaryKey)
        {
            if (string.IsNullOrWhiteSpace(primaryKey))
                throw new ArgumentException(message: "[NodeDatabase] Node_id must not be empty!");

            string query = """
                delete from security_state
                where node_id = @node_id
            """;

            // execute the query with the provided message id
            //
            int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@node_id", SqliteType.Text).Value = primaryKey;
            });
            return rowsUpdated > 0;
        }
    }
}
