using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DealHome.DAL.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private DbSet<Product> _dbSet;
        private readonly DealHomeDbContext _dbContext;
        public ProductRepository(DealHomeDbContext dealHomeDbContext) : base(dealHomeDbContext)
        {
            _dbContext = dealHomeDbContext;
            _dbSet = dealHomeDbContext.Set<Product>();
        }
        public Product GetByName(string name)
        {
            return _dbSet.FirstOrDefault(p => p.Name == name); 
        }
    }
}
