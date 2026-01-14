using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Repositories
{
    public class SaleRepository : Repository<Sale>, ISaleRepository
    {
        public SaleRepository(DealHomeDbContext dealHomeDbContext) : base(dealHomeDbContext)
        {
        }
    }
}
