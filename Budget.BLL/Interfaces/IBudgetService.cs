using Budget.DAL.Models;
using Budget.Shared.DTOs;

namespace Budget.BLL.Interfaces;
public interface IBudgetService
{
    Task<bool> AddMonthlyBudgetAsync(MonthlyBudgetCreateDTO budget, string userId);
    Task<bool> DeleteMonthlyBudgetAsync(int budgetId, string userId);
    Task<bool> EditMonthlyBudgetAsync(MonthlyBudgetEditDTO budget, string userId);
    Task<List<MonthlyBudgetViewDTO>> GetAllMonthlyBudgetsAsync(string userId, int? year = null, int? month = null);
    Task<MonthlyBudget?> GetMonthlyBudgetByIdAsync(int budgetId, string userId);
    Task<MonthlyBudgetViewDTO?> GetMonthlyBudgetViewAsync(int budgetId, string userId);
    Task<bool> MonthlyBudgetExists(int budgetId, string userId);
    Task<bool> MonthlyBudgetExistsForCategoryAndPeriod(int categoryId, int year, int month, string userId, int? excludeBudgetId = null);
    Task<List<int>> GetAvailableYearsAsync(string userId);
}

