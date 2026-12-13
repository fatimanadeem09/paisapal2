namespace PaisaPal.Models;

public class DashboardSummary
{
    public decimal TotalIncome { get; set; }

    public decimal TotalExpenses { get; set; }

    public decimal Balance => TotalIncome - TotalExpenses;

    public int TransactionCount { get; set; }
}
