using Microsoft.Data.Sqlite;
using System.Data;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Core.database.tables
{    
    internal class WoundedEventsTable : 
        DatabaseTable, 
        IDatabaseTable<int, WoundedEventRecord>,
        IInsertableTable<WoundedEventRecord>,
        IUpdatableTable<WoundedEventUpdateRecord>
    {
        // constructor
        public WoundedEventsTable(DatabaseExecutor executer) : base(executer) {}

        /// <summary>
        /// Wounded Events Table inserter. Inserts a new row into the wounded events
        /// table using the provided parameters.
        /// </summary>
        /// <param name="insertRecord">The wounded event record to insert</param>
        public void Insert(WoundedEventRecord insertRecord)
        {
            // build the update query
            //
            string query = """
                insert into wounded_events (
                    event_id,
                    location_x,
                    location_y,
                    urgency_level,
                    timestamp_ms,
                    chosen_route
                )
                values (
                    @event_id,
                    @location_x,
                    @location_y,
                    @urgency_level,
                    @timestamp_ms,
                    @chosen_route
                )
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = new DateTimeOffset(insertRecord.Timestamp_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@event_id", SqliteType.Integer).Value = insertRecord.Event_id;
                parameters.Add(parameterName: "@location_x", SqliteType.Real).Value = insertRecord.Location_x;
                parameters.Add(parameterName: "@location_y", SqliteType.Real).Value = insertRecord.Location_y;
                parameters.Add(parameterName: "@urgency_level", SqliteType.Integer).Value = insertRecord.Urgency_level;
                parameters.Add(parameterName: "@timestamp_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@chosen_route", SqliteType.Blob).Value = (object?)insertRecord.Chosen_route ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Wounded Events Table updater. updates and exisisting row in the table
        /// using the provided parameters.
        /// </summary>
        /// <param name="updateRecord">The provided update parameters</param>
        public void Update(WoundedEventUpdateRecord updateRecord)
        {
            // build the update query
            //
            string query = """
                update wounded_events
                set location_x = COALESCE(@location_x, location_x),
                    location_y = COALESCE(@location_y, location_y),
                    urgency_level = COALESCE(@urgency_level, urgency_level),
                    timestamp_ms = COALESCE(@timestamp_ms, timestamp_ms),
                    chosen_route = COALESCE(@chosen_route, chosen_route)
                where event_id = @event_id
            """;

            // convert timestamp to unix epoch time in ms
            //
            object time_ms = (updateRecord.Timestamp_ms == null)
                ? DBNull.Value
                : new DateTimeOffset((DateTime)updateRecord.Timestamp_ms).ToUnixTimeMilliseconds();

            // execute the query with the provided params
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@event_id", SqliteType.Integer).Value = updateRecord.Event_id;
                parameters.Add(parameterName: "@location_x", SqliteType.Real).Value = (object?)updateRecord.Location_x ?? DBNull.Value;
                parameters.Add(parameterName: "@location_y", SqliteType.Real).Value = (object?)updateRecord.Location_y ?? DBNull.Value;
                parameters.Add(parameterName: "@urgency_level", SqliteType.Integer).Value = (object?)updateRecord.Urgency_level ?? DBNull.Value;
                parameters.Add(parameterName: "@timestamp_ms", SqliteType.Integer).Value = time_ms;
                parameters.Add(parameterName: "@chosen_route", SqliteType.Blob).Value = (object?)updateRecord.Chosen_route ?? DBNull.Value;
            });
        }

        /// <summary>
        /// Reads all of the wounded events records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<WoundedEventRecord> Read()
        {
            string query = """
                select event_id, location_x, location_y, urgency_level, timestamp_ms, chosen_route
                from wounded_events 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(WoundedEventRecord.Event_id);
            string x = nameof(WoundedEventRecord.Location_x);
            string y = nameof(WoundedEventRecord.Location_y);
            string urgency = nameof(WoundedEventRecord.Urgency_level);
            string timestamp = nameof(WoundedEventRecord.Timestamp_ms);
            string route = nameof(WoundedEventRecord.Chosen_route);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Executor.Select(query, (reader) => new WoundedEventRecord(
                Event_id: reader.GetInt32(id),
                Location_x: reader.GetDouble(x),
                Location_y: reader.GetDouble(y),
                Urgency_level: reader.GetInt32(urgency),
                Timestamp_ms: DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(timestamp)).LocalDateTime,
                Chosen_route: reader.IsDBNull(route) ? null : reader.GetFieldValue<byte[]>(route) // ensure null if DBNull
            ));
        }

        /// <summary>
        /// Table row deleter. deletes a row from the table based on the provided primary key.
        /// </summary>
        /// <param name="primaryKey">The primary key of the row to delete</param>
        /// <returns>True if successfuly deleted, False otherwise</returns>
        public bool Delete(int primaryKey)
        {
            string query = """
                delete from wounded_events 
                where event_id = @event_id
            """;

            // execute the query with the provided message id
            //
            int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@event_id", SqliteType.Integer).Value = primaryKey;
            });
            return rowsUpdated > 0;           
        }
    }
}
