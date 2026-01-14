namespace DealHome.DAL.Interfaces
{
    public interface IPersistenceTable
    {
        public int CreatedUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        bool IsDeleted { get; set; }
        DateTime? DeletedAt { get; set; }
        int? DeletedUserId { get; set; }
    }
}
