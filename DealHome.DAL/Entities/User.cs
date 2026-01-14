using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Entities
{
    public class User : IPersistenceTable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public decimal Bill { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedUserId { get; set; }
        public int CreatedUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
