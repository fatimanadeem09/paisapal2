using PaisaPal.Models;

namespace PaisaPal.Services;

public interface IBudgetService
{
    Task<List<Budget>> GetAllAsync();
    Task SaveAsync(Budget budget);
    Task DeleteAsync(int id);
    Task<decimal> GetSpentAsync(Budget budget);
}
