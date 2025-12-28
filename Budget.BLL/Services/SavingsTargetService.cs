using Budget.BLL.Extensions;
using Budget.BLL.Interfaces;
using Budget.DAL;
using Budget.DAL.Models;
using Budget.Shared.DTOs;
using Budget.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace Budget.BLL.Services;
public class SavingsTargetService : ISavingsTargetService
{
    private readonly BudgetContext _context;

    public SavingsTargetService(BudgetContext context)
    {
        _context = context;
    }

    public async Task<bool> AddSavingsTargetAsync(SavingsTargetCreateDTO target, string userId)
    {
        await _context.SavingsTargets.AddAsync(target.ToModel(userId));
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteSavingsTargetAsync(int targetId, string userId)
    {
        var target = await GetSavingsTargetByIdAsync(targetId, userId);

        if (target == null) return false;

        _context.SavingsTargets.Remove(target);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> EditSavingsTargetAsync(SavingsTargetEditDTO targetEdit, string userId)
    {
        var target = await GetSavingsTargetByIdAsync(targetEdit.SavingsTargetId, userId);

        if (target == null) return false;

        target.Name = targetEdit.Name;
        target.Description = targetEdit.Description;
        target.TargetAmount = targetEdit.TargetAmount;
        target.TargetDate = targetEdit.TargetDate;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<SavingsTargetViewDTO>> GetAllSavingsTargetsAsync(string userId)
    {
        var targets = await _context.SavingsTargets
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.TargetDate ?? DateTime.MaxValue)
            .ThenBy(t => t.Name)
            .ToListAsync();

        var result = new List<SavingsTargetViewDTO>();

        foreach (var target in targets)
        {
            var currentAmount = target.CurrentAmount;
            var remainingAmount = Math.Max(0, target.TargetAmount - currentAmount);
            var progressPercentage = target.TargetAmount > 0 
                ? Math.Min(100, (currentAmount / target.TargetAmount) * 100) 
                : 0;
            var isCompleted = currentAmount >= target.TargetAmount;

            result.Add(new SavingsTargetViewDTO
            {
                SavingsTargetId = target.SavingsTargetId,
                Name = target.Name,
                Description = target.Description,
                TargetAmount = target.TargetAmount,
                TargetDate = target.TargetDate,
                CurrentAmount = currentAmount,
                RemainingAmount = remainingAmount,
                ProgressPercentage = progressPercentage,
                IsCompleted = isCompleted
            });
        }

        return result;
    }

    public async Task<SavingsTarget?> GetSavingsTargetByIdAsync(int targetId, string userId)
        => await _context.SavingsTargets
        .Where(t => t.SavingsTargetId == targetId && t.UserId == userId)
        .FirstOrDefaultAsync();

    public async Task<SavingsTargetViewDTO?> GetSavingsTargetViewAsync(int targetId, string userId)
    {
        var target = await GetSavingsTargetByIdAsync(targetId, userId);

        if (target == null) return null;

        var currentAmount = target.CurrentAmount;
        var remainingAmount = Math.Max(0, target.TargetAmount - currentAmount);
        var progressPercentage = target.TargetAmount > 0 
            ? Math.Min(100, (currentAmount / target.TargetAmount) * 100) 
            : 0;
        var isCompleted = currentAmount >= target.TargetAmount;

        return new SavingsTargetViewDTO
        {
            SavingsTargetId = target.SavingsTargetId,
            Name = target.Name,
            Description = target.Description,
            TargetAmount = target.TargetAmount,
            TargetDate = target.TargetDate,
            CurrentAmount = currentAmount,
            RemainingAmount = remainingAmount,
            ProgressPercentage = progressPercentage,
            IsCompleted = isCompleted
        };
    }

    public async Task<bool> AddAmountToSavingsTargetAsync(int targetId, decimal amount, string userId)
    {
        var target = await GetSavingsTargetByIdAsync(targetId, userId);

        if (target == null) return false;

        target.CurrentAmount += amount;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> SavingsTargetExists(int targetId, string userId)
        => await _context.SavingsTargets
        .Where(t => t.SavingsTargetId == targetId && t.UserId == userId)
        .AnyAsync();
}

