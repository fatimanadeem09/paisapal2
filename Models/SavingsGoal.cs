using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaisaPal.Models;

public class SavingsGoal
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    public decimal TargetAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentAmount { get; set; }

    public DateTime? Deadline { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Today;

    [NotMapped]
    public decimal ProgressPercentage =>
        TargetAmount <= 0 ? 0 : Math.Min((CurrentAmount / TargetAmount) * 100m, 100m);
}
