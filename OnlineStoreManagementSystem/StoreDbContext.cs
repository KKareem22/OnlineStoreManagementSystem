using Microsoft.EntityFrameworkCore;
using OnlineStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStoreManagementSystem
{
    internal class StoreDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=OnlineStoreManagementSystemDB;Trusted_Connection=true;TrustServerCertificate=true");

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<BankTransferPayment> BankTransferPayments { get; set; }
        public DbSet<CreditCardPayment> CreditCardPayments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region TPH
            modelBuilder.Entity<Payment>()
                .HasDiscriminator<string>("PaymentType")
                .HasValue<BankTransferPayment>("BankTransfer")
                .HasValue<CreditCardPayment>("CreditCard");
            #endregion
            #region Own
            modelBuilder.Entity<Customer>(EB =>
            {
                EB.OwnsOne(c => c.Address, AB =>
                {
                    AB.Property(a => a.Street).HasMaxLength(50);
                    AB.Property(a => a.City).HasMaxLength(50);
                    AB.Property(a => a.ZipCode).HasMaxLength(20);
                });
            });
            #endregion
            //Category
            modelBuilder.Entity<Category>(EB =>
            {
                EB.Property(c => c.Description).HasMaxLength(500);
                EB.Property(c => c.Name).IsRequired().HasMaxLength(100);
                EB.HasMany(c => c.Products).WithOne(p => p.Category).HasForeignKey(p => p.CategoryId);
            });
            //Product
            modelBuilder.Entity<Product>(EB =>
            {
                EB.Property(p => p.Name).HasMaxLength(100);
                EB.Property(p => p.Price).HasColumnType("decimal(18,2)");
                EB.HasMany(p => p.OrderItems).WithOne(oi => oi.Product).HasForeignKey(oi => oi.ProductId);
                EB.Property(p => p.IsActive).HasDefaultValue(true);
            });
            //Customer
            modelBuilder.Entity<Customer>(Eb =>
            {
                Eb.Property(c => c.Name).HasMaxLength(50);
                Eb.Property(c => c.Email).HasMaxLength(100);
                Eb.HasMany(c => c.Orders).WithOne(o => o.Customer).HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            });
            //Order
            modelBuilder.Entity<Order>(EB =>
            {
                EB.Property(o => o.OrderDate).HasDefaultValueSql("GETDATE()");
                EB.HasMany(o => o.OrderItems).WithOne(oi => oi.Order).HasForeignKey(oi => oi.OrderId);

            });
            //OrderItem
            modelBuilder.Entity<OrderItem>(EB =>
            {
                EB.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");

            });
            //Payment
            modelBuilder.Entity<Payment>(EB =>
            {
                EB.Property(p => p.Amount).HasColumnType("decimal(18,2)");
                EB.HasOne(p => p.Order).WithOne(o => o.Payment).HasForeignKey<Payment>(p => p.OrderId);
            });

            

            //Seed Data
            #region Datat Seeding
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Category01" },
                new Category { Id = 2, Name = "Category02" },
                new Category { Id = 3, Name = "Category03" }
            );
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Product01",Price=50m ,CategoryId=1 },
                new Product { Id = 2, Name = "Product02",Price=90m, CategoryId = 2 },
                new Product { Id = 3, Name = "Product03",Price=65, CategoryId = 1 },
                new Product { Id = 4, Name = "Product04",Price=80, CategoryId = 3 },
                new Product { Id = 5, Name = "Product05",Price=90, CategoryId = 3}
            );


            #endregion
            //Shadow Property
            #region Shadow
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if(!entityType.IsOwned())
                {
                    modelBuilder.Entity(entityType.Name)
                    .Property<DateTime>("CreatedAt").
                    HasDefaultValueSql("GETDATE()");
                }
            }

            #endregion
        }
    }
}
