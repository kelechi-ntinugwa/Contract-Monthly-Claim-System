using CMCS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMCS.WebUI.Controllers;

[Authorize(Roles = "HR")]
public class HRController : Controller
{
    private readonly IClaimService _claimService;
    private readonly IReportService _reportService;
    private readonly ISettingService _settingService;

    public HRController(IClaimService claimService, IReportService reportService, ISettingService settingService)
    {
        _claimService = claimService;
        _reportService = reportService;
        _settingService = settingService;
    }

    [HttpGet]
    public async Task<IActionResult> ApprovedClaims()
    {
        var claims = await _claimService.GetApprovedClaimsAsync();
        ViewData["CutoffDay"] = await _settingService.GetCutoffDayAsync();
        return View(claims);
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv()
    {
        var claims = await _claimService.GetApprovedClaimsAsync();
        var csvBytes = await _reportService.ExportClaimsToCsvAsync(claims);
        return File(csvBytes, "text/csv", $"CMCS_Approved_Claims_{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    [HttpGet]
    public async Task<IActionResult> ExportPdf()
    {
        var claims = await _claimService.GetApprovedClaimsAsync();
        var htmlContent = await _reportService.GenerateHtmlReportAsync(claims);
        return Content(htmlContent, "text/html");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCutoff(int cutoffDay)
    {
        await _settingService.SetCutoffDayAsync(cutoffDay);
        TempData["SuccessMessage"] = $"Monthly submission cutoff date successfully updated to the {cutoffDay}th of each month.";
        return RedirectToAction(nameof(ApprovedClaims));
    }
}
