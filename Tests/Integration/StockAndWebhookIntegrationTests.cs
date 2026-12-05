using BusinessLogic.Options;
using BusinessLogic.Services;
using BusinessLogic.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories;

namespace Tests.Integration;

[TestClass]
[DoNotParallelize]
[TestCategory("Integration")]
public class StockAndWebhookIntegrationTests
{
    private readonly List<ulong> _createdProductIds = [];

    [ClassInitialize]
    public static async Task StartContainer(TestContext _) => await MySqlContainerFixture.StartAsync();

    [ClassCleanup]
    public static async Task StopContainer() => await MySqlContainerFixture.StopAsync();

    [TestInitialize]
    public async Task ResetDatabase() => await MySqlContainerFixture.ResetAsync();

    [TestCleanup]
    public async Task CleanupCreatedProducts()
    {
        if (_createdProductIds.Count == 0)
        {
            return;
        }

        await using var context = MySqlContainerFixture.CreateContext();
        await context.Orders.ExecuteDeleteAsync();
        await context.Products
            .Where(p => _createdProductIds.Contains(p.Id))
            .ExecuteDeleteAsync();
        _createdProductIds.Clear();
    }

    [TestMethod]
    public async Task TryAtomicDecrementStockBatchAsync_MultiItemRollback_LeavesFirstProductUntouchedOnMySql()
    {
        var p1Id = await CreateTestProductAsync("Atomic Rollback Game 1", stock: 5);
        var p2Id = await CreateTestProductAsync("Atomic Rollback Game 2", stock: 1);

        await using (var ctx = MySqlContainerFixture.CreateContext())
        {
            var repo = new ProductRepository(ctx);
            var (success, failedId) = await repo.TryAtomicDecrementStockBatchAsync(
            [
                (p1Id, 3u),
                (p2Id, 2u) // exceeds available stock (1) -> entire batch must roll back
            ]);

            Assert.IsFalse(success);
            Assert.AreEqual(p2Id, failedId);
        }

        await using var verifyCtx = MySqlContainerFixture.CreateContext();
        var p1Stock = await verifyCtx.Products.Where(p => p.Id == p1Id).Select(p => p.Stock).SingleAsync();
        var p2Stock = await verifyCtx.Products.Where(p => p.Id == p2Id).Select(p => p.Stock).SingleAsync();
        Assert.AreEqual(5u, p1Stock);
        Assert.AreEqual(1u, p2Stock);
    }

    [TestMethod]
    public async Task TryAtomicDecrementStockBatchAsync_ConcurrentLastUnitRace_OnlyOneSucceedsOnMySql()
    {
        var productId = await CreateTestProductAsync("Last Unit Collector Edition", stock: 1);

        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        async Task<(bool Success, ulong? FailedProductId)> AttemptPurchaseAsync()
        {
            await using var ctx = MySqlContainerFixture.CreateContext();
            var repo = new ProductRepository(ctx);
            await gate.Task;
            return await repo.TryAtomicDecrementStockBatchAsync([(productId, 1u)]);
        }

        var t1 = AttemptPurchaseAsync();
        var t2 = AttemptPurchaseAsync();
        var t3 = AttemptPurchaseAsync();
        gate.SetResult();

        var results = await Task.WhenAll(t1, t2, t3);

        Assert.AreEqual(1, results.Count(r => r.Success));
        Assert.AreEqual(2, results.Count(r => !r.Success && r.FailedProductId == productId));

        await using var verifyCtx = MySqlContainerFixture.CreateContext();
        var remaining = await verifyCtx.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync();
        Assert.AreEqual(0u, remaining);
    }

    [TestMethod]
    public async Task AtomicIncrementStockBatchAsync_RestoresStockAtomicallyOnMySql()
    {
        var productId = await CreateTestProductAsync("Restock Game", stock: 2);

        await using (var ctx = MySqlContainerFixture.CreateContext())
        {
            var repo = new ProductRepository(ctx);
            await repo.AtomicIncrementStockBatchAsync([(productId, 4u)]);
        }

        await using var verifyCtx = MySqlContainerFixture.CreateContext();
        var stock = await verifyCtx.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync();
        Assert.AreEqual(6u, stock);
    }

