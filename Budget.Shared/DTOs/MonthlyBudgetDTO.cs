using System.ComponentModel.DataAnnotations;

namespace Budget.Shared.DTOs;

public class MonthlyBudgetCreateDTO
{
    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    [Required]
    [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
    [Display(Name = "Month")]
    public int Month { get; set; }
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Year must be greater than 0")]
    [Display(Name = "Year")]
    public int Year { get; set; }
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    [Display(Name = "Budget Amount")]
    public decimal Amount { get; set; }
}

public class MonthlyBudgetEditDTO
{
    [Required]
    public int MonthlyBudgetId { get; set; }
    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    [Required]
    [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
    [Display(Name = "Month")]
    public int Month { get; set; }
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Year must be greater than 0")]
    [Display(Name = "Year")]
    public int Year { get; set; }
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    [Display(Name = "Budget Amount")]
    public decimal Amount { get; set; }
}

public class MonthlyBudgetViewDTO
{
    public int MonthlyBudgetId { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal? SpentAmount { get; set; }
    public decimal? RemainingAmount { get; set; }
}
