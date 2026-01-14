using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Entities
{
    public class Category : IPersistenceTable
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedUserId { get; set; }
        public int CreatedUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
