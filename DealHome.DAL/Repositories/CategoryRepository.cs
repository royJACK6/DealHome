using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(DealHomeDbContext dealHomeDbContext) : base(dealHomeDbContext)
        {
        }
    }
}
