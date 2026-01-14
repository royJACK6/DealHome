using DealHome.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DealHome.DAL
{
    public class DealHomeDbContext : DbContext
    {
        public DealHomeDbContext(DbContextOptions<DealHomeDbContext> options) : base(options)
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Sale> Sale { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Notification> Notification { get; set; }
        public DbSet<Picture> Picture { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
