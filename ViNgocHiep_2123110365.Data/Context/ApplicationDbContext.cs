using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Entities;

namespace ViNgocHiep_2123110365.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        #region Declare 18 DbSets
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<PasswordReset> PasswordResets { get; set; } = null!;
        public DbSet<UserAddress> UserAddresses { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductVariant> ProductVariants { get; set; } = null!;
        public DbSet<ProductImage> ProductImages { get; set; } = null!;
        public DbSet<Specification> Specifications { get; set; } = null!;
        public DbSet<ProductSpecValue> ProductSpecValues { get; set; } = null!;

        public DbSet<InventoryTransaction> InventoryTransactions { get; set; } = null!;
        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<StockIn> StockIns { get; set; } = null!;

        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;

        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductVariant>().Property(p => p.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Order>().Property(o => o.ShippingFee).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<OrderItem>().Property(oi => oi.PriceSnapshot).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<StockIn>().Property(s => s.TotalAmount).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<UserAddress>().Property(u => u.Latitude).HasColumnType("decimal(10,8)");
            modelBuilder.Entity<UserAddress>().Property(u => u.Longitude).HasColumnType("decimal(11,8)");

            modelBuilder.Entity<PasswordReset>().Property(p => p.OtpCode).HasColumnType("CHAR(6)").IsRequired();

            modelBuilder.Entity<User>().HasIndex(u => new { u.Email, u.DeletedAt }).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => new { c.Slug, c.DeletedAt }).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => new { p.Slug, p.DeletedAt }).IsUnique();
            modelBuilder.Entity<ProductVariant>().HasIndex(pv => new { pv.Sku, pv.DeletedAt }).IsUnique();

            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductSpecValue>()
                .HasOne(psv => psv.Product)
                .WithMany(p => p.ProductSpecValues)
                .HasForeignKey(psv => psv.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}