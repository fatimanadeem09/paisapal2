using Microsoft.EntityFrameworkCore;
using PaisaPal.Data;
using PaisaPal.Models;

namespace PaisaPal.Services;

public class TransactionService : ITransactionService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    public TransactionService(IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<Transaction>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.Transactions
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task AddAsync(Transaction transaction)
    {
        await using var db = await _factory.CreateDbContextAsync();

        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        await using var db = await _factory.CreateDbContextAsync();

        db.Transactions.Update(transaction);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var transaction = await db.Transactions.FindAsync(id);
        if (transaction != null)
        {
            db.Transactions.Remove(transaction);
            await db.SaveChangesAsync();
        }
    }
}
