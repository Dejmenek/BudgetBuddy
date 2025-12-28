using Budget.BLL.Extensions;
using Budget.BLL.Interfaces;
using Budget.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Budget.UI.Controllers;
[Authorize]
public class SavingsTargetsController : Controller
{
    private readonly ISavingsTargetService _savingsTargetService;

    public SavingsTargetsController(ISavingsTargetService savingsTargetService)
    {
        _savingsTargetService = savingsTargetService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var targets = await _savingsTargetService.GetAllSavingsTargetsAsync(userId);
        return View(targets);
    }

    public IActionResult Create()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        return PartialView("_SavingsTargetCreateForm", new SavingsTargetCreateDTO());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SavingsTargetCreateDTO targetCreate)
    {
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _savingsTargetService.AddSavingsTargetAsync(targetCreate, userId))
            {
                return Json(new { success = true, message = "Savings target created successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "Error occurred while adding the savings target." });
            }
        }

        return PartialView("_SavingsTargetCreateForm", targetCreate);
    }

    public async Task<IActionResult> Edit(int targetId)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        var target = await _savingsTargetService.GetSavingsTargetByIdAsync(targetId, userId);

        if (target == null) return Json(new
        {
            success = false,
            message = "Invalid savings target id"
        });

        var editDTO = target.ToEditDTO();

        return PartialView("_SavingsTargetEditForm", editDTO);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SavingsTargetEditDTO targetEdit)
    {
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _savingsTargetService.EditSavingsTargetAsync(targetEdit, userId))
            {
                return Json(new { success = true, message = "Savings target updated successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "Error occurred while updating the savings target." });
            }
        }

        return PartialView("_SavingsTargetEditForm", targetEdit);
    }

    public IActionResult Delete()
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        return PartialView("_SavingsTargetDeleteForm");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = GetUserId();
        if (await _savingsTargetService.DeleteSavingsTargetAsync(id, userId))
        {
            return Json(new { success = true, message = "Savings target deleted successfully!" });
        }

        return Json(new { success = false, message = "Error occurred while deleting the savings target." });
    }

    public IActionResult AddAmount(int targetId)
    {
        if (!Request.Headers.XRequestedWith.Equals("XMLHttpRequest"))
        {
            return RedirectToAction("Index", "Home");
        }

        return PartialView("_SavingsTargetAddAmountForm", new SavingsTargetAddAmountDTO { SavingsTargetId = targetId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAmount(SavingsTargetAddAmountDTO addAmountDTO)
    {
        if (ModelState.IsValid)
        {
            var userId = GetUserId();
            if (await _savingsTargetService.AddAmountToSavingsTargetAsync(addAmountDTO.SavingsTargetId, addAmountDTO.Amount, userId))
            {
                return Json(new { success = true, message = "Amount added successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "Error occurred while adding the amount." });
            }
        }

        return PartialView("_SavingsTargetAddAmountForm", addAmountDTO);
    }
}

