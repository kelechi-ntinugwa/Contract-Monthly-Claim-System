using CMCS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMCS.WebUI.Controllers;

[Authorize(Roles = "Coordinator,Manager")]
public class AdminController : Controller
{
    private readonly IClaimService _claimService;
    private readonly IAIService _aiService; // Prepare for AI usage

    public AdminController(IClaimService claimService, IAIService aiService)
    {
        _claimService = claimService;
        _aiService = aiService;
    }

    [HttpGet]
    public async Task<IActionResult> PendingClaims()
    {
        var pendingClaims = await _claimService.GetPendingClaimsAsync();
        return View(pendingClaims);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, [FromForm] int? claimId)
    {
        int targetId = id != 0 ? id : (claimId ?? 0);
        try
        {
            await _claimService.ApproveClaimAsync(targetId);
            TempData["SuccessMessage"] = $"Claim #{targetId} approved successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Failed to approve claim: {ex.Message}";
        }
        return RedirectToAction(nameof(PendingClaims));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, [FromForm] int? claimId)
    {
        int targetId = id != 0 ? id : (claimId ?? 0);
        try
        {
            await _claimService.RejectClaimAsync(targetId);
            TempData["SuccessMessage"] = $"Claim #{targetId} rejected.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Failed to reject claim: {ex.Message}";
        }
        return RedirectToAction(nameof(PendingClaims));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkApprove(List<int> claimIds)
    {
        if (claimIds == null || !claimIds.Any())
        {
            TempData["ErrorMessage"] = "No claims selected for bulk approval.";
            return RedirectToAction(nameof(PendingClaims));
        }

        await _claimService.BulkApproveAsync(claimIds);
        TempData["SuccessMessage"] = $"Successfully approved {claimIds.Count} selected claims.";
        return RedirectToAction(nameof(PendingClaims));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkReject(List<int> claimIds)
    {
        if (claimIds == null || !claimIds.Any())
        {
            TempData["ErrorMessage"] = "No claims selected for bulk rejection.";
            return RedirectToAction(nameof(PendingClaims));
        }

        await _claimService.BulkRejectAsync(claimIds);
        TempData["SuccessMessage"] = $"Successfully rejected {claimIds.Count} selected claims.";
        return RedirectToAction(nameof(PendingClaims));
    }
}
