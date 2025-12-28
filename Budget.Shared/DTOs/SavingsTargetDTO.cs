using System.ComponentModel.DataAnnotations;

namespace Budget.Shared.DTOs;

public class SavingsTargetCreateDTO
{
    [Required]
    [Display(Name = "Target Name")]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "Description")]
    public string? Description { get; set; }
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Target amount must be greater than 0")]
    [Display(Name = "Target Amount")]
    public decimal TargetAmount { get; set; }
    [Display(Name = "Target Date (Optional)")]
    [FutureDate(ErrorMessage = "Target date must be in the future")]
    public DateTime? TargetDate { get; set; }
}

public class SavingsTargetEditDTO
{
    [Required]
    public int SavingsTargetId { get; set; }
    [Required]
    [Display(Name = "Target Name")]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "Description")]
    public string? Description { get; set; }
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Target amount must be greater than 0")]
    [Display(Name = "Target Amount")]
    public decimal TargetAmount { get; set; }
    [Display(Name = "Target Date (Optional)")]
    [FutureDate(ErrorMessage = "Target date must be in the future")]
    public DateTime? TargetDate { get; set; }
}

public class SavingsTargetAddAmountDTO
{
    [Required]
    public int SavingsTargetId { get; set; }
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    [Display(Name = "Amount to Add")]
    public decimal Amount { get; set; }
}

public class SavingsTargetViewDTO
{
    public int SavingsTargetId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal TargetAmount { get; set; }
    public DateTime? TargetDate { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public decimal ProgressPercentage { get; set; }
    public bool IsCompleted { get; set; }
}

public class FutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;

        if (value is DateTime dateValue)
        {
            return dateValue > DateTime.Today;
        }

        return false;
    }
}

