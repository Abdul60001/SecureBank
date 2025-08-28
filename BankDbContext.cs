// SecureBank.Infrastructure/BankDbContext.cs
using Microsoft.EntityFrameworkCore;
using SecureBank.Domain.Entities;

public class BankDbContext : DbContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Account>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.AccountNumber).IsUnique();
            e.Property(x => x.Balance).HasColumnType("decimal(18,2)");
            e.HasMany<Transaction>().WithOne().HasForeignKey(t => t.AccountId);
        });

        b.Entity<Transaction>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        });
    }
}
