using Application.Controllers;
using Application.Models;
using BusinessLogic.Exceptions;
using BusinessLogic.Models.Address;
using BusinessLogic.Models.CartEntry;
using BusinessLogic.Models.Checkout;
using BusinessLogic.Models.DeliveryMethod;
using BusinessLogic.Models.Product;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories.Abstractions;
using System.Reflection;
using System.Security.Claims;

namespace Tests.Unit.Controllers;

[TestClass]
[TestCategory("Unit")]
public class CheckoutControllerTests
{
    [TestMethod]
    public void CheckoutController_RequiresAuthorize_AndProtectsPostActionsWithAntiForgery()
    {
        var type = typeof(CheckoutController);
        Assert.IsNotNull(type.GetCustomAttribute<AuthorizeAttribute>());

        var postMethods = type
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttribute<HttpPostAttribute>() != null)
            .ToList();

        Assert.IsNotEmpty(postMethods);
        foreach (var method in postMethods)
        {
            Assert.IsNotNull(
                method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>(),
                $"POST action '{method.Name}' is missing [ValidateAntiForgeryToken].");
        }
    }

    [TestMethod]
    public async Task Index_EmptyCart_RedirectsToCartIndex()
    {
        var deps = CreateDependencies(hasCartItems: false);
        var controller = CreateController(deps, userId: 7);

        var result = await controller.Index() as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("Index", result!.ActionName);
        Assert.AreEqual("Cart", result.ControllerName);
    }

    [TestMethod]
    public async Task ProcessOrder_ValidSelection_PlacesOrderAndRedirectsToStripeCheckout()
    {
        var deps = CreateDependencies(hasCartItems: true);
        deps.CheckoutService.PlaceOrderAsync(7ul, 1ul, 2ul)
            .Returns(new CreateOrderResult(55ul, "GK-2026-0055", 209.98m));
        deps.OrderRepository.GetWithItemsAsync(55ul)
            .Returns(new Order { Id = 55, UserId = 7, OrderNumber = "GK-2026-0055" });
        deps.PaymentGateway.CreateCheckoutSessionAsync(Arg.Any<Order>(), "buyer@test.com")
            .Returns(new PaymentSessionResult("cs_123", "https://checkout.stripe.com/pay/cs_123"));

        var controller = CreateController(deps, userId: 7);
        var posted = new CheckoutViewModel { SelectedAddressId = 1ul, DeliveryMethodId = 2ul };

        var result = await controller.ProcessOrder(posted) as RedirectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("https://checkout.stripe.com/pay/cs_123", result!.Url);
    }

    [TestMethod]
    public async Task ProcessOrder_InsufficientStock_ReturnsIndexViewWithModelError()
    {
        var deps = CreateDependencies(hasCartItems: true);
        deps.CheckoutService.PlaceOrderAsync(7ul, 1ul, 2ul)
            .ThrowsAsync(new InsufficientStockException(10ul, 2u, 1u, "Catan"));

        var controller = CreateController(deps, userId: 7);
        var posted = new CheckoutViewModel { SelectedAddressId = 1ul, DeliveryMethodId = 2ul };

        var result = await controller.ProcessOrder(posted) as ViewResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("Index", result!.ViewName);
        Assert.IsFalse(controller.ModelState.IsValid);
    }

    [TestMethod]
    public async Task Confirmation_SessionOwnedByAnotherUser_ReturnsNotFound()
    {
        var deps = CreateDependencies(hasCartItems: false);
        deps.OrderRepository.GetByStripeSessionIdAsync("cs_other")
            .Returns(new Order { Id = 9, UserId = 99, OrderNumber = "GK-OTHER" });

        var controller = CreateController(deps, userId: 7);

        var result = await controller.Confirmation("cs_other");

        Assert.IsInstanceOfType<NotFoundResult>(result);
    }

    private sealed record Deps(
        ICartService CartService,
        IAddressService AddressService,
        IDeliveryMethodService DeliveryMethodService,
        ICheckoutService CheckoutService,
        IPaymentGateway PaymentGateway,
        IOrderRepository OrderRepository);

    private static Deps CreateDependencies(bool hasCartItems)
    {
        var cartService = Substitute.For<ICartService>();
        if (hasCartItems)
        {
            var product = new ProductListingModel(10, "Catan", AgeRatingType.SevenPlus, "Desc", 189.99m, 5, [], [], "");
            cartService.GetUserCartAsync(7ul)
                .Returns([new CartEntryReadModel(7ul, 10ul, 1u, DateTime.UtcNow, DateTime.UtcNow, product)]);
        }
        else
        {
            cartService.GetUserCartAsync(7ul).Returns([]);
        }

        var addressService = Substitute.For<IAddressService>();
        addressService.GetUserAddressesAsync(7ul)
            .Returns([new AddressDto(1ul, 7ul, "Home", "Test", "0700", "Str 1", "City", "County", "010101", true)]);

        var deliveryService = Substitute.For<IDeliveryMethodService>();
        deliveryService.GetActiveDeliveryMethodsAsync()
            .Returns([new DeliveryMethodDto(2ul, "Curier", "Desc", "2 zile", 19.99m, 1)]);

        return new Deps(
            cartService,
            addressService,
            deliveryService,
            Substitute.For<ICheckoutService>(),
            Substitute.For<IPaymentGateway>(),
            Substitute.For<IOrderRepository>());
    }

    private static CheckoutController CreateController(Deps deps, ulong userId)
    {
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(ClaimTypes.Email, "buyer@test.com")
                ],
                CookieAuthenticationDefaults.AuthenticationScheme))
        };

        return new CheckoutController(
            deps.CartService,
            deps.AddressService,
            deps.DeliveryMethodService,
            deps.CheckoutService,
            deps.PaymentGateway,
            deps.OrderRepository,
            NullLogger<CheckoutController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>())
        };
    }
}
