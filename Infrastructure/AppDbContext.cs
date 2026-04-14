using FinanceTracker.Api.Configurations;
using FinanceTracker.Api.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Infrastructure
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        protected override  void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>(cat =>
            {
                cat.HasKey(c => c.Id);
                cat.Property(c => c.Name).HasMaxLength(100).IsRequired();

                cat.Property(c=>c.NormalizedName).HasMaxLength(100).IsRequired();
                cat.HasIndex(c => new { c.OwnerUserId, c.NormalizedName }).IsUnique();

                cat.Property(c=>c.OwnerUserId).HasMaxLength(450).IsRequired();
            });
            modelBuilder.Entity<RefreshToken>(re =>
            {
                re.HasKey(r => r.Id);

                re.Property(r => r.OwnerUserId).HasMaxLength(450).IsRequired();
                re.Property(r=>r.TokenHash).IsRequired();

                re.HasIndex(r=>r.TokenHash).IsUnique();
                re.HasIndex(r => new { r.OwnerUserId, r.ExpiresAtUtc });
            });
            modelBuilder.ApplyConfiguration(new TransactionConfiguration());
        }
    }
}
