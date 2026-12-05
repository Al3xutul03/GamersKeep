using BusinessLogic.Models.Review;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Application.Controllers;

[Authorize]
public class ReviewsController(IReviewService reviewService) : Controller
{
    [HttpPost("products/{productId:long}/reviews"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(
        ulong productId,
        [FromForm] int rating,
        [FromForm] string? body = null,
        [FromForm] string? returnUrl = null)
    {
        if (!TryGetUserId(out var userId))
        {
            return RedirectToAction("Login", "Account");
        }

        try
        {
            await reviewService.CreateOrUpdateAsync(new ReviewUpsertModel(userId, productId, rating, body));
            TempData["ReviewSuccess"] = "Recenzia ta a fost salvată.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["ReviewError"] = ex.Message;
        }

        return RedirectAfterReviewAction(productId, returnUrl);
    }

    [HttpPost("products/{productId:long}/reviews/delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        ulong productId,
        [FromForm] string? returnUrl = null)
    {
        if (!TryGetUserId(out var userId))
        {
            return RedirectToAction("Login", "Account");
        }

        try
        {
            var deleted = await reviewService.DeleteOwnReviewAsync(userId, productId);
            if (deleted)
            {
                TempData["ReviewSuccess"] = "Recenzia ta a fost ștearsă.";
            }
            else
            {
                TempData["ReviewError"] = "Nu ai o recenzie pentru acest produs.";
            }
        }
        catch (InvalidOperationException ex)
        {
            TempData["ReviewError"] = ex.Message;
        }

        return RedirectAfterReviewAction(productId, returnUrl);
    }

    private IActionResult RedirectAfterReviewAction(ulong productId, string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Details", "Catalog", new { id = productId }, "reviews");
    }

    private bool TryGetUserId(out ulong userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return ulong.TryParse(claim, out userId);
    }
}
