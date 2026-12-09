using Microsoft.Data.Sqlite;
using System.Data;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Core.database.tables
{    
    internal class ForwardedMessagesTable : 
        DatabaseTable, 
        IDatabaseTable<Guid, ForwardedMessageRecord>,
        IUpsertableTable<ForwardedMessageUpsertRecord>
    {
        // constructor
        public ForwardedMessagesTable(DatabaseExecutor executer) : base(executer) {}

        /// <summary>
        /// Forwarded Messages Table inserter/updater. Inserts a new forwarded message row if the 
        /// message_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        /// <param name="insertRecord">The insertion record of the parameters</param>
        public void Upsert(ForwardedMessageUpsertRecord upsertRecord)
        {
            if (upsertRecord.Message_id == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            // build the update query
            //
            string query = """
             insert into forwarded_messages (message_id, timestamp_ms, hop_count)
                values (
                    @message_id, 
                    COALESCE(@timestamp_ms, 0), -- defaults to 0 if unprovided timestamp on INSERT
                    COALESCE(@hop_count, 0) -- defaults to 0 if unprovided hop count on INSERT
                )
                on conflict (message_id)
                do update set -- runs only if INSERT failed
                    timestamp_ms = COALESCE(@timestamp_ms , timestamp_ms),
                    hop_count = COALESCE(@hop_count , hop_count)
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = (upsertRecord.Timestamp_ms == null)
                ? DBNull.Value
                : new DateTimeOffset((DateTime)upsertRecord.Timestamp_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = upsertRecord.Message_id.ToByteArray();
                parameters.Add(parameterName: "@timestamp_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@hop_count", SqliteType.Integer).Value = (object?)upsertRecord.Hop_count ?? DBNull.Value;

            });
        }

        /// <summary>
        /// Reads all of the forwarded messages records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<ForwardedMessageRecord> Read()
        {
            string query = """
                select message_id, timestamp_ms, hop_count
                from forwarded_messages 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(ForwardedMessageRecord.Message_id);
            string timestamp = nameof(ForwardedMessageRecord.Timestamp_ms);
            string hop = nameof(ForwardedMessageRecord.Hop_count);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Executor.Select(query, (reader) => new ForwardedMessageRecord(
                Message_id: new Guid(reader.GetFieldValue<byte[]>(id)),
                Timestamp_ms: DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(timestamp)).LocalDateTime,
                Hop_count: reader.GetByte(hop)
            ));
        }

        /// <summary>
        /// Table row deleter. deletes a row from the table based on the provided primary key.
        /// </summary>
        /// <param name="primaryKey">The primary key of the row to delete</param>
        /// <returns>True if successfuly deleted, False otherwise</returns>
        public bool Delete(Guid primaryKey)
        {
            if (primaryKey == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            string query = """
                delete from forwarded_messages 
                where message_id = @message_id
            """;

            // execute the query with the provided message id
            //
            int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = primaryKey.ToByteArray();
            });
            return rowsUpdated > 0;
        }
    }
}
