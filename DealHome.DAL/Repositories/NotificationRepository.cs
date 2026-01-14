using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(DealHomeDbContext dealHomeDbContext) : base(dealHomeDbContext)
        {
        }
    }
}
