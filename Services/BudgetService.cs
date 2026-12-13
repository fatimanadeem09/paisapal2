using Microsoft.EntityFrameworkCore;
using PaisaPal.Data;
using PaisaPal.Models;

namespace PaisaPal.Services;

public class BudgetService : IBudgetService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    public BudgetService(IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<Budget>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.Budgets
            .OrderByDescending(b => b.Year)
            .ThenByDescending(b => b.Month)
            .ToListAsync();
    }

    public async Task SaveAsync(Budget budget)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var existing = await db.Budgets.FirstOrDefaultAsync(b =>
            b.Category == budget.Category &&
            b.Month == budget.Month &&
            b.Year == budget.Year);

        if (existing == null)
        {
            db.Budgets.Add(budget);
        }
        else
        {
            existing.Amount = budget.Amount;
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var budget = await db.Budgets.FindAsync(id);
        if (budget != null)
        {
            db.Budgets.Remove(budget);
            await db.SaveChangesAsync();
        }
    }

    public async Task<decimal> GetSpentAsync(Budget budget)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var start = new DateTime(budget.Year, budget.Month, 1);
        var end = start.AddMonths(1);

        return await db.Transactions
            .Where(t => t.Type == "Expense"
                && t.Category == budget.Category
                && t.Date >= start
                && t.Date < end)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;
    }
}
