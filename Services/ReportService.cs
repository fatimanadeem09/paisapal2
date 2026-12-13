using Microsoft.EntityFrameworkCore;
using PaisaPal.Data;
using PaisaPal.Models;

namespace PaisaPal.Services;

public class ReportService : IReportService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    public ReportService(IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        var now = DateTime.Today;
        var start = new DateTime(now.Year, now.Month, 1);
        var end = start.AddMonths(1);

        var items = await db.Transactions
            .Where(t => t.Date >= start && t.Date < end)
            .ToListAsync();

        return new DashboardSummary
        {
            TotalIncome = items.Where(t => t.Type == "Income").Sum(t => t.Amount),
            TotalExpenses = items.Where(t => t.Type == "Expense").Sum(t => t.Amount),
            TransactionCount = items.Count
        };
    }

    public async Task<Dictionary<string, decimal>> GetExpenseByCategoryAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        var now = DateTime.Today;
        var start = new DateTime(now.Year, now.Month, 1);
        var end = start.AddMonths(1);

        return await db.Transactions
            .Where(t => t.Type == "Expense"
                && t.Date >= start
                && t.Date < end)
            .GroupBy(t => t.Category)
            .Select(g => new
            {
                Category = g.Key,
                Total = g.Sum(t => t.Amount)
            })
            .ToDictionaryAsync(x => x.Category, x => x.Total);
    }
}
