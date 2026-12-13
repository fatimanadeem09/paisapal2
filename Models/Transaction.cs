using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaisaPal.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [Range(0.01, 100000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    public string Type { get; set; } = "Expense";

    [Required]
    public string Category { get; set; } = "Other";

    public DateTime Date { get; set; } = DateTime.Today;

    public string? Description { get; set; }
}
