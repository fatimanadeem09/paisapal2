using Microsoft.EntityFrameworkCore;
using PaisaPal.Models;

namespace PaisaPal.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<SavingsGoal> SavingsGoals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Food", Type = "Expense", IsDefault = true },
            new Category { Id = 2, Name = "Transport", Type = "Expense", IsDefault = true },
            new Category { Id = 3, Name = "Shopping", Type = "Expense", IsDefault = true },
            new Category { Id = 4, Name = "Bills", Type = "Expense", IsDefault = true },
            new Category { Id = 5, Name = "Education", Type = "Expense", IsDefault = true },
            new Category { Id = 6, Name = "Salary", Type = "Income", IsDefault = true },
            new Category { Id = 7, Name = "Pocket Money", Type = "Income", IsDefault = true },
            new Category { Id = 8, Name = "Other", Type = "Expense", IsDefault = true }
        );

        modelBuilder.Entity<Budget>()
            .HasIndex(b => new { b.Category, b.Month, b.Year })
            .IsUnique();
    }
}
