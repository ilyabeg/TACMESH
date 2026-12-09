namespace TacMesh.Core.interfaces.database
{
    public interface IDatabaseTable<TPrimaryKey, TReadRecord>
    {
        List<TReadRecord> Read();
        bool Delete(TPrimaryKey primaryKey);
    }

    public interface IInsertableTable<TInsertRecord>
    {
        void Insert(TInsertRecord insertRecord);
    }

    public interface IUpdatableTable<TUpdateRecord>
    {
        void Update(TUpdateRecord updateRecord);
    }

    /// <summary>
    /// Upsate / Insert
    /// </summary>
    public interface IUpsertableTable<TUpsertRecord>
    {
        void Upsert(TUpsertRecord updateRecord);
    }
}
