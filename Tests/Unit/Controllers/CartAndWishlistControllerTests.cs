using Application.Controllers;
using BusinessLogic.Exceptions;
using BusinessLogic.Models.Product;
using BusinessLogic.Models.Review;
using BusinessLogic.Models.Wishlist;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Repository.Enums.Types;
using System.Reflection;
using System.Security.Claims;

namespace Tests.Unit.Controllers;

[TestClass]
[TestCategory("Unit")]
public class CartAndWishlistControllerTests
{
    [TestMethod]
    public void CartAndWishlistControllers_RequireAuthorize_AndProtectPostActionsWithAntiForgery()
    {
        foreach (var controllerType in new[] { typeof(CartController), typeof(WishlistController) })
        {
            Assert.IsNotNull(controllerType.GetCustomAttribute<AuthorizeAttribute>(), $"{controllerType.Name} missing [Authorize].");

            var postMethods = controllerType
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttribute<HttpPostAttribute>() != null)
                .ToList();

            Assert.IsNotEmpty(postMethods);
            foreach (var method in postMethods)
            {
                Assert.IsNotNull(
                    method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>(),
                    $"{controllerType.Name}.{method.Name} is missing [ValidateAntiForgeryToken].");
            }
        }
    }

    [TestMethod]
    public async Task CartController_AddToCart_ClampsZeroOrNegativeQuantityToOne()
    {
        var cartService = Substitute.For<ICartService>();
        var productService = Substitute.For<IProductService>();
        productService.GetByIdAsync(10ul)
            .Returns(new ProductReadModel(10, "Catan", AgeRatingType.SevenPlus, "Desc", 100m, 5, DateTime.UtcNow, DateTime.UtcNow, [], [], []));

        var controller = CreateCartController(cartService, productService, userId: 7);

        var result = await controller.AddToCart(10ul, quantity: -3) as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("Index", result!.ActionName);
        await cartService.Received(1).AddOrUpdateItemAsync(7ul, 10ul, 1u);
    }

    [TestMethod]
    public async Task CartController_AddToCart_MissingProduct_ReturnsNotFound()
    {
        var cartService = Substitute.For<ICartService>();
        var productService = Substitute.For<IProductService>();
        productService.GetByIdAsync(999ul).Returns((ProductReadModel?)null);

        var controller = CreateCartController(cartService, productService, userId: 7);

        var result = await controller.AddToCart(999ul, quantity: 1);

        Assert.IsInstanceOfType<NotFoundResult>(result);
    }

    [TestMethod]
    public async Task WishlistController_Index_LoadsRatingsIntoViewData()
    {
        var wishlistService = Substitute.For<IWishlistService>();
        var reviewService = Substitute.For<IReviewService>();
        wishlistService.GetUserWishlistAsync(7ul)
            .Returns([new WishlistItemDto(10ul, "Catan", 189.99m, 5u, "", DateTime.UtcNow)]);
        var expectedRatings = new Dictionary<ulong, RatingSummaryDto> { [10ul] = new(4.5, 2) };
        reviewService.GetSummariesAsync(Arg.Any<IEnumerable<ulong>>()).Returns(expectedRatings);

        var controller = CreateWishlistController(wishlistService, reviewService, userId: 7);

        var result = await controller.Index() as ViewResult;

        Assert.IsNotNull(result);
        Assert.AreSame(expectedRatings, controller.ViewData["Ratings"]);
    }

    [TestMethod]
    public async Task WishlistController_MoveToCart_OutOfStock_SetsWishlistErrorAndRedirects()
    {
        var wishlistService = Substitute.For<IWishlistService>();
        wishlistService.MoveToCartAsync(7ul, 10ul)
            .ThrowsAsync(new InsufficientStockException(10ul, 1u, 0u, "Catan"));

        var controller = CreateWishlistController(wishlistService, Substitute.For<IReviewService>(), userId: 7);

        var result = await controller.MoveToCart(10ul) as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(nameof(WishlistController.Index), result!.ActionName);
        Assert.IsNotNull(controller.TempData["WishlistError"]);
    }

    private static CartController CreateCartController(ICartService cartService, IProductService productService, ulong userId)
    {
        var httpContext = CreateAuthContext(userId);
        return new CartController(cartService, productService)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>())
        };
    }

    private static WishlistController CreateWishlistController(IWishlistService wishlistService, IReviewService reviewService, ulong userId)
    {
        var httpContext = CreateAuthContext(userId);
        return new WishlistController(wishlistService, reviewService)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>())
        };
    }

    private static DefaultHttpContext CreateAuthContext(ulong userId) => new()
    {
        User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme))
    };
}
