using Budget.BLL.Extensions;
using Budget.BLL.Interfaces;
using Budget.DAL;
using Budget.DAL.Models;
using Budget.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Budget.BLL.Services;
public class CategoryService : ICategoryService
{
    private readonly BudgetContext _context;
    public CategoryService(BudgetContext context)
    {
        _context = context;
    }

    public async Task<bool> AddCategoryAsync(CategoryCreateDTO category, string userId)
    {
        if (await CategoryWithNameExists(category.Name, userId)) return false;

        await _context.Categories.AddAsync(category.ToModel(userId));

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int categoryId, string userId)
    {
        var category = await GetCategoryByIdAsync(categoryId, userId);

        if (category == null) return false;

        var hasTransactions = await _context.Transactions
            .AnyAsync(t => t.CategoryId == categoryId && t.UserId == userId);

        if (hasTransactions)
            return false;

        var hasBudgets = await _context.MonthlyBudgets
            .AnyAsync(b => b.CategoryId == categoryId && b.UserId == userId);

        if (hasBudgets)
            return false;

        _context.Categories.Remove(category);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> EditCategoryAsync(CategoryEditDTO categoryEdit, string userId)
    {
        var category = await GetCategoryByIdAsync(categoryEdit.CategoryId, userId);

        if (category == null) return false;

        category.Name = categoryEdit.Name;
        category.Description = categoryEdit.Description;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Category?> GetCategoryByIdAsync(int categoryId, string userId) 
        => await _context.Categories
        .Where(c => c.CategoryId == categoryId && c.UserId == userId)
        .FirstOrDefaultAsync();

    public async Task<List<CategoryViewDTO>> GetlAllCategoriesAsync(string userId)
    {
        return await _context.Categories
            .Where(c => c.UserId == userId)
            .SelectAsViewDTO()
            .ToListAsync();
    }

    public async Task<bool> CategoryExists(int categoryId, string userId)
        => await _context.Categories
        .Where(c => c.CategoryId == categoryId && c.UserId == userId)
        .AnyAsync();

    public async Task<bool> CategoryWithNameExists(string name, string userId)
        => await _context.Categories
        .Where(c => c.Name == name && c.UserId == userId)
        .AnyAsync();
}
