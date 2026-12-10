using CafeFlow.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Context
{
    // Veritabanı köprüsü. DbContext'ten miras alır (: DbContext).
    public class CafeFlowContext : DbContext
    {
        // Bağlantı ayarını (connection string) dışarıdan alıyoruz.
        // WebUI'deki Program.cs bunu verecek; bu yapıya
        // Dependency Injection denir.
        public CafeFlowContext(DbContextOptions<CafeFlowContext> options)
            : base(options)
        {
        }

        // Her DbSet, veritabanında bir tablo olacak.
        // Tablo adları, property adlarından gelir (Categories, Products...).
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductOption> ProductOptions { get; set; }
        public DbSet<CafeTable> Tables { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // Model kurallarını burada tanımlarız (Fluent API).
        // EF Core, migration oluştururken bu metodu çalıştırır.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1) Para alanları: toplam 18 hane, 2'si küsurat.
            modelBuilder.Entity<Product>()
                .Property(p => p.BasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<ProductOption>()
                .Property(o => o.ExtraPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Order>()
                .Property(o => o.Subtotal).HasPrecision(18, 2);
            modelBuilder.Entity<Order>()
                .Property(o => o.DeliveryFee).HasPrecision(18, 2);
            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<OrderDetail>()
                .Property(d => d.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<OrderDetail>()
                .Property(d => d.LineTotal).HasPrecision(18, 2);

            // 2) QR token benzersiz olsun (unique index).
            modelBuilder.Entity<CafeTable>()
                .HasIndex(t => t.QrToken).IsUnique();

            // 3) Silme davranışı: bağlı kayıt varsa silmeye izin verme.
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Zincirin sonunda base metodu çağırmak iyi alışkanlıktır.
            base.OnModelCreating(modelBuilder);
        }
    }
}