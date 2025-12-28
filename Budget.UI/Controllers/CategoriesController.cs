using Budget.BLL.Extensions;
using Budget.BLL.Interfaces;
using Budget.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Budget.UI.Controllers;
[Authorize]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var categories = await _categoryService.GetlAllCategoriesAsync(userId);
        return View(categories.ToList());
    }

    public IActionResult Create()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        return PartialView("_CategoryCreateForm", new CategoryCreateDTO());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryCreateDTO categoryCreate)
    {
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _categoryService.AddCategoryAsync(categoryCreate, userId))
            {
                return Json(new { success = true, message = "Category created successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "Error occurred while adding the category." });
            }
        }

        return PartialView("_CategoryCreateForm", categoryCreate);
    }

    public async Task<IActionResult> Edit(int categoryId)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        var category = await _categoryService.GetCategoryByIdAsync(categoryId, userId);

        if (category == null) return Json(new
        {
            success = false,
            message = "Invalid category id"
        });

        return PartialView("_CategoryEditForm", category.ToEditDTO());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryEditDTO categoryEdit)
    {
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _categoryService.EditCategoryAsync(categoryEdit, userId))
            {
                return Json(new { success = true, message = "Category updated successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "Error occurred while updating the category." });
            }
        }

        return PartialView("_CategoryEditForm", categoryEdit);
    }

    public IActionResult Delete()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        return PartialView("_CategoryDeleteForm");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        if (await _categoryService.DeleteCategoryAsync(id, userId))
        {
            return Json(new { success = true, message = "Category deleted successfully!" });
        }

        return Json(new { success = false, message = "Cannot delete category. It is being used by transactions or budgets." });
    }
}
