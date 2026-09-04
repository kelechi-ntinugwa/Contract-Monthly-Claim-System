using CMCS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMCS.WebUI.Controllers;

[Authorize]
public class AIController : Controller
{
    private readonly IAIService _aiService;

    public AIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpGet]
    public IActionResult Chat()
    {
        return View();
    }

    [HttpPost]
    [IgnoreAntiforgeryToken] // For a simple API endpoint via JSON payload
    public async Task<IActionResult> Ask([FromBody] AskRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Question is required.");

        var response = await _aiService.AskAsync(request.Question);

        return Json(new { answer = response });
    }
}

public class AskRequest
{
    public string Question { get; set; } = string.Empty;
}
