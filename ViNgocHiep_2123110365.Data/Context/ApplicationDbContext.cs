using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Interfaces;

namespace ViNgocHiep_2123110365.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        #region Declare DbSets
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

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<StockInDetail> StockInDetails { get; set; }

        public DbSet<Banner> Banners { get; set; }
        public DbSet<ProductView> ProductViews { get; set; }

        public DbSet<TeamMember> TeamMembers { get; set; }

        public DbSet<Warehouse> Warehouses { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CartItem>().Property(c => c.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.ShippingFee).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(oi => oi.PriceSnapshot).HasPrecision(18, 2);
            modelBuilder.Entity<ProductVariant>().Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<StockIn>().Property(s => s.TotalAmount).HasPrecision(18, 2);

            modelBuilder.Entity<UserAddress>().Property(u => u.Latitude).HasPrecision(11, 8);
            modelBuilder.Entity<UserAddress>().Property(u => u.Longitude).HasPrecision(11, 8);


            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.ProductVariant)
                .WithMany(pv => pv.OrderItems)
                .HasForeignKey(oi => oi.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductSpecValue>()
                .HasOne(ps => ps.Product)
                .WithMany(p => p.ProductSpecValues)
                .HasForeignKey(ps => ps.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>().HasIndex(u => new { u.Email, u.DeletedAt }).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => new { c.Slug, c.DeletedAt }).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => new { p.Slug, p.DeletedAt }).IsUnique();
            modelBuilder.Entity<ProductVariant>().HasIndex(pv => new { pv.Sku, pv.DeletedAt }).IsUnique();
            modelBuilder.Entity<StockInDetail>().Property(sd => sd.ImportPrice).HasPrecision(18, 2);

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.ProductVariant)
                .WithMany(pv => pv.CartItems)
                .HasForeignKey(ci => ci.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockInDetail>()
                .HasOne(sd => sd.StockIn)
                .WithMany(s => s.StockInDetails)
                .HasForeignKey(sd => sd.StockInId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StockInDetail>()
                .HasOne(sd => sd.ProductVariant)
                .WithMany(pv => pv.StockInDetails)
                .HasForeignKey(sd => sd.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Banner>(entity =>
            {
                entity.HasQueryFilter(b => b.DeletedAt == null);

                entity.Property(b => b.Title).HasMaxLength(255);
                entity.Property(b => b.Subtitle).HasMaxLength(150);
                entity.Property(b => b.Description).HasMaxLength(500);
                entity.Property(b => b.ImageUrl).HasMaxLength(500);
                entity.Property(b => b.VideoUrl).HasMaxLength(500);
                entity.Property(b => b.ButtonText).HasMaxLength(50);
                entity.Property(b => b.LinkUrl).HasMaxLength(500);

                entity.Property(b => b.Placement).HasConversion<int>();
            });

            modelBuilder.Entity<ProductView>(entity =>
            {
                entity.HasKey(pv => pv.Id);
                entity.HasIndex(pv => pv.UserId);
                entity.HasIndex(pv => pv.ProductId);
                entity.HasOne(pv => pv.User)
                    .WithMany()
                    .HasForeignKey(pv => pv.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pv => pv.Product)
                    .WithMany()
                    .HasForeignKey(pv => pv.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TeamMember>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.HasQueryFilter(t => t.DeletedAt == null);
                entity.Property(t => t.FullName).HasMaxLength(150);
                entity.Property(t => t.Position).HasMaxLength(150);
                entity.Property(t => t.AvatarUrl).HasMaxLength(500);
                entity.Property(t => t.Bio).HasMaxLength(1000);
            });
        }

        // 2. Viết lại hàm SaveChangesAsync (Cơ chế 2 bước)
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.UserId;
            var auditEntries = new List<AuditEntry>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                    continue;

                var auditEntry = new AuditEntry
                {
                    TableName = entry.Entity.GetType().Name,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };
                auditEntries.Add(auditEntry);

                foreach (var property in entry.Properties)
                {
                    // NẾU LÀ PROPERTY TẠM THỜI (Ví dụ ID lúc Create), LƯU VÀO DANH SÁCH CHỜ
                    if (property.IsTemporary)
                    {
                        auditEntry.TemporaryProperties.Add(property);
                        continue;
                    }

                    string propertyName = property.Metadata.Name;

                    if (property.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[propertyName] = property.CurrentValue!;
                        continue;
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.Action = "CREATE";
                            auditEntry.NewValues[propertyName] = property.CurrentValue!;
                            break;

                        case EntityState.Deleted:
                            auditEntry.Action = "DELETE";
                            auditEntry.OldValues[propertyName] = property.OriginalValue!;
                            break;

                        case EntityState.Modified:
                            if (property.IsModified && !Equals(property.OriginalValue, property.CurrentValue))
                            {
                                auditEntry.Action = "UPDATE";
                                auditEntry.OldValues[propertyName] = property.OriginalValue!;
                                auditEntry.NewValues[propertyName] = property.CurrentValue!;
                            }
                            break;
                    }
                }
            }

            // BƯỚC LƯU 1: Lưu các thay đổi thực tế vào Database (Hành động này sẽ ép DB sinh ra ID thật)
            var result = await base.SaveChangesAsync(cancellationToken);

            // SAU KHI LƯU 1: Quét lại những Audit bị thiếu ID, bốc ID thật vừa tạo gán vào
            foreach (var auditEntry in auditEntries.Where(a => a.TemporaryProperties.Any()))
            {
                // Update lại action cho chắc chắn
                if (string.IsNullOrEmpty(auditEntry.Action)) auditEntry.Action = "CREATE";

                foreach (var prop in auditEntry.TemporaryProperties)
                {
                    if (prop.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue!;
                    }
                    else
                    {
                        auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue!;
                    }
                }
            }

            // BƯỚC LƯU 2: Đẩy Audit Log đã hoàn chỉnh vào Database
            if (auditEntries.Any())
            {
                foreach (var auditEntry in auditEntries)
                {
                    var log = new AuditLog
                    {
                        UserId = auditEntry.UserId,
                        Action = auditEntry.Action,
                        TableName = auditEntry.TableName,
                        RecordId = JsonSerializer.Serialize(auditEntry.KeyValues),
                        OldData = auditEntry.OldValues.Any() ? JsonSerializer.Serialize(auditEntry.OldValues) : null,
                        NewData = auditEntry.NewValues.Any() ? JsonSerializer.Serialize(auditEntry.NewValues) : null,
                        CreatedAt = auditEntry.CreatedAt
                    };
                    AuditLogs.Add(log);
                }
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
    }

    public class AuditEntry
    {
        public Guid? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        public DateTime CreatedAt { get; set; }

        public List<Microsoft.EntityFrameworkCore.ChangeTracking.PropertyEntry> TemporaryProperties { get; } = new();
    }
}