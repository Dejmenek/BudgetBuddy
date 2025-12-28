using Budget.BLL.Extensions;
using Budget.BLL.Interfaces;
using Budget.Shared.DTOs;
using Budget.UI.Helpers;
using Budget.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Budget.UI.Controllers;
[Authorize]
public class TransactionsController : Controller
{
    private readonly ITransactionService _transactionService;
    private readonly ICategoryService _categoryService;
    public TransactionsController(ITransactionService transactionService, ICategoryService categoryService)
    {
        _transactionService = transactionService;
        _categoryService = categoryService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();

    public async Task<IActionResult> Create()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        List<SelectListItem> options = await SelectListHelper.GetCategorySelectListAsync(_categoryService, userId);

        var model = new TransactionCreateViewModel
        {
            Transaction = new TransactionCreateDTO
            {
                Date = DateTime.Now
            },
            Categories = options
        };

        return PartialView("_TransactionCreateForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionCreateViewModel model)
    {
        ModelState.Remove("Categories");
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _transactionService.AddTransactionAsync(model.Transaction, userId))
            {
                return Json(new { success = true, message = "Transaction created successfully!" });
            }

            return Json(new { success = false, message = "Error occurred while adding the transaction." });
        }

        var userIdForCategories = GetUserId();
        List<SelectListItem> options = await SelectListHelper.GetCategorySelectListAsync(_categoryService, userIdForCategories);
        model.Categories = options;
        return PartialView("_TransactionCreateForm", model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        var transaction = await _transactionService.GetTransacionByIdAsync(id, userId);

        if (transaction == null) return Json(new { success = false });

        List<SelectListItem> options = await SelectListHelper.GetCategorySelectListAsync(_categoryService, userId);

        var model = new TransactionEditViewModel
        {
            Transaction = transaction.ToEditDTO(),
            Categories = options
        };

        return PartialView("_TransactionEditForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TransactionEditViewModel model)
    {
        ModelState.Remove("Categories");
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _transactionService.EditTransactionAsync(model.Transaction, userId))
            {
                return Json(new { success = true, message = "Tranasction edited successfully!" });
            }

            return Json(new { success = false, message = "Error occured while editing the transaction." });
        }

        var userIdForCategories = GetUserId();
        List<SelectListItem> options = await SelectListHelper.GetCategorySelectListAsync(_categoryService, userIdForCategories);
        model.Categories = options;
        return PartialView("_TransactionEditForm", model);
    }

    public IActionResult Delete()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        return PartialView("_TransactionDeleteForm");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        if (await _transactionService.DeleteTransactionAsync(id, userId))
        {
            return Json(new { success = true, message = "Transaction deleted successfully!" });
        }

        return Json(new { success = false, message = "Error occurred while deleting the transaction." });
    }
}
