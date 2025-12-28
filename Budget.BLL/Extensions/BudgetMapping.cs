using Budget.DAL.Models;
using Budget.Shared.DTOs;

namespace Budget.BLL.Extensions;
public static class BudgetMapping
{
    public static MonthlyBudgetEditDTO ToEditDTO(this MonthlyBudget budget)
    {
        return new MonthlyBudgetEditDTO
        {
            MonthlyBudgetId = budget.MonthlyBudgetId,
            CategoryId = budget.CategoryId,
            Year = budget.Year,
            Month = budget.Month,
            Amount = budget.Amount,
        };
    }

    public static MonthlyBudget ToModel(this MonthlyBudgetCreateDTO budget, string userId, int id = 0)
    {
        return new MonthlyBudget
        {
            MonthlyBudgetId = id,
            CategoryId = budget.CategoryId,
            Year = budget.Year,
            Month = budget.Month,
            Amount = budget.Amount,
            UserId = userId
        };
    }

    public static MonthlyBudgetViewDTO ToViewDTO(this MonthlyBudget budget, decimal spentAmount = 0)
    {
        return new MonthlyBudgetViewDTO
        {
            MonthlyBudgetId = budget.MonthlyBudgetId,
            CategoryId = budget.CategoryId,
            CategoryName = budget.Category?.Name ?? string.Empty,
            Year = budget.Year,
            Month = budget.Month,
            MonthName = new DateTime(budget.Year, budget.Month, 1).ToString("MMMM"),
            Amount = budget.Amount,
            SpentAmount = spentAmount,
            RemainingAmount = budget.Amount - spentAmount
        };
    }
}

