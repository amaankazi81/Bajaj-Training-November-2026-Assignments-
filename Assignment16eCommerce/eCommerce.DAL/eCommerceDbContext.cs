using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.DAL;

public class eCommerceDbContext : DbContext
{
    public eCommerceDbContext(DbContextOptions<eCommerceDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //Category Validation
        modelBuilder.Entity<Category>()
            .HasKey(p => p.CategoryId);

        modelBuilder.Entity<Category>()
            .Property(c => c.CategoryName)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<Category>()
            .Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(200);

        //Products Validations
        modelBuilder.Entity<Product>()
            .HasKey(p => p.ProductId);

        modelBuilder.Entity<Product>()
            .Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Product>()
            .Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<Product>()
            .Property(p => p.Gender)
            .IsRequired()
            .HasMaxLength(15);

        modelBuilder.Entity<Product>()
            .Property(p => p.Picture)
            .HasMaxLength(500);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Replace with SQL Server, SQLite, or PostgreSQL provider as needed
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=eCommerceDb;Trusted_Connection=True;");
        }
    }
}
