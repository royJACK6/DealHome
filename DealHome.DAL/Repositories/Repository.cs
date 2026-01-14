using DealHome.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DealHome.DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class, IPersistenceTable
    {
        private DbSet<T> _dbSet;
        private readonly DealHomeDbContext _dbContext;

        public Repository(DealHomeDbContext dealHomeDbContext)
        {
            _dbContext = dealHomeDbContext;
            _dbSet = dealHomeDbContext.Set<T>();
        }

        public void Add(T entity)
        {
            entity.CreatedAt = DateTime.Now;
            _dbSet.Add(entity);
        }

        public void Delete(T entity)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.Now;
            _dbSet.Update(entity);
        }

        public void HardDelete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public IEnumerable<T> GetAll()
        {
            return _dbSet.Where(entity => !entity.IsDeleted).ToList();
        }

        public T GetById(int id)
        {
            return _dbSet.FirstOrDefault(entity =>
            EF.Property<int>(entity, "Id") == id && !entity.IsDeleted);
        }
        public void SaveChanges()
        {
            _dbContext.SaveChanges();
        }

        public void Update(T entity)
        {
            entity.UpdatedAt = DateTime.Now;
            _dbSet.Update(entity);
        }

        public IEnumerable<T> GetDeleted()
        {
            return _dbSet.Where(entity => entity.IsDeleted).ToList();
        }

        public IEnumerable<T> GetAllDeleted()
        {
            return _dbSet.ToList();
        }
    }
}