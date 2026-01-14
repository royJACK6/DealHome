using DealHome.BLL.Interfaces;
using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;

namespace DealHome.BLL.Services
{
    public class NotificationService(INotificationRepository notificationRepository) : INotificationService
    {
        private readonly INotificationRepository _notificationRepository = notificationRepository;

        public bool SendNotification(string message)
        {
            var notification = new Notification
            {
                Message = message,
                SentDate = DateTime.Now
            };

            _notificationRepository.Add(notification);
            _notificationRepository.SaveChanges();

            return true;
        }
    }
}
