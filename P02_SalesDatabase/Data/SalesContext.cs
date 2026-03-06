using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Data.ModelConfigurations;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data;

internal class SalesContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Store> Stores { get; set; }
    public DbSet<Sale> Sales { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=SalesDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerConfiguration).Assembly);

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                ProductId = 1,
                Name = "Laptop",
                Quantity = 50f,
                Price = 1200m
            },
            new Product
            {
                ProductId = 2,
                Name = "Mouse",
                Quantity = 200f,
                Price = 25m
            },
            new Product
            {
                ProductId = 3,
                Name = "Keyboard",
                Quantity = 150f,
                Price = 45m
            }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer
            {
                CustomerId = 1,
                Name = "Ahmed Hassan",
                Email = "ahmed@example.com",
                CreditCardNumber = "1111222233334444"
            },
            new Customer
            {
                CustomerId = 2,
                Name = "Sara Ali",
                Email = "sara@example.com",
                CreditCardNumber = "5555666677778888"
            },
            new Customer
            {
                CustomerId = 3,
                Name = "Omar Khaled",
                Email = "omar@example.com",
                CreditCardNumber = "9999000011112222"
            }
        );

        modelBuilder.Entity<Store>().HasData(
            new Store
            {
                StoreId = 1,
                Name = "Cairo Store"
            },
            new Store
            {
                StoreId = 2,
                Name = "Alex Store"
            }
        );

        modelBuilder.Entity<Sale>().HasData(
            new Sale
            {
                SaleId = 1,
                Date = new DateTime(2025, 1, 10),
                ProductId = 1,
                CustomerId = 1,
                StoreId = 1
            },
            new Sale
            {
                SaleId = 2,
                Date = new DateTime(2025, 2, 5),
                ProductId = 2,
                CustomerId = 2,
                StoreId = 1
            },
            new Sale
            {
                SaleId = 3,
                Date = new DateTime(2025, 3, 1),
                ProductId = 3,
                CustomerId = 3,
                StoreId = 2
            }
        );
    }
}