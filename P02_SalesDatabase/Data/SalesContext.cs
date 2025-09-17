using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data
{
    internal class SalesContext :DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=localhost;Integrated Security=True;DataBase= Sales;Encrypt=True;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId);
 
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.productId);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.store)
                .WithMany(st => st.Sales)
                .HasForeignKey(s => s.StoreId);
            modelBuilder.Entity<Product>()
                .Property(p => p.Description)
                .HasDefaultValue("No description");
            modelBuilder.Entity<Sale>()
                .Property(s => s.Date)
                .HasDefaultValueSql("GETDATE()");

        }
    }
}
