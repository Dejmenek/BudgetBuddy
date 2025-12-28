using Budget.BLL.Interfaces;
using Budget.Models;
using Budget.Shared.Enums;
using Budget.UI.Helpers;
using Budget.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Budget.Controllers;
[Authorize]
public class HomeController : Controller
{
    private readonly ITransactionService _transactionService;
    private readonly ICategoryService _categoryService;

    public HomeController(ITransactionService transactionService, ICategoryService categoryService)
    {
        _transactionService = transactionService;
        _categoryService = categoryService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();

    public async Task<IActionResult> Index(
        int? categoryId,
        string? searchString,
        DateTime? transactionStartDate,
        DateTime? transactionEndDate,
        SortOptions sortOption = SortOptions.DateAsc)
    {
        var userId = GetUserId();

        DateTime? normalizedStartDate = transactionStartDate?.Date;
        DateTime? normalizedEndDate = transactionEndDate?.Date;

        var model = new TransactionsViewModel
        {
            Transactions = await _transactionService.GetAllTransactionsAsync(sortOption, categoryId, searchString, normalizedStartDate, normalizedEndDate, userId),
            TotalIncome = await _transactionService.GetTotalIncomeAsync(userId),
            TotalExpense = await _transactionService.GetTotalExpenseAsync(userId),
            CategoryExpenses = await _transactionService.GetAllCategoriesExpenseAsync(userId),
            MonthlySummary = await _transactionService.GetMonthlySummaryAsync(userId),
            TransactionStartDate = normalizedStartDate,
            TransactionEndDate = normalizedEndDate,
            SearchString = searchString ?? "",
            CategoryId = categoryId,
            Categories = await SelectListHelper.GetCategorySelectListAsync(_categoryService, userId),
            SortOption = sortOption
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
