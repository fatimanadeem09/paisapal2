using Microsoft.EntityFrameworkCore;
using PaisaPal.Data;
using PaisaPal.Models;

namespace PaisaPal.Services;

public class SavingsService : ISavingsService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    public SavingsService(IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<SavingsGoal>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.SavingsGoals
            .OrderByDescending(g => g.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(SavingsGoal goal)
    {
        await using var db = await _factory.CreateDbContextAsync();

        db.SavingsGoals.Add(goal);
        await db.SaveChangesAsync();
    }

    public async Task AddContributionAsync(int id, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.");

        await using var db = await _factory.CreateDbContextAsync();

        var goal = await db.SavingsGoals.FindAsync(id);
        if (goal == null)
            return;

        goal.CurrentAmount = Math.Min(goal.CurrentAmount + amount, goal.TargetAmount);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var goal = await db.SavingsGoals.FindAsync(id);
        if (goal != null)
        {
            db.SavingsGoals.Remove(goal);
            await db.SaveChangesAsync();
        }
    }
}
