using PaisaPal.Models;

namespace PaisaPal.Services;

public interface IReportService
{
    Task<DashboardSummary> GetSummaryAsync();
    Task<Dictionary<string, decimal>> GetExpenseByCategoryAsync();
}
