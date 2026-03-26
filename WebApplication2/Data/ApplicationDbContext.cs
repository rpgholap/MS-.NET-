using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<RationShop> RationShops { get; set; }
        public DbSet<RationCard> RationCards { get; set; }
        public DbSet<MonthlyEntitlement> MonthlyEntitlements { get; set; }
        public DbSet<StockAllocation> StockAllocations { get; set; }
        public DbSet<RationShopStock> RationShopStock { get; set; }
        public DbSet<RationDistributionLogs> RationDistributionLogs { get; set; }
        public DbSet<otp> otps { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique Email constraint
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Enum conversions
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<User>()
                .Property(u => u.Status)
                .HasConversion<string>();

            modelBuilder.Entity<RationShop>()
                .Property(s => s.Status)
                .HasConversion<string>();

            modelBuilder.Entity<RationCard>()
                .Property(r => r.Status)
                .HasConversion<string>();

            modelBuilder.Entity<StockAllocation>()
                .Property(a => a.Status)
                .HasConversion<string>();

            modelBuilder.Entity<StockAllocation>()
                .Property(a => a.grain)
                .HasConversion<string>();

            modelBuilder.Entity<RationDistributionLogs>()
                .Property(d => d.Status)
                .HasConversion<string>();

            modelBuilder.Entity<RationDistributionLogs>()
                .Property(d => d.grain)
                .HasConversion<string>();

            modelBuilder.Entity<MonthlyEntitlement>()
                .Property(m => m.grain)
                .HasConversion<string>();

            modelBuilder.Entity<RationShopStock>()
                .Property(s => s.grain)
                .HasConversion<string>();

            // Unique Card Number
            modelBuilder.Entity<RationCard>()
                .HasIndex(r => r.CardNumber)
                .IsUnique();

            // RationCard → Citizen (User) by Email
            modelBuilder.Entity<RationCard>()
                .HasOne(r => r.Citizen)
                .WithMany()
                .HasForeignKey(r => r.CitizenEmail)
                .HasPrincipalKey(u => u.Email)
                .OnDelete(DeleteBehavior.Restrict);

            // RationCard → RationShop
            modelBuilder.Entity<RationCard>()
                .HasOne(r => r.Shop)
                .WithMany()
                .HasForeignKey(r => r.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            // RationShop → Shopkeeper (User)
            modelBuilder.Entity<RationShop>()
                .HasOne(rs => rs.Shopkeeper)
                .WithMany()
                .HasForeignKey(rs => rs.ShopkeeperId)
                .OnDelete(DeleteBehavior.Restrict);

            // StockAllocation → RationShop
            modelBuilder.Entity<StockAllocation>()
                .HasOne(sa => sa.Shop)
                .WithMany()
                .HasForeignKey(sa => sa.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            // StockAllocation → Admin (User)
            modelBuilder.Entity<StockAllocation>()
                .HasOne(sa => sa.Admin)
                .WithMany()
                .HasForeignKey(sa => sa.AllocatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // RationShopStock → RationShop
            modelBuilder.Entity<RationShopStock>()
                .HasOne(s => s.Shop)
                .WithMany()
                .HasForeignKey(s => s.ShopId)
                .OnDelete(DeleteBehavior.Cascade);

            // RationDistributionLogs → RationCard
            modelBuilder.Entity<RationDistributionLogs>()
                .HasOne(d => d.RationCard)
                .WithMany()
                .HasForeignKey(d => d.CardNumber)
                .OnDelete(DeleteBehavior.Restrict);

            // RationDistributionLogs → RationShop
            modelBuilder.Entity<RationDistributionLogs>()
                .HasOne(d => d.Shop)
                .WithMany()
                .HasForeignKey(d => d.ShopId)
                .OnDelete(DeleteBehavior.Restrict);
        }



    }
}
