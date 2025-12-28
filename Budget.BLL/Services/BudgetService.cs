using Budget.BLL.Extensions;
using Budget.BLL.Interfaces;
using Budget.DAL;
using Budget.DAL.Models;
using Budget.Shared.DTOs;
using Budget.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace Budget.BLL.Services;
public class BudgetService : IBudgetService
{
    private readonly BudgetContext _context;
    private readonly ICategoryService _categoryService;

    public BudgetService(BudgetContext context, ICategoryService categoryService)
    {
        _context = context;
        _categoryService = categoryService;
    }

    public async Task<bool> AddMonthlyBudgetAsync(MonthlyBudgetCreateDTO budget, string userId)
    {
        if (budget.Year < 0)
            return false;

        if (!await _categoryService.CategoryExists(budget.CategoryId, userId))
            return false;

        if (await MonthlyBudgetExistsForCategoryAndPeriod(budget.CategoryId, budget.Year, budget.Month, userId))
            return false;

        await _context.MonthlyBudgets.AddAsync(budget.ToModel(userId));
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteMonthlyBudgetAsync(int budgetId, string userId)
    {
        var budget = await GetMonthlyBudgetByIdAsync(budgetId, userId);

        if (budget == null) return false;

        _context.MonthlyBudgets.Remove(budget);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> EditMonthlyBudgetAsync(MonthlyBudgetEditDTO budgetEdit, string userId)
    {
        if (budgetEdit.Year < 0)
            return false;

        var budget = await GetMonthlyBudgetByIdAsync(budgetEdit.MonthlyBudgetId, userId);

        if (budget == null) return false;

        if (!await _categoryService.CategoryExists(budgetEdit.CategoryId, userId))
            return false;

        if (await MonthlyBudgetExistsForCategoryAndPeriod(budgetEdit.CategoryId, budgetEdit.Year, budgetEdit.Month, userId, budgetEdit.MonthlyBudgetId))
            return false;

        budget.CategoryId = budgetEdit.CategoryId;
        budget.Year = budgetEdit.Year;
        budget.Month = budgetEdit.Month;
        budget.Amount = budgetEdit.Amount;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<MonthlyBudgetViewDTO>> GetAllMonthlyBudgetsAsync(string userId, int? year = null, int? month = null)
    {
        var query = _context.MonthlyBudgets
            .Where(b => b.UserId == userId)
            .Include(b => b.Category)
            .AsQueryable();

        if (year.HasValue)
        {
            query = query.Where(b => b.Year == year.Value);
        }

        if (month.HasValue)
        {
            query = query.Where(b => b.Month == month.Value);
        }

        var budgets = await query
            .OrderBy(b => b.Year)
            .ThenBy(b => b.Month)
            .ThenBy(b => b.Category.Name)
            .ToListAsync();

        if (!budgets.Any())
        {
            return new List<MonthlyBudgetViewDTO>();
        }

        var categoryIds = budgets.Select(b => b.CategoryId).Distinct().ToList();
        var years = budgets.Select(b => b.Year).Distinct().ToList();
        var months = budgets.Select(b => b.Month).Distinct().ToList();
        
        var spentAmounts = await _context.Transactions
            .Where(t => t.UserId == userId
                && t.Type == TransactionType.Expense
                && categoryIds.Contains(t.CategoryId)
                && years.Contains(t.Date.Year)
                && months.Contains(t.Date.Month))
            .GroupBy(t => new { t.CategoryId, Year = t.Date.Year, Month = t.Date.Month })
            .Select(g => new
            {
                g.Key.CategoryId,
                g.Key.Year,
                g.Key.Month,
                TotalAmount = g.Sum(t => t.Amount)
            })
            .ToListAsync();

        var spentAmountDict = spentAmounts.ToDictionary(
            s => new { s.CategoryId, s.Year, s.Month },
            s => s.TotalAmount
        );

        var result = new List<MonthlyBudgetViewDTO>();

        foreach (var budget in budgets)
        {
            var key = new { budget.CategoryId, budget.Year, budget.Month };
            var spentAmount = spentAmountDict.TryGetValue(key, out var amount) ? amount : 0;

            result.Add(budget.ToViewDTO(spentAmount));
        }

        return result;
    }

    public async Task<MonthlyBudget?> GetMonthlyBudgetByIdAsync(int budgetId, string userId)
        => await _context.MonthlyBudgets
        .Where(b => b.MonthlyBudgetId == budgetId && b.UserId == userId)
        .FirstOrDefaultAsync();

    public async Task<MonthlyBudgetViewDTO?> GetMonthlyBudgetViewAsync(int budgetId, string userId)
    {
        var budget = await _context.MonthlyBudgets
            .Where(b => b.MonthlyBudgetId == budgetId && b.UserId == userId)
            .Include(b => b.Category)
            .FirstOrDefaultAsync();

        if (budget == null) return null;

        var spentAmount = await _context.Transactions
            .Where(t => t.UserId == userId
                && t.CategoryId == budget.CategoryId
                && t.Type == TransactionType.Expense
                && t.Date.Year == budget.Year
                && t.Date.Month == budget.Month)
            .SumAsync(t => (decimal?)t.Amount) ?? 0;

        return budget.ToViewDTO(spentAmount);
    }

    public async Task<bool> MonthlyBudgetExists(int budgetId, string userId)
        => await _context.MonthlyBudgets
        .Where(b => b.MonthlyBudgetId == budgetId && b.UserId == userId)
        .AnyAsync();

    public async Task<bool> MonthlyBudgetExistsForCategoryAndPeriod(int categoryId, int year, int month, string userId, int? excludeBudgetId = null)
    {
        var query = _context.MonthlyBudgets
            .Where(b => b.CategoryId == categoryId
                && b.Year == year
                && b.Month == month
                && b.UserId == userId);

        if (excludeBudgetId.HasValue)
        {
            query = query.Where(b => b.MonthlyBudgetId != excludeBudgetId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<List<int>> GetAvailableYearsAsync(string userId)
    {
        return await _context.MonthlyBudgets
            .Where(b => b.UserId == userId)
            .Select(b => b.Year)
            .Distinct()
            .OrderBy(y => y)
            .ToListAsync();
    }
}

