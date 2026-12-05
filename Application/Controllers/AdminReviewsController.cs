using Application.Security;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[Authorize(Policy = AdminAuthorizationPolicies.AdminOnly)]
[Route("admin/reviews")]
public class AdminReviewsController(IReviewService reviewService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index() =>
        View("~/Views/Admin/Reviews.cshtml", await reviewService.GetAllForAdminAsync());

    [HttpPost("{id:long}/visibility"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Visibility(ulong id)
    {
        if (!await reviewService.ToggleVisibilityAsync(id))
            return NotFound();

        TempData["AdminSuccess"] = "Vizibilitatea recenziei a fost schimbată.";
        return RedirectToAction(nameof(Index));
    }
}
