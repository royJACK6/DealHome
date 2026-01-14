namespace DealHome.DAL.Interfaces
{
    public interface IRepository<T>
    {
        void Add(T entity);
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Update(T entity);
        void Delete(T entity);
        void SaveChanges();
        void HardDelete(T entity);
        IEnumerable<T> GetDeleted();
        IEnumerable<T> GetAllDeleted();
    }
}
