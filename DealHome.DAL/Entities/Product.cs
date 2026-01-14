using DealHome.DAL.Interfaces;

namespace DealHome.DAL.Entities
{
    public class Product : IPersistenceTable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int Availability { get; set; }
        public int CategoryId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedUserId { get; set; }
        public int CreatedUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
