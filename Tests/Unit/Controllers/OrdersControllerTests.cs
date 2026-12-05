using Application.Controllers;
using BusinessLogic.Models.Order;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using Repository.Enums.Types;
using System.Reflection;
using System.Security.Claims;

namespace Tests.Unit.Controllers;

[TestClass]
[TestCategory("Unit")]
public class OrdersControllerTests
{
    [TestMethod]
    public void OrdersController_RequiresAuthorize_AndProtectsPostActionsWithAntiForgery()
    {
        var type = typeof(OrdersController);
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
    public async Task Details_OrderOwnedByAnotherUser_ReturnsNotFound()
    {
        var orderService = Substitute.For<IOrderService>();
        orderService.GetOrderByNumberAsync(7ul, "GK-OTHER", false).Returns((OrderDetailDto?)null);

        var controller = CreateController(orderService, userId: 7);

        var result = await controller.Details("GK-OTHER");

        Assert.IsInstanceOfType<NotFoundResult>(result);
    }

    [TestMethod]
    public async Task Cancel_PaidOrder_RefusesCustomerCancelAndSetsErrorFlash()
    {
        var orderService = Substitute.For<IOrderService>();
        orderService.GetOrderByNumberAsync(7ul, "GK-PAID", false)
            .Returns(CreateOrderDetail(10, "GK-PAID", OrderStatusType.Paid));

        var controller = CreateController(orderService, userId: 7);

        var result = await controller.Cancel("GK-PAID") as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(nameof(OrdersController.Details), result!.ActionName);
        Assert.IsNotNull(controller.TempData["OrderError"]);
        await orderService.DidNotReceive().CancelOrderAsync(Arg.Any<ulong>(), Arg.Any<ulong>());
    }

    [TestMethod]
    public async Task Cancel_UnpaidOrder_CancelsAndSetsSuccessFlash()
    {
        var orderService = Substitute.For<IOrderService>();
        orderService.GetOrderByNumberAsync(7ul, "GK-UNPAID", false)
            .Returns(CreateOrderDetail(11, "GK-UNPAID", OrderStatusType.Unpaid));
        orderService.CancelOrderAsync(7ul, 11ul).Returns(true);

        var controller = CreateController(orderService, userId: 7);

        var result = await controller.Cancel("GK-UNPAID") as RedirectToActionResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(nameof(OrdersController.Details), result!.ActionName);
        Assert.IsNotNull(controller.TempData["OrderMessage"]);
        await orderService.Received(1).CancelOrderAsync(7ul, 11ul);
    }

    private static OrdersController CreateController(IOrderService orderService, ulong userId)
    {
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
                CookieAuthenticationDefaults.AuthenticationScheme))
        };

        return new OrdersController(orderService)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>())
        };
    }

    private static OrderDetailDto CreateOrderDetail(ulong id, string number, OrderStatusType status) => new(
        id, number, status, DateTime.UtcNow, null, null, null, null,
        "Test User", "0700000000", "Str 1", "City", "County", "010101",
        "Curier", 19.99m, 100m, 119.99m, []);
}
