using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Application.Controllers;

[Authorize]
public class ReviewsController(IReviewService reviewService) : Controller
{
    [HttpPost("products/{productId:long}/reviews"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ulong productId, int rating, string? body)
    {
        if (!ulong.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return RedirectToAction("Login", "Account");

        try
        {
            await reviewService.AddAsync(userId, productId, rating, body);
            TempData["ReviewMessage"] = "Mulțumim pentru recenzie!";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["ReviewError"] = ex.Message;
        }

        return RedirectToAction("Details", "Catalog", new { id = productId }, "reviews");
    }
}
