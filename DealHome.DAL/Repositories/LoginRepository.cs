using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Repositories
{
    public class LoginRepository : Repository<Login>, ILoginRepository
    {
        public LoginRepository(DealHomeDbContext dealHomeDbContext) : base(dealHomeDbContext)
        {
        }
    }
}
