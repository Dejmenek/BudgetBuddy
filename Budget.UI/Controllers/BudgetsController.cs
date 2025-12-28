using Budget.BLL.Extensions;
using Budget.BLL.Interfaces;
using Budget.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Budget.UI.Controllers;
[Authorize]
public class BudgetsController : Controller
{
    private readonly IBudgetService _budgetService;
    private readonly ICategoryService _categoryService;

    public BudgetsController(IBudgetService budgetService, ICategoryService categoryService)
    {
        _budgetService = budgetService;
        _categoryService = categoryService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();

    public async Task<IActionResult> Index(int? year, int? month)
    {
        var userId = GetUserId();
        var currentYear = year ?? DateTime.Now.Year;
        var currentMonth = month ?? DateTime.Now.Month;
        
        var budgets = await _budgetService.GetAllMonthlyBudgetsAsync(userId, currentYear, currentMonth);
        var availableYears = await _budgetService.GetAvailableYearsAsync(userId);

        if (!availableYears.Contains(currentYear))
        {
            availableYears.Add(currentYear);
            availableYears = availableYears.OrderBy(y => y).ToList();
        }

        ViewBag.Year = currentYear;
        ViewBag.Month = currentMonth;
        ViewBag.MonthName = new DateTime(currentYear, currentMonth, 1).ToString("MMMM yyyy");
        ViewBag.AvailableYears = availableYears;

        return View(budgets);
    }

    public async Task<IActionResult> Create()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        var categories = await _categoryService.GetlAllCategoriesAsync(userId);
        ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");

        var model = new MonthlyBudgetCreateDTO
        {
            Year = DateTime.Now.Year,
            Month = DateTime.Now.Month
        };

        return PartialView("_BudgetCreateForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MonthlyBudgetCreateDTO budgetCreate)
    {
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _budgetService.AddMonthlyBudgetAsync(budgetCreate, userId))
            {
                return Json(new { success = true, message = "Monthly budget created successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "Error occurred while adding the budget. A budget may already exist for this category and period." });
            }
        }

        var categories = await _categoryService.GetlAllCategoriesAsync(GetUserId());
        ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");

        return PartialView("_BudgetCreateForm", budgetCreate);
    }

    public async Task<IActionResult> Edit(int budgetId)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        var budget = await _budgetService.GetMonthlyBudgetByIdAsync(budgetId, userId);

        if (budget == null) return Json(new
        {
            success = false,
            message = "Invalid budget id"
        });

        var categories = await _categoryService.GetlAllCategoriesAsync(userId);
        ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");

        return PartialView("_BudgetEditForm", budget.ToEditDTO());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MonthlyBudgetEditDTO budgetEdit)
    {
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _budgetService.EditMonthlyBudgetAsync(budgetEdit, userId))
            {
                return Json(new { success = true, message = "Monthly budget updated successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "Error occurred while updating the budget. A budget may already exist for this category and period." });
            }
        }

        var categories = await _categoryService.GetlAllCategoriesAsync(GetUserId());
        ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");

        return PartialView("_BudgetEditForm", budgetEdit);
    }

    public IActionResult Delete()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        return PartialView("_BudgetDeleteForm");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        if (await _budgetService.DeleteMonthlyBudgetAsync(id, userId))
        {
            return Json(new { success = true, message = "Monthly budget deleted successfully!" });
        }

        return Json(new { success = false, message = "Error occurred while deleting the budget." });
    }
}

