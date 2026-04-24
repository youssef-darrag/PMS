using Microsoft.EntityFrameworkCore;
using PMS.Models;

namespace PMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<DeliveryOrder> DeliveryOrders { get; set; }
        public DbSet<DamageRecord> DamageRecords { get; set; }
        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DamageRecord>()
                .HasOne(d => d.ReportedBy)
                .WithMany(u => u.ReportedDamages)
                .HasForeignKey(d => d.ReportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DamageRecord>()
                .HasOne(d => d.ApprovedBy)
                .WithMany(u => u.ApprovedDamages)
                .HasForeignKey(d => d.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Alerts)
                .WithOne(a => a.Product)
                .HasForeignKey(a => a.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "manager", PasswordHash = "123", FullName = "أحمد مدير", Role = "Manager", IsActive = true },
                new User { UserId = 2, Username = "pharmacist", PasswordHash = "123", FullName = "سارة صيدلي", Role = "Pharmacist", IsActive = true },
                new User { UserId = 3, Username = "delivery", PasswordHash = "123", FullName = "خالد مندوب", Role = "Delivery", IsActive = true },
                new User { UserId = 4, Username = "cleaner", PasswordHash = "123", FullName = "محمد نظافة", Role = "Cleaner", IsActive = true },
                new User { UserId = 5, Username = "pharmacist2", PasswordHash = "123", FullName = "ليلى صيدلي", Role = "Pharmacist", IsActive = true }
            );

            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { SupplierId = 1, Name = "شركة الحكمة", ContactPerson = "علي", Phone = "0100000001", Email = "hekma@example.com", Rating = 4.5m, DeliveryTime = "2-3 أيام" },
                new Supplier { SupplierId = 2, Name = "شركة سيجما", ContactPerson = "مها", Phone = "0100000002", Email = "sigma@example.com", Rating = 4.2m, DeliveryTime = "3-4 أيام" },
                new Supplier { SupplierId = 3, Name = "شركة النيل", ContactPerson = "عادل", Phone = "0100000003", Email = "nile@example.com", Rating = 3.9m, DeliveryTime = "أسبوع" }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "بنادول", ActiveIngredient = "باراسيتامول", Price = 5.0m, Stock = 50, MinStock = 10, ExpirationDate = DateTime.Now.AddMonths(3), SupplierId = 1 },
                new Product { ProductId = 2, Name = "أدول", ActiveIngredient = "باراسيتامول", Price = 4.5m, Stock = 0, MinStock = 10, ExpirationDate = DateTime.Now.AddMonths(5), SupplierId = 2 },
                new Product { ProductId = 3, Name = "بروفين", ActiveIngredient = "ايبوبروفين", Price = 8.0m, Stock = 20, MinStock = 5, ExpirationDate = DateTime.Now.AddDays(25), SupplierId = 1 },
                new Product { ProductId = 4, Name = "سبازمو-دجستين", ActiveIngredient = "دروتافيرين", Price = 12.0m, Stock = 8, MinStock = 15, ExpirationDate = DateTime.Now.AddMonths(2), SupplierId = 2 },
                new Product { ProductId = 5, Name = "سيتال", ActiveIngredient = "سيتريزين", Price = 7.5m, Stock = 100, MinStock = 20, ExpirationDate = DateTime.Now.AddMonths(6), SupplierId = 3 },
                new Product { ProductId = 6, Name = "فيفادول", ActiveIngredient = "باراسيتامول", Price = 6.0m, Stock = 3, MinStock = 10, ExpirationDate = DateTime.Now.AddMonths(1), SupplierId = 1 },
                new Product { ProductId = 7, Name = "أموكسيسيلين", ActiveIngredient = "أموكسيسيلين", Price = 15.0m, Stock = 45, MinStock = 20, ExpirationDate = DateTime.Now.AddDays(10), SupplierId = 2 }
            );

            // Seed Sales
            modelBuilder.Entity<Sale>().HasData(
                new Sale { SaleId = 1, InvoiceNumber = "INV-1001", CustomerName = "محمد عميل", TotalAmount = 25.0m, PaymentMethod = "Cash", SaleDate = DateTime.Now.AddDays(-5), UserId = 2 },
                new Sale { SaleId = 2, InvoiceNumber = "INV-1002", CustomerName = "نورا", TotalAmount = 12.0m, PaymentMethod = "Card", SaleDate = DateTime.Now.AddDays(-3), UserId = 5 },
                new Sale { SaleId = 3, InvoiceNumber = "INV-1003", CustomerName = "يوسف", TotalAmount = 30.0m, PaymentMethod = "Digital", SaleDate = DateTime.Now.AddDays(-1), UserId = 1 }
            );

            modelBuilder.Entity<SaleItem>().HasData(
                new SaleItem { SaleItemId = 1, SaleId = 1, ProductId = 1, Quantity = 3, UnitPrice = 5.0m },
                new SaleItem { SaleItemId = 2, SaleId = 1, ProductId = 3, Quantity = 1, UnitPrice = 8.0m },
                new SaleItem { SaleItemId = 3, SaleId = 2, ProductId = 4, Quantity = 1, UnitPrice = 12.0m },
                new SaleItem { SaleItemId = 4, SaleId = 3, ProductId = 5, Quantity = 4, UnitPrice = 7.5m }
            );

            // Seed DeliveryOrders
            modelBuilder.Entity<DeliveryOrder>().HasData(
                new DeliveryOrder { DeliveryOrderId = 1, SaleId = 1, CustomerName = "محمد عميل", CustomerPhone = "0111111111", CustomerAddress = "شارع النيل، القاهرة", Status = "Delivered", CreatedDate = DateTime.Now.AddDays(-5), DeliveryPersonId = 3 },
                new DeliveryOrder { DeliveryOrderId = 2, SaleId = 3, CustomerName = "يوسف", CustomerPhone = "0222222222", CustomerAddress = "مدينة نصر", Status = "OutForDelivery", CreatedDate = DateTime.Now.AddDays(-1), DeliveryPersonId = 3 }
            );

            // Seed DamageRecords
            modelBuilder.Entity<DamageRecord>().HasData(
                new DamageRecord { DamageRecordId = 1, ProductId = 2, Quantity = 5, DamageDate = DateTime.Now.AddDays(-10), Reason = "منتهي الصلاحية", ReportedByUserId = 4, ApprovedByUserId = 2, Status = "Approved" },
                new DamageRecord { DamageRecordId = 2, ProductId = 6, Quantity = 2, DamageDate = DateTime.Now.AddDays(-2), Reason = "تغليف ممزق", ReportedByUserId = 4, Status = "Pending" }
            );

            // Seed Alerts
            modelBuilder.Entity<Alert>().HasData(
                new Alert { AlertId = 1, Type = "Expiry", Message = "ينتهي صلاحية بروفين في 25 يوم", Priority = "Medium", ProductId = 3, AlertDate = DateTime.Now, Resolved = false },
                new Alert { AlertId = 2, Type = "LowStock", Message = "مخزون سبازمو-دجستين منخفض (8 فقط)", Priority = "High", ProductId = 4, AlertDate = DateTime.Now, Resolved = false }
            );
        }
    }
}