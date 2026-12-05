using Microsoft.EntityFrameworkCore;
using ZioReseller.Models.Database;

namespace ZioReseller.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Reseller> Resellers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Reseller>(entity =>
            {
                entity.ToTable("Resellers");
                entity.HasKey(x => x.ResellerID);
                entity.Property(x => x.CommissionValue)
                    .HasColumnType("decimal(18,2)");
            });
        }
    }
}