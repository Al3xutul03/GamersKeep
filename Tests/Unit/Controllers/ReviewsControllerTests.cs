using Application.Controllers;
using BusinessLogic.Models.Review;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System.Reflection;
using System.Security.Claims;

namespace Tests.Unit.Controllers;

[TestClass]
[TestCategory("Unit")]
public class ReviewsControllerTests
{
    [TestMethod]
    public void ReviewsController_RequiresAuthorize_AndProtectsAllPostActionsWithAntiForgery()
    {
        var controllerType = typeof(ReviewsController);
        var authorizeAttr = controllerType.GetCustomAttribute<AuthorizeAttribute>();
        Assert.IsNotNull(authorizeAttr);

        var postMethods = controllerType
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttribute<HttpPostAttribute>() != null)
            .ToList();

        Assert.IsNotEmpty(postMethods);
        foreach (var method in postMethods)
        {
            var antiForgery = method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>();
            Assert.IsNotNull(antiForgery, $"POST action '{method.Name}' is missing [ValidateAntiForgeryToken].");
        }
    }

    [TestMethod]
    public async Task Submit_ValidBuyer_CallsServiceSetsSuccessFlashAndRedirectsToDetails()
    {
        var reviewService = Substitute.For<IReviewService>();
        reviewService.CreateOrUpdateAsync(Arg.Any<ReviewUpsertModel>())
            .Returns(new ReviewDto(1, 10, 7, "Alex", 5, "Awesome", DateTime.UtcNow, DateTime.UtcNow));

        var controller = CreateController(reviewService, userId: 7);

        var result = await controller.Submit(10ul, 5, "Awesome") as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("Details", result!.ActionName);
        Assert.AreEqual("Catalog", result.ControllerName);
        Assert.IsNotNull(controller.TempData["ReviewSuccess"]);
        await reviewService.Received(1).CreateOrUpdateAsync(Arg.Is<ReviewUpsertModel>(m =>
            m.UserId == 7 && m.ProductId == 10 && m.Rating == 5 && m.Body == "Awesome"));
    }

    [TestMethod]
    public async Task Submit_NotDeliveredBuyer_SetsErrorFlashAndRedirectsToDetails()
    {
        var reviewService = Substitute.For<IReviewService>();
        reviewService.CreateOrUpdateAsync(Arg.Any<ReviewUpsertModel>())
            .ThrowsAsync(new InvalidOperationException("Comanda nu a fost livrată."));

        var controller = CreateController(reviewService, userId: 7);

        var result = await controller.Submit(10ul, 5, "Premature") as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("Details", result!.ActionName);
        Assert.AreEqual("Comanda nu a fost livrată.", controller.TempData["ReviewError"]);
    }

    [TestMethod]
    public async Task Submit_MissingProduct_ReturnsNotFound()
    {
        var reviewService = Substitute.For<IReviewService>();
        reviewService.CreateOrUpdateAsync(Arg.Any<ReviewUpsertModel>())
            .ThrowsAsync(new KeyNotFoundException("Not found"));

        var controller = CreateController(reviewService, userId: 7);

        var result = await controller.Submit(999ul, 5, null);

        Assert.IsInstanceOfType<NotFoundResult>(result);
    }

    [TestMethod]
    public async Task Delete_OwnReview_CallsServiceSetsSuccessFlashAndRedirects()
    {
        var reviewService = Substitute.For<IReviewService>();
        reviewService.DeleteOwnReviewAsync(7ul, 10ul).Returns(true);

        var controller = CreateController(reviewService, userId: 7);

        var result = await controller.Delete(10ul) as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("Details", result!.ActionName);
        Assert.IsNotNull(controller.TempData["ReviewSuccess"]);
    }

    private static ReviewsController CreateController(IReviewService reviewService, ulong userId)
    {
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
                CookieAuthenticationDefaults.AuthenticationScheme))
        };

        var urlHelper = Substitute.For<IUrlHelper>();
        urlHelper.IsLocalUrl(Arg.Any<string?>()).Returns(false);

        return new ReviewsController(reviewService)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>()),
            Url = urlHelper
        };
    }
}
