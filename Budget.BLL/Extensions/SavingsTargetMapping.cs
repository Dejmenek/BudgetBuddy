using Budget.DAL.Models;
using Budget.Shared.DTOs;

namespace Budget.BLL.Extensions;
public static class SavingsTargetMapping
{
    public static SavingsTargetEditDTO ToEditDTO(this SavingsTarget target)
    {
        return new SavingsTargetEditDTO
        {
            SavingsTargetId = target.SavingsTargetId,
            Name = target.Name,
            Description = target.Description,
            TargetAmount = target.TargetAmount,
            TargetDate = target.TargetDate,
        };
    }

    public static SavingsTarget ToModel(this SavingsTargetCreateDTO target, string userId, int id = 0)
    {
        return new SavingsTarget
        {
            SavingsTargetId = id,
            Name = target.Name,
            Description = target.Description,
            TargetAmount = target.TargetAmount,
            CurrentAmount = 0,
            TargetDate = target.TargetDate,
            UserId = userId
        };
    }
}

