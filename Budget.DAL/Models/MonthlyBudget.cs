using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Budget.DAL.Models;
public class MonthlyBudget
{
    [Key]
    public int MonthlyBudgetId { get; set; }
    [Required]
    [ForeignKey("Category")]
    public int CategoryId { get; set; }
    [Required]
    public int Year { get; set; }
    [Required]
    public int Month { get; set; }
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    [Required]
    [ForeignKey("User")]
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public Category Category { get; set; } = null!;
}

