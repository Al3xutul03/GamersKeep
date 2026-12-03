using Application.Controllers;
using Application.Models.Admin;
using Application.Security;
using Application.Services.Abstractions;
using BusinessLogic.Models.Category;
using BusinessLogic.Models.Order;
using BusinessLogic.Models.Review;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using Repository.Entity;
using Repository.Enums.Behaviours;
using Repository.Enums.Types;
using Repository.Repositories.Abstractions;
using System.Reflection;
using System.Security.Claims;

namespace Tests.Unit.Controllers;

[TestClass]
[TestCategory("Unit")]
public class AdminAuthorizationAndControllerTests
{
    [TestMethod]
    public void AdminController_RequiresAdminOnlyPolicy_AndProtectsAllPostActionsWithAntiForgery()
    {
        var controllerType = typeof(AdminController);
        var authorizeAttr = controllerType.GetCustomAttribute<AuthorizeAttribute>();

        Assert.IsNotNull(authorizeAttr);
        Assert.AreEqual(AdminAuthorizationPolicies.AdminOnly, authorizeAttr!.Policy);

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
    public void AccountController_AccessDenied_Returns403Forbidden()
    {
        var controller = new AccountController(Substitute.For<IAuthService>())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = controller.AccessDenied("/admin/orders") as ViewResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(StatusCodes.Status403Forbidden, controller.Response.StatusCode);
        Assert.AreEqual("/admin/orders", result!.Model);
    }

    [TestMethod]
    public async Task AdminCookieValidator_StripsAdminRoleImmediatelyWhenRevokedInDatabase()
    {
        var userRepo = Substitute.For<IUserRepository>();
        userRepo.GetByIdAsync(4ul, IncludeBehaviour.NoInclude).Returns(new User
        {
            Id = 4,
            Name = "FormerAdmin",
            Email = "former@test.com",
            IsAdmin = false,
            DeletedAt = null
        });

        var services = new ServiceCollection();
        services.AddSingleton(userRepo);
        var httpContext = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "4"),
            new(ClaimTypes.Name, "FormerAdmin"),
            new(ClaimTypes.Email, "former@test.com"),
            new(ClaimTypes.Role, AdminAuthorizationPolicies.AdminRole)
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        var ticket = new AuthenticationTicket(principal, CookieAuthenticationDefaults.AuthenticationScheme);

        var context = new CookieValidatePrincipalContext(
            httpContext,
            new AuthenticationScheme(CookieAuthenticationDefaults.AuthenticationScheme, null, typeof(CookieAuthenticationHandler)),
            new CookieAuthenticationOptions(),
            ticket);

        await AdminCookieValidator.ValidatePrincipalAsync(context);

        Assert.IsNotNull(context.Principal);
        Assert.IsFalse(context.Principal!.IsInRole(AdminAuthorizationPolicies.AdminRole));
        Assert.IsTrue(context.ShouldRenew);
    }

    [TestMethod]
    public async Task AdminCookieValidator_HandleAccessDenied_Returns403ForPostRequests()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = HttpMethods.Post;

        var redirectContext = new RedirectContext<CookieAuthenticationOptions>(
            httpContext,
            new AuthenticationScheme(CookieAuthenticationDefaults.AuthenticationScheme, null, typeof(CookieAuthenticationHandler)),
            new CookieAuthenticationOptions(),
            new AuthenticationProperties(),
            "/Account/AccessDenied");

        await AdminCookieValidator.HandleAccessDeniedAsync(redirectContext);

        Assert.AreEqual(StatusCodes.Status403Forbidden, httpContext.Response.StatusCode);
    }

    [TestMethod]
    public async Task AdminController_TransitionOrderStatus_CallsServiceAndSetsSuccessFlash()
    {
        var orderService = Substitute.For<IOrderService>();
        orderService.TransitionOrderStatusAsync(10ul, OrderStatusType.Shipped, 4ul, true)
            .Returns(new OrderTransitionResult(true, null, OrderStatusType.Shipped));

        var controller = new AdminController(
            orderService,
            Substitute.For<IProductService>(),
            Substitute.For<ICategoryService>(),
            Substitute.For<IImageStorageService>());

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, "4"), new Claim(ClaimTypes.Role, AdminAuthorizationPolicies.AdminRole)],
                CookieAuthenticationDefaults.AuthenticationScheme))
        };
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>());

        var result = await controller.TransitionOrderStatus(10ul, OrderStatusType.Shipped) as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(nameof(AdminController.Orders), result!.ActionName);
        Assert.IsNotNull(controller.TempData["AdminSuccess"]);
    }

    [TestMethod]
    public async Task AdminController_CreateCategory_CallsServiceAndRedirects()
    {
        var categoryService = Substitute.For<ICategoryService>();
        categoryService.CreateAsync(Arg.Any<CategoryCreateModel>())
            .Returns(new CategoryDto(26ul, "Deckbuilders", "deckbuilders", "Card games", 0));

        var controller = new AdminController(
            Substitute.For<IOrderService>(),
            Substitute.For<IProductService>(),
            categoryService,
            Substitute.For<IImageStorageService>());

        var httpContext = new DefaultHttpContext();
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>());

        var result = await controller.CreateCategory(new AdminCategoryFormViewModel
        {
            Name = "Deckbuilders",
            Description = "Card games"
        }) as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(nameof(AdminController.Categories), result!.ActionName);
        Assert.IsNotNull(controller.TempData["AdminSuccess"]);
    }

    [TestMethod]
    public async Task AdminController_Reviews_ReturnsFilteredViewModel()
    {
        var reviewService = Substitute.For<IReviewService>();
        reviewService.GetAllForAdminAsync(true, 10ul)
            .Returns(new List<AdminReviewDto>
            {
                new(1, 10, "Catan", 2, "Maria", "maria@test.com", 2, "Hidden", true, DateTime.UtcNow, DateTime.UtcNow)
            });

        var controller = new AdminController(
            Substitute.For<IOrderService>(),
            Substitute.For<IProductService>(),
            Substitute.For<ICategoryService>(),
            Substitute.For<IImageStorageService>(),
            reviewService);

        var result = await controller.Reviews(isHidden: true, productId: 10ul) as ViewResult;

        Assert.IsNotNull(result);
        var vm = result!.Model as AdminReviewsViewModel;
        Assert.IsNotNull(vm);
        Assert.HasCount(1, vm!.Reviews);
        Assert.IsTrue(vm.IsHiddenFilter);
        Assert.AreEqual(10ul, vm.ProductIdFilter);
    }

    [TestMethod]
    public async Task AdminController_SetReviewVisibility_CallsServiceAndSetsFlashMessage()
    {
        var reviewService = Substitute.For<IReviewService>();
        reviewService.SetVisibilityAsync(5ul, true)
            .Returns(new AdminReviewDto(5, 10, "Catan", 2, "Maria", "maria@test.com", 1, "Spam", true, DateTime.UtcNow, DateTime.UtcNow));

        var controller = new AdminController(
            Substitute.For<IOrderService>(),
            Substitute.For<IProductService>(),
            Substitute.For<ICategoryService>(),
            Substitute.For<IImageStorageService>(),
            reviewService);

        var httpContext = new DefaultHttpContext();
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>());

        var result = await controller.SetReviewVisibility(5ul, isHidden: true) as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(nameof(AdminController.Reviews), result!.ActionName);
        Assert.IsNotNull(controller.TempData["AdminSuccess"]);
    }
}
