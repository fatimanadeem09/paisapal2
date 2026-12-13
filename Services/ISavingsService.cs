using PaisaPal.Models;

namespace PaisaPal.Services;

public interface ISavingsService
{
    Task<List<SavingsGoal>> GetAllAsync();
    Task AddAsync(SavingsGoal goal);
    Task AddContributionAsync(int id, decimal amount);
    Task DeleteAsync(int id);
}
