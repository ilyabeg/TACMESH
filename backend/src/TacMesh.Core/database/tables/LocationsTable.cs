using Microsoft.Data.Sqlite;
using System.Data;
using TacMesh.Core.interfaces.database;

namespace TacMesh.Core.database.tables
{    
    internal class LocationsTable : 
        DatabaseTable, 
        IDatabaseTable<string, LocationRecord>,
        IUpsertableTable<LocationRecord>
    {
        // constructor
        public LocationsTable(DatabaseExecutor executer) : base(executer) {}

        /// <summary>
        /// Locations Table updater. Updates or Inserts a new location report row if the 
        /// source_id does not exist in the table yet. Otherwise, updates the existing
        /// row using the provided parameters.
        /// </summary>
        public void Upsert(LocationRecord upsertRecord)
        {
            if (string.IsNullOrWhiteSpace(upsertRecord.Source_id) || upsertRecord.Digital_signature == null)
                throw new ArgumentException(message: "[NodeDatabase] source_id and signature must not be null!");

            // build the update query
            //
            string query = """
            insert into locations (source_id, location_x, location_y, digital_signature)
                values (
                    @source_id, 
                    @location_x,
                    @location_y,
                    @digital_signature
                )
                on conflict (source_id)
                do update set -- runs only if INSERT failed
                    location_x = @location_x,
                    location_y = @location_y,
                    digital_signature = @digital_signature
            """;

            // execute the query with the provided params
            //
            Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@source_id", SqliteType.Text).Value = upsertRecord.Source_id;
                parameters.Add(parameterName: "@location_x", SqliteType.Real).Value = upsertRecord.Location_x;
                parameters.Add(parameterName: "@location_y", SqliteType.Real).Value = upsertRecord.Location_y;
                parameters.Add(parameterName: "@digital_signature", SqliteType.Blob).Value = upsertRecord.Digital_signature;
            });
        }

        /// <summary>
        /// Reads all of the location records from the database
        /// </summary>
        /// <returns>List of all row records from the table</returns>
        public List<LocationRecord> Read()
        {
            string query = """
                select source_id, location_x, location_y, digital_signature
                from locations 
            """;

            // field identifiers to access specific colunm values
            //
            string id = nameof(LocationRecord.Source_id);
            string x = nameof(LocationRecord.Location_x);
            string y = nameof(LocationRecord.Location_y);
            string sig = nameof(LocationRecord.Digital_signature);

            // attach lambda to read the specific field values
            // using the provided reader from the reader helper method
            //
            return Executor.Select(query, (reader) => new LocationRecord(
                Source_id: reader.GetString(id),
                Location_x: reader.GetDouble(x),
                Location_y: reader.GetDouble(y),
                Digital_signature: reader.GetFieldValue<byte[]>(sig)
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
                throw new ArgumentException(message: "[NodeDatabase] source_id must not be empty!");

            string query = """
                delete from locations 
                where source_id = @source_id
            """;

            // execute the query with the provided message id
            //
            int rowsUpdated = Executor.ExecuteQuery(query, (parameters) =>
            {
                parameters.Add(parameterName: "@source_id", SqliteType.Text).Value = primaryKey;
            });
            return rowsUpdated > 0;
        }
    }
}
