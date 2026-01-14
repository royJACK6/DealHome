using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Entities
{
    public class Login : IPersistenceTable
    {
        public string Email { get; set; }

        public string Password { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedUserId { get; set; }
        public int CreatedUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
