using CMCS.Application.Interfaces;
using CMCS.Application.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CMCS.Domain.Entities;

namespace CMCS.WebUI.Controllers;

[Authorize(Roles = "Lecturer")]
public class ClaimsController : Controller
{
    private readonly IClaimService _claimService;
    private readonly IDocumentService _documentService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;
    private readonly ISettingService _settingService;

    public ClaimsController(IClaimService claimService, IDocumentService documentService, UserManager<ApplicationUser> userManager, IWebHostEnvironment env, ISettingService settingService)
    {
        _claimService = claimService;
        _documentService = documentService;
        _userManager = userManager;
        _env = env;
        _settingService = settingService;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["CutoffDay"] = await _settingService.GetCutoffDayAsync();
        ViewData["IsWindowOpen"] = await _settingService.IsSubmissionWindowOpenAsync();
        return View(new CreateClaimViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateClaimViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        // Handle file upload
        string filePath = await _documentService.UploadFileAsync(model.File, _env.WebRootPath);

        // Create the claim via service
        // Business logic and calculated TotalAmount handled in Service/Domain layer.
        var claim = await _claimService.CreateClaimAsync(user.Id, model.HoursWorked, model.HourlyRate, model.Notes);

        TempData["SuccessMessage"] = "Claim submitted successfully!";
        return RedirectToAction(nameof(MyClaims));
    }

    [HttpGet]
    public async Task<IActionResult> MyClaims()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var pending = await _claimService.GetPendingClaimsAsync();
        var approved = await _claimService.GetApprovedClaimsAsync();
        
        // Filter claims by current user manually since we lack GetUserClaimsAsync
        var myClaims = pending.Concat(approved).Where(c => c.LecturerId == user.Id).ToList();

        return View(myClaims);
    }
}
