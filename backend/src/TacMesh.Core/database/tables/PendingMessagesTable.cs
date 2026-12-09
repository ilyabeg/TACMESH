using TacMesh.Core.interfaces.database;
using System.Data;
using Microsoft.Data.Sqlite;

namespace TacMesh.Core.database.tables
{    
    internal class PendingMessagesTable : 
        DatabaseTable, 
        IDatabaseTable<Guid, PendingMessageRecord>, 
        IInsertableTable<PendingMessageRecord>, 
        IUpdatableTable<PendingMessageUpdateRecord>
    {
        // constructor
        public PendingMessagesTable(DatabaseExecutor executer) : base(executer) {}

        /// <summary>
        /// Pending Message inserter. Inserts a new row into the pending messages
        /// table using the provided parameters.
        /// </summary>
        /// <param name="insertRecord">Record of the parameters to insert</param>
        public void Insert(PendingMessageRecord insertRecord)
        {
            if (insertRecord.Message_id == Guid.Empty || insertRecord.Raw_packet == null)
                throw new ArgumentException(message: "[NodeDatabase] message_id and pacjet bytes must not be empty!");

            // build the update command query
            //
            string query = """
                insert into pending_messages (message_id, priority, ttl, created_ms, copies_transferred, raw_packet)
                values (
                    @message_id,
                    @priority,
                    @ttl,
                    @created_ms,
                    @copies_transferred,
                    @raw_packet
                )
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = new DateTimeOffset(insertRecord.Created_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = insertRecord.Message_id.ToByteArray();
                parameters.Add(parameterName: "@priority", SqliteType.Integer).Value = insertRecord.Priority;
                parameters.Add(parameterName: "@ttl", SqliteType.Integer).Value = insertRecord.Ttl;
                parameters.Add(parameterName: "@created_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@copies_transferred", SqliteType.Integer).Value = insertRecord.Copies_transferred;
                parameters.Add(parameterName: "@raw_packet", SqliteType.Blob).Value = insertRecord.Raw_packet;
            });
        }

        /// <summary>
        /// Pending Messages Table updater. updates and exisisting row in the table
        /// using the provided parameters.
        /// </summary>
        /// <param name="updateRecord">Record of the parameters to insert</param>
        public void Update(PendingMessageUpdateRecord updateRecord)
        {
            if (updateRecord.Message_id == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            // build the update command query
            // NOTE: COALESCE(param1, param2,...) returns the first param which
            // is not null, meaning if a parameter was not provided, it keeps the 
            // original field value
            //
            string query = """
                update pending_messages
                set priority = COALESCE(@priority, priority),
                    ttl = COALESCE(@ttl, ttl),
                    created_ms = COALESCE(@created_ms, created_ms),
                    copies_transferred = COALESCE(@copies_transferred, copies_transferred),
                    raw_packet = COALESCE(@raw_packet, raw_packet)
                where message_id = @message_id
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = (updateRecord.Created_ms == null) ?
                DBNull.Value :
                new DateTimeOffset((DateTime)updateRecord.Created_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            // NOTE: pass in a DBNull value which is an SQL null instead of a c#
            // null ref for parameters which are null
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = updateRecord.Message_id.ToByteArray();
                parameters.Add(parameterName: "@priority", SqliteType.Integer).Value = (object?)updateRecord.Priority ?? DBNull.Value;
                parameters.Add(parameterName: "@ttl", SqliteType.Integer).Value = (object?)updateRecord.Ttl ?? DBNull.Value;
                parameters.Add(parameterName: "@created_ms", SqliteType.Integer).Value = (object?)time_ms ?? DBNull.Value;
                parameters.Add(parameterName: "@copies_transferred", SqliteType.Integer).Value = (object?)updateRecord.Copies_transferred ?? DBNull.Value;
                parameters.Add(parameterName: "@raw_packet", SqliteType.Blob).Value = (object?)updateRecord.Raw_packet ?? DBNull.Value;

            });
        }

        /// <summary>
        /// Increments the copies transferred count for a specific pending message if it exists.
        /// If the message does not exist, safely changes 0 rows.
        /// </summary>
        /// <param name="message_id">The message ID for which to increment copies transferred</param>
        public void IncCopiesTransferred(Guid message_id)
        {
            if (message_id == Guid.Empty)
                throw new ArgumentException(message: "[NodeDatabase] message_id must not be empty!");

            // build the update command query
            //
            string query = """
                update pending_messages
                set copies_transferred = copies_transferred + 1
                where message_id = @message_id
            """;

            // execute the query with the provided params
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@message_id", SqliteType.Blob).Value = message_id.ToByteArray();
            });
        }

        /// <summary>
        /// Reads all of the pending messages records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<PendingMessageRecord> Read()
        {
            string query = """
                select message_id, priority, ttl, created_ms, copies_transferred, raw_packet
                from pending_messages 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(PendingMessageRecord.Message_id);
            string priority = nameof(PendingMessageRecord.Priority);
            string ttl = nameof(PendingMessageRecord.Ttl);
            string created_ms = nameof(PendingMessageRecord.Created_ms);
            string copies = nameof(PendingMessageRecord.Copies_transferred);
            string packet = nameof(PendingMessageRecord.Raw_packet);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Executor.Select(query, (reader) => new PendingMessageRecord(
                Message_id: new Guid(reader.GetFieldValue<byte[]>(id)),
                Priority: reader.GetInt32(priority),
                Ttl: reader.GetInt64(ttl),
                Created_ms: DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(created_ms)).LocalDateTime,
                Copies_transferred: reader.GetInt32(copies),
                Raw_packet: reader.GetFieldValue<byte[]>(packet)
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

            // build the delete command query
            //
            string query = """
                delete from pending_messages                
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
