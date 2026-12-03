using Microsoft.EntityFrameworkCore;
using PO.Models;

namespace PO.DAL;

public class WebAPIDbContext : DbContext
{
    public WebAPIDbContext (DbContextOptions<WebAPIDbContext> options) : base(options)
    {

    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Shipper> Shippers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Replace with SQL Server, SQLite, or PostgreSQL provider as needed
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=WebApiPoDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
