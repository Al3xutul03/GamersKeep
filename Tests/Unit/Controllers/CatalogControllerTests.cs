using Application.Controllers;
using Application.Models;
using BusinessLogic.Models;
using BusinessLogic.Models.Category;
using BusinessLogic.Models.Product;
using BusinessLogic.Models.Review;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using Repository.Enums.Types;
using System.Security.Claims;

namespace Tests.Unit.Controllers;

[TestClass]
[TestCategory("Unit")]
public class CatalogControllerTests
{
    [TestMethod]
    public async Task Index_CategorySlug_ResolvesCategoryIdAndLoadsRatingsAndWishlist()
    {
        var productService = Substitute.For<IProductService>();
        var wishlistService = Substitute.For<IWishlistService>();
        var categoryService = Substitute.For<ICategoryService>();
        var reviewService = Substitute.For<IReviewService>();

        categoryService.GetAllActiveAsync()
            .Returns([new CategoryDto(5ul, "Strategy", "strategy", "Strategy games", 3)]);

        var listing = new ProductListingModel(10ul, "Catan", AgeRatingType.SevenPlus, "Desc", 189.99m, 4u, [5ul], ["Strategy"], "");
        productService.GetNoPages(12ul, Arg.Is<SearchFilterModel>(f => f.CategoryId == 5ul)).Returns(1ul);
        productService.GetProductListingsAsync(1ul, 12ul, Arg.Is<SearchFilterModel>(f => f.CategoryId == 5ul))
            .Returns([listing]);

        wishlistService.GetProductIdsAsync(7ul).Returns(new HashSet<ulong> { 10ul });
        var ratings = new Dictionary<ulong, RatingSummaryDto> { [10ul] = new(4.5, 2) };
        reviewService.GetSummariesAsync(Arg.Any<IEnumerable<ulong>>()).Returns(ratings);

        var controller = CreateController(productService, wishlistService, categoryService, reviewService, userId: 7);

        var result = await controller.Index(new SearchFilterModel(CategorySlug: "strategy")) as ViewResult;

        Assert.IsNotNull(result);
        var vm = result!.Model as CatalogViewModel;
        Assert.IsNotNull(vm);
        Assert.AreEqual(5ul, vm!.Filter.CategoryId);
        Assert.HasCount(1, vm.Products);
        Assert.AreSame(ratings, controller.ViewData["Ratings"]);
        Assert.Contains(10ul, (HashSet<ulong>)controller.ViewData["WishlistIds"]!);
    }

    [TestMethod]
    public async Task Details_MissingProduct_ReturnsNotFound()
    {
        var productService = Substitute.For<IProductService>();
        productService.GetByIdAsync(999ul).Returns((ProductReadModel?)null);

        var controller = CreateController(
            productService,
            Substitute.For<IWishlistService>(),
            Substitute.For<ICategoryService>(),
            Substitute.For<IReviewService>());

        var result = await controller.Details(999ul);

        Assert.IsInstanceOfType<NotFoundResult>(result);
    }

    [TestMethod]
    public async Task Details_PopulatesVariantsRecommendationsAndReviewSummary()
    {
        var productService = Substitute.For<IProductService>();
        var wishlistService = Substitute.For<IWishlistService>();
        var categoryService = Substitute.For<ICategoryService>();
        var reviewService = Substitute.For<IReviewService>();

        var mainProduct = new ProductReadModel(
            10ul, "Zaruri – Roșu", AgeRatingType.SevenPlus, "Set zaruri", 45m, 5u,
            DateTime.UtcNow, DateTime.UtcNow, [14ul], ["Accessory"], ["/img/red.jpg"], 4.5, 2);

        productService.GetByIdAsync(10ul).Returns(mainProduct);
        productService.GetProductListingsAsync(1ul, 50ul, Arg.Any<SearchFilterModel>())
            .Returns([
                new ProductListingModel(10ul, "Zaruri – Roșu", AgeRatingType.SevenPlus, "Set", 45m, 5u, [], [], "/img/red.jpg"),
                new ProductListingModel(11ul, "Zaruri – Albastru", AgeRatingType.SevenPlus, "Set", 45m, 0u, [], [], "/img/blue.jpg")
            ]);

        var recommendations = new List<ProductListingModel>
        {
            new(20ul, "Playmat", AgeRatingType.SevenPlus, "Mat", 90m, 3u, [], [], "")
        };
        productService.GetRecommendationsAsync(10ul).Returns(recommendations);

        var review = new ReviewDto(1ul, 10ul, 7ul, "Alex", 5, "Super", DateTime.UtcNow, DateTime.UtcNow);
        reviewService.GetProductReviewsSummaryAsync(10ul, 7ul)
            .Returns(new ProductReviewsSummaryDto(4.5, 2, [review], true, review, false));
        reviewService.GetSummariesAsync(Arg.Any<IEnumerable<ulong>>())
            .Returns(new Dictionary<ulong, RatingSummaryDto> { [10ul] = new(4.5, 2) });
        wishlistService.GetProductIdsAsync(7ul).Returns(new HashSet<ulong>());

        var controller = CreateController(productService, wishlistService, categoryService, reviewService, userId: 7);

        var result = await controller.Details(10ul) as ViewResult;

        Assert.IsNotNull(result);
        var vm = result!.Model as ProductDetailsViewModel;
        Assert.IsNotNull(vm);
        Assert.HasCount(2, vm!.Variants);
        Assert.IsTrue(vm.CanUserReview);
        Assert.IsFalse(vm.IsCurrentUserReviewHidden);
        Assert.AreEqual(review.Id, vm.CurrentUserReview?.Id);
        Assert.HasCount(1, vm.Reviews);
        Assert.AreSame(recommendations, controller.ViewData["Recommendations"]);
    }

    private static CatalogController CreateController(
        IProductService productService,
        IWishlistService wishlistService,
        ICategoryService categoryService,
        IReviewService reviewService,
        ulong? userId = null)
    {
        var httpContext = new DefaultHttpContext();
        if (userId.HasValue)
        {
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString())],
                CookieAuthenticationDefaults.AuthenticationScheme));
        }

        return new CatalogController(productService, wishlistService, categoryService, reviewService)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }
}
