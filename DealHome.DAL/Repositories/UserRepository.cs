using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DealHome.DAL.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(DealHomeDbContext dealHomeDbContext) : base(dealHomeDbContext)
        {
        }
    }
}