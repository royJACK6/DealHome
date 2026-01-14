using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Entities
{
    public class Notification : IPersistenceTable
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;

        public DateTime SentDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedUserId { get; set; }
        public int CreatedUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