    [TestMethod]
    public async Task StripeWebhookService_EndToEndMySql_MarksOrderPaidDeductsStockAndEnforcesIdempotency()
    {
        var productId = await CreateTestProductAsync("Webhook Board Game", stock: 4);
        ulong userId;
        ulong orderId;
        const string sessionId = "cs_test_integration_12345";
        const string eventId = "evt_test_integration_12345";

        await using (var seedCtx = MySqlContainerFixture.CreateContext())
        {
            var now = DateTime.UtcNow;
            var user = new User { Name = "WebhookBuyer", Email = "webhook@test.com", PasswordHash = "h", Settings = "{}", CreatedAt = now, UpdatedAt = now };
            await seedCtx.Users.AddAsync(user);
            await seedCtx.SaveChangesAsync();
            userId = user.Id;

            var deliveryMethod = await seedCtx.DeliveryMethods.FirstAsync();
            var order = new Order
            {
                OrderNumber = "GK-INTEG-0001",
                UserId = userId,
                Status = OrderStatusType.Unpaid,
                DeliveryMethodId = deliveryMethod.Id,
                DeliveryMethodName = deliveryMethod.Name,
                DeliveryCost = deliveryMethod.Price,
                Subtotal = 200m,
                Total = 200m + deliveryMethod.Price,
                Currency = "RON",
                ShippingFullName = "Webhook Buyer",
                ShippingPhone = "0700000000",
                ShippingStreet = "Str. Test 1",
                ShippingCity = "Bucuresti",
                ShippingCounty = "Bucuresti",
                ShippingPostalCode = "010101",
                StripeCheckoutSessionId = sessionId,
                CreatedAt = now,
                UpdatedAt = now,
                Items =
                [
                    new OrderItem
                    {
                        ProductId = productId,
                        ProductName = "Webhook Board Game",
                        UnitPrice = 100m,
                        Quantity = 2
                    }
                ]
            };

            await seedCtx.Orders.AddAsync(order);
            await seedCtx.SaveChangesAsync();
            orderId = order.Id;
        }

        var payload = $$"""
        {
          "id": "{{eventId}}",
          "object": "event",
          "type": "checkout.session.completed",
          "data": {
            "object": {
              "id": "{{sessionId}}",
              "object": "checkout.session",
              "payment_status": "paid",
              "payment_intent": "pi_test_integration_12345",
              "customer_email": "webhook@test.com",
              "metadata": { "orderId": "{{orderId}}" }
            }
          }
        }
        """;

        var emailService = Substitute.For<IEmailService>();
        var cartService = Substitute.For<ICartService>();
        var stripeOptions = Options.Create(new StripeOptions { WebhookSecret = "" });

        // First webhook delivery -> Paid, stock 4 -> 2, event recorded
        await using (var ctx1 = MySqlContainerFixture.CreateContext())
        {
            var orderRepo = new OrderRepository(ctx1);
            var productRepo = new ProductRepository(ctx1);
            var stockService = new StockService(orderRepo, productRepo, NullLogger<StockService>.Instance);
            var service = new StripeWebhookService(
                orderRepo,
                cartService,
                stockService,
                new ProcessedStripeEventRepository(ctx1),
                emailService,
                new UserRepository(ctx1),
                stripeOptions,
                NullLogger<StripeWebhookService>.Instance);

            var result = await service.HandleWebhookEventAsync(payload, null);
            Assert.AreEqual(WebhookResultStatus.Success, result.Status);
            Assert.AreEqual(orderId, result.OrderId);
        }

        // Duplicate webhook delivery -> skipped via processed_stripe_events table, stock remains 2
        await using (var ctx2 = MySqlContainerFixture.CreateContext())
        {
            var orderRepo = new OrderRepository(ctx2);
            var productRepo = new ProductRepository(ctx2);
            var stockService = new StockService(orderRepo, productRepo, NullLogger<StockService>.Instance);
            var service = new StripeWebhookService(
                orderRepo,
                cartService,
                stockService,
                new ProcessedStripeEventRepository(ctx2),
                emailService,
                new UserRepository(ctx2),
                stripeOptions,
                NullLogger<StripeWebhookService>.Instance);

            var duplicateResult = await service.HandleWebhookEventAsync(payload, null);
            Assert.AreEqual(WebhookResultStatus.AlreadyProcessed, duplicateResult.Status);
        }

        await using var verifyCtx = MySqlContainerFixture.CreateContext();
        var updatedOrder = await verifyCtx.Orders.SingleAsync(o => o.Id == orderId);
        var updatedStock = await verifyCtx.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync();
        var eventRecorded = await verifyCtx.ProcessedStripeEvents.AnyAsync(e => e.EventId == eventId);

        Assert.AreEqual(OrderStatusType.Paid, updatedOrder.Status);
        Assert.IsTrue(updatedOrder.StockDeducted);
        Assert.AreEqual(2u, updatedStock);
        Assert.IsTrue(eventRecorded);
        await emailService.Received(1).SendOrderConfirmationEmailAsync(Arg.Any<Order>(), "webhook@test.com");
    }

    private async Task<ulong> CreateTestProductAsync(string name, uint stock)
    {
        await using var ctx = MySqlContainerFixture.CreateContext();
        var now = DateTime.UtcNow;
        var product = new Product
        {
            Name = name,
            AgeRating = AgeRatingType.TwelvePlus,
            Description = "Integration test product",
            Price = 100m,
            Stock = stock,
            CreatedAt = now,
            UpdatedAt = now
        };
        await ctx.Products.AddAsync(product);
        await ctx.SaveChangesAsync();
        _createdProductIds.Add(product.Id);
        return product.Id;
    }
}
