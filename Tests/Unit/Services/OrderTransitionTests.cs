using AutoMapper;
using BusinessLogic.Mapper;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository.Context;
using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories;

namespace Tests.Unit.Services;

[TestClass]
[TestCategory("Unit")]
public class OrderTransitionTests
{
    private AppDbContext _context = null!;
    private IMapper _mapper = null!;
    private OrderRepository _orderRepo = null!;
    private ProductRepository _productRepo = null!;
    private OrderService _orderService = null!;

    [TestInitialize]
    public async Task Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _orderRepo = new OrderRepository(_context);
        _productRepo = new ProductRepository(_context);
        var userRepo = new UserRepository(_context);
        var cartRepo = new CartEntryRepository(_context);
        var wishlistRepo = new WishlistRepository(_context);
        var emailService = new EmailService(new EmailQueue(), NullLogger<EmailService>.Instance);
        var stockService = new StockService(_orderRepo, _productRepo, NullLogger<StockService>.Instance);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));
        var provider = services.BuildServiceProvider();
        _mapper = provider.GetRequiredService<IMapper>();

        var cartService = new CartService(_mapper, cartRepo, _productRepo);
        var productService = new ProductService(_mapper, _productRepo, cartRepo, wishlistRepo);

        _orderService = new OrderService(
            _mapper,
            _orderRepo,
            stockService,
            emailService,
            userRepo,
            NullLogger<OrderService>.Instance,
            cartService,
            productService);

        await SeedDataAsync();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private async Task SeedDataAsync()
    {
        var now = DateTime.UtcNow;

        _context.Users.AddRange(
            new User { Id = 1, Name = "CustomerOne", Email = "c1@test.com", PasswordHash = "h", Settings = "{}", CreatedAt = now, UpdatedAt = now },
            new User { Id = 2, Name = "AdminOne", Email = "admin@test.com", PasswordHash = "h", IsAdmin = true, Settings = "{}", CreatedAt = now, UpdatedAt = now }
        );

        _context.Products.AddRange(
            new Product { Id = 1, Name = "Catan", AgeRating = AgeRatingType.SevenPlus, Description = "Desc", Price = 100m, Stock = 10, CreatedAt = now, UpdatedAt = now },
            new Product { Id = 2, Name = "Rare Game", AgeRating = AgeRatingType.TwelvePlus, Description = "Desc", Price = 200m, Stock = 2, CreatedAt = now, UpdatedAt = now }
        );

        _context.Orders.AddRange(
            CreateOrder(1, "GK-TEST-UNPAID", 1, OrderStatusType.Unpaid, 100m, stockDeducted: false, productId: 1, qty: 2, createdAt: now),
            CreateOrder(2, "GK-TEST-PAID", 1, OrderStatusType.Paid, 200m, stockDeducted: true, productId: 1, qty: 3, createdAt: now.AddDays(-1)),
            CreateOrder(3, "GK-TEST-SHIPPED", 1, OrderStatusType.Shipped, 150m, stockDeducted: true, productId: 1, qty: 1, createdAt: now.AddDays(-2)),
            CreateOrder(4, "GK-TEST-DELIVERED", 1, OrderStatusType.Delivered, 300m, stockDeducted: true, productId: 1, qty: 1, createdAt: now.AddDays(-3)),
            CreateOrder(5, "GK-TEST-CANCELLED", 1, OrderStatusType.Cancelled, 500m, stockDeducted: false, productId: 1, qty: 1, createdAt: now),
            CreateOrder(6, "GK-TEST-LOWSTOCK", 1, OrderStatusType.Unpaid, 600m, stockDeducted: false, productId: 2, qty: 5, createdAt: now.AddDays(-10))
        );

        await _context.SaveChangesAsync();
    }

    private static Order CreateOrder(
        ulong id, string number, ulong userId, OrderStatusType status, decimal total,
        bool stockDeducted, ulong productId, uint qty, DateTime createdAt) =>
        new()
        {
            Id = id,
            OrderNumber = number,
            UserId = userId,
            Status = status,
            DeliveryMethodId = 1,
            DeliveryMethodName = "Curier standard",
            DeliveryCost = 15m,
            Subtotal = total - 15m,
            Total = total,
            Currency = "RON",
            ShippingFullName = "Customer One",
            ShippingPhone = "0700000000",
            ShippingStreet = "Str. 1",
            ShippingCity = "Iași",
            ShippingCounty = "Iași",
            ShippingPostalCode = "700001",
            StockDeducted = stockDeducted,
            CreatedAt = createdAt,
            UpdatedAt = createdAt,
            Items = [new OrderItem { OrderId = id, ProductId = productId, ProductName = "Prod", UnitPrice = 50m, Quantity = qty }]
        };

    [TestMethod]
    public async Task FullLifecycle_UnpaidToPaidToShippedToDelivered_SucceedsAndUpdatesStockAndTimestamps()
    {
        // Unpaid -> Paid (deducts 2 units from stock 10 -> 8)
        var paidRes = await _orderService.TransitionOrderStatusAsync(1, OrderStatusType.Paid, actorUserId: 2, isAdmin: true);
        Assert.IsTrue(paidRes.Success);
        Assert.AreEqual(OrderStatusType.Paid, paidRes.NewStatus);

        var product = await _context.Products.FindAsync(1ul);
        Assert.AreEqual(8u, product!.Stock);

        var order = await _orderRepo.GetWithItemsAsync(1);
        Assert.IsNotNull(order!.PaidAt);
        Assert.IsTrue(order.StockDeducted);

        // Paid -> Shipped
        var shippedRes = await _orderService.TransitionOrderStatusAsync(1, OrderStatusType.Shipped, actorUserId: 2, isAdmin: true);
        Assert.IsTrue(shippedRes.Success);
        Assert.AreEqual(OrderStatusType.Shipped, shippedRes.NewStatus);
        Assert.IsNotNull((await _orderRepo.GetWithItemsAsync(1))!.ShippedAt);

        // Shipped -> Delivered
        var deliveredRes = await _orderService.TransitionOrderStatusAsync(1, OrderStatusType.Delivered, actorUserId: 2, isAdmin: true);
        Assert.IsTrue(deliveredRes.Success);
        Assert.AreEqual(OrderStatusType.Delivered, deliveredRes.NewStatus);
        Assert.IsNotNull((await _orderRepo.GetWithItemsAsync(1))!.DeliveredAt);

        // Delivered is terminal
        Assert.HasCount(0, _orderService.GetAllowedAdminTransitions(OrderStatusType.Delivered));
    }

    [TestMethod]
    public async Task Transition_PaidToCancelled_RestoresStock()
    {
        var result = await _orderService.TransitionOrderStatusAsync(2, OrderStatusType.Cancelled, actorUserId: 2, isAdmin: true);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(OrderStatusType.Cancelled, result.NewStatus);

        var product = await _context.Products.FindAsync(1ul);
        Assert.AreEqual(13u, product!.Stock); // 10 + 3 restored
    }

    [TestMethod]
    public async Task Transition_UnpaidToPaid_InsufficientStock_FailsWithoutChangingStatus()
    {
        // Order 6 requests 5 units of product 2, which only has 2 in stock
        var result = await _orderService.TransitionOrderStatusAsync(6, OrderStatusType.Paid, actorUserId: 2, isAdmin: true);

        Assert.IsFalse(result.Success);
        Assert.AreEqual(OrderStatusType.Unpaid, result.NewStatus);

        var order = await _orderRepo.GetWithItemsAsync(6);
        Assert.AreEqual(OrderStatusType.Unpaid, order!.Status);
        Assert.IsNull(order.PaidAt);
    }

    [DataTestMethod]
    [DataRow(1ul, OrderStatusType.Shipped)]
    [DataRow(1ul, OrderStatusType.Delivered)]
    [DataRow(2ul, OrderStatusType.Delivered)]
    [DataRow(2ul, OrderStatusType.Unpaid)]
    [DataRow(3ul, OrderStatusType.Cancelled)]
    [DataRow(3ul, OrderStatusType.Paid)]
    [DataRow(4ul, OrderStatusType.Cancelled)]
    [DataRow(4ul, OrderStatusType.Shipped)]
    [DataRow(5ul, OrderStatusType.Paid)]
    [DataRow(5ul, OrderStatusType.Shipped)]
    public async Task InvalidTransitions_AreRejected(ulong orderId, OrderStatusType invalidTarget)
    {
        var result = await _orderService.TransitionOrderStatusAsync(orderId, invalidTarget, actorUserId: 2, isAdmin: true);

        Assert.IsFalse(result.Success);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.ErrorMessage));
    }

    [TestMethod]
    public async Task NonAdmin_CannotPerformAdminTransitionsOrModifyOtherUsersOrders()
    {
        var promoteOwn = await _orderService.TransitionOrderStatusAsync(1, OrderStatusType.Paid, actorUserId: 1, isAdmin: false);
        Assert.IsFalse(promoteOwn.Success);

        var shipOwn = await _orderService.TransitionOrderStatusAsync(2, OrderStatusType.Shipped, actorUserId: 1, isAdmin: false);
        Assert.IsFalse(shipOwn.Success);

        var cancelOther = await _orderService.TransitionOrderStatusAsync(1, OrderStatusType.Cancelled, actorUserId: 99, isAdmin: false);
        Assert.IsFalse(cancelOther.Success);
    }

    [TestMethod]
    public async Task GetAdminDashboardMetricsAsync_ComputesLiveKpisAccurately()
    {
        var dashboard = await _orderService.GetAdminDashboardMetricsAsync();

        Assert.AreEqual(2, dashboard.OrdersToday); // Orders 1 and 5 created today
        Assert.AreEqual(650m, dashboard.RevenueLast7Days); // Paid(200) + Shipped(150) + Delivered(300); excludes Unpaid & Cancelled
        Assert.AreEqual(1, dashboard.AwaitingShipment); // Order 2 is Paid
        Assert.AreEqual(1, dashboard.LowStockCount); // Product 2 has stock 2 <= 5
        Assert.HasCount(5, dashboard.RecentOrders);
    }

    [TestMethod]
    public async Task GetAllOrdersForAdminAsync_FiltersByStatus()
    {
        var paidOrders = await _orderService.GetAllOrdersForAdminAsync(OrderStatusType.Paid);

        Assert.HasCount(1, paidOrders);
        Assert.AreEqual("GK-TEST-PAID", paidOrders[0].OrderNumber);
        Assert.AreEqual("CustomerOne", paidOrders[0].CustomerName);
        Assert.Contains(OrderStatusType.Shipped, paidOrders[0].AllowedTransitions.ToList());
        Assert.Contains(OrderStatusType.Cancelled, paidOrders[0].AllowedTransitions.ToList());
    }
}
