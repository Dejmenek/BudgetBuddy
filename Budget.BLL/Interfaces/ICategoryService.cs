using Budget.DAL.Models;
using Budget.Shared.DTOs;

namespace Budget.BLL.Interfaces;
public interface ICategoryService
{
    Task<bool> AddCategoryAsync(CategoryCreateDTO category, string userId);
    Task<bool> DeleteCategoryAsync(int categoryId, string userId);
    Task<bool> EditCategoryAsync(CategoryEditDTO category, string userId);
    Task<List<CategoryViewDTO>> GetlAllCategoriesAsync(string userId);
    Task<Category?> GetCategoryByIdAsync(int categoryId, string userId);
    Task<bool> CategoryExists(int categoryId, string userId);
    Task<bool> CategoryWithNameExists(string name, string userId);
}
