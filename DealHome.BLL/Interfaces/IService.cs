namespace DealHome.BLL.Services
{
    public interface IService<T> where T : class
    {
        void Add(T entity);
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Update(T entity);
        void Delete(int id);
        void SaveChanges();
    }
}