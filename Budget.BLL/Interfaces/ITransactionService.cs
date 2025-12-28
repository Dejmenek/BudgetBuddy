using Budget.DAL.Models;
using Budget.Shared.DTOs;
using Budget.Shared.Enums;

namespace Budget.BLL.Interfaces;
public interface ITransactionService
{
    Task<bool> AddTransactionAsync(TransactionCreateDTO transaction, string userId);
    Task<bool> DeleteTransactionAsync(int transactionId, string userId);
    Task<bool> EditTransactionAsync(TransactionEditDTO transaction, string userId);
    Task<List<TransactionViewDTO>> GetAllTransactionsAsync(SortOptions sortOption, int? categoryId, string? searchString, DateTime? startDate, DateTime? endDate, string userId);
    Task<Transaction?> GetTransacionByIdAsync(int transactionId, string userId);
    Task<decimal> GetTotalExpenseAsync(string userId);
    Task<decimal> GetTotalIncomeAsync(string userId);
    Task<List<CategoryExpenseDTO>> GetAllCategoriesExpenseAsync(string userId);
    Task<List<MonthSummaryDTO>> GetMonthlySummaryAsync(string userId);
}
