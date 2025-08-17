namespace IndeciesManager.Interfaces
{
    public interface ILuceneIndexService<T>
    {
        void RebuildIndex(IEnumerable<T> items);     // wipe & rebuild
        void Upsert(T item, string id);             // add or replace one doc by id
        void DeleteById(string id);                 // delete one doc
    }
}
