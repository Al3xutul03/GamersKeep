using BusinessLogic.Exceptions;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Application.Controllers;

[Authorize]
public class WishlistController(IWishlistService wishlistService, IReviewService reviewService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!TryGetUserId(out var userId))
            return RedirectToAction("Login", "Account");

        var items = await wishlistService.GetUserWishlistAsync(userId);
        ViewData["Ratings"] = await reviewService.GetSummariesAsync(items.Select(i => i.ProductId));
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(ulong productId, string? returnUrl)
    {
        if (!TryGetUserId(out var userId))
            return RedirectToAction("Login", "Account");

        try
        {
            await wishlistService.ToggleAsync(userId, productId);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveToCart(ulong productId)
    {
        if (!TryGetUserId(out var userId))
            return RedirectToAction("Login", "Account");

        try
        {
            await wishlistService.MoveToCartAsync(userId, productId);
            TempData["WishlistMessage"] = "Produsul a fost mutat în coș.";
        }
        catch (InsufficientStockException)
        {
            TempData["WishlistError"] = "Stoc insuficient. Produsul a rămas în wishlist.";
        }
        catch (KeyNotFoundException)
        {
            TempData["WishlistError"] = "Produsul nu mai este disponibil.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TryGetUserId(out ulong userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return ulong.TryParse(claim, out userId);
    }
}