using FinanceTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        public DbSet<Category> Categories => Set<Category>();

        protected override  void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(cat =>
            {
                cat.HasKey(c => c.Id);
                cat.Property(c => c.Name).HasMaxLength(100).IsRequired();
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
