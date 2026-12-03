using Microsoft.EntityFrameworkCore;
using BankingEntities.Entities;

namespace BankingAssignemnt;

public class BankingDbContext : DbContext
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<AccountType> AccountTypes => Set<AccountType>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<LoanPayment> LoanPayments => Set<LoanPayment>();
    public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. UNIQUE INDEX: Prevent duplicate account numbers
        modelBuilder.Entity<BankAccount>()
            .HasIndex(a => a.AccountNumber)
            .IsUnique();

        // 2. REQUIRED & MAX LENGTH: Enforce constraints on Customer Email
        modelBuilder.Entity<Customer>()
            .Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(150);

        // 3. PRECISION FOR MONEY: Set decimal(18,2) for Balance
        modelBuilder.Entity<BankAccount>()
            .Property(a => a.Balance)
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0.00m);

        // 4. ONE-TO-MANY RELATIONSHIP & DELETE BEHAVIOR:
        // A Customer has many BankAccounts; restrict deleting a Customer if accounts exist
        modelBuilder.Entity<BankAccount>()
            .HasOne(a => a.Customer)
            .WithMany(c => c.BankAccounts)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // 5. DEFAULT VALUE & CASCADE DELETE:
        // Deleting a Loan deletes its LoanPayments, and Status defaults to "Pending"
        modelBuilder.Entity<Loan>()
            .Property(l => l.Status)
            .HasDefaultValue("Pending");

        modelBuilder.Entity<LoanPayment>()
            .HasOne(lp => lp.Loan)
            .WithMany(l => l.Payments)
            .HasForeignKey(lp => lp.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Replace with SQL Server, SQLite, or PostgreSQL provider as needed
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=BankingAssignmentDb;Trusted_Connection=True;");
        }
    }
}