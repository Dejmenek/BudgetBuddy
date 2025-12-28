using Budget.DAL.Models;
using Budget.Shared.DTOs;

namespace Budget.BLL.Interfaces;
public interface ISavingsTargetService
{
    Task<bool> AddSavingsTargetAsync(SavingsTargetCreateDTO target, string userId);
    Task<bool> DeleteSavingsTargetAsync(int targetId, string userId);
    Task<bool> EditSavingsTargetAsync(SavingsTargetEditDTO target, string userId);
    Task<List<SavingsTargetViewDTO>> GetAllSavingsTargetsAsync(string userId);
    Task<SavingsTarget?> GetSavingsTargetByIdAsync(int targetId, string userId);
    Task<SavingsTargetViewDTO?> GetSavingsTargetViewAsync(int targetId, string userId);
    Task<bool> SavingsTargetExists(int targetId, string userId);
    Task<bool> AddAmountToSavingsTargetAsync(int targetId, decimal amount, string userId);
}

