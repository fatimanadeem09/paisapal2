using PaisaPal.Models;

namespace PaisaPal.Services;

public interface ITransactionService
{
    Task<List<Transaction>> GetAllAsync();
    Task AddAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task DeleteAsync(int id);
}
