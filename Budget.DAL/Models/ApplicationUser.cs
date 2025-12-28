using Microsoft.AspNetCore.Identity;

namespace Budget.DAL.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<MonthlyBudget> MonthlyBudgets { get; set; } = new List<MonthlyBudget>();
    public ICollection<SavingsTarget> SavingsTargets { get; set; } = new List<SavingsTarget>();
}

