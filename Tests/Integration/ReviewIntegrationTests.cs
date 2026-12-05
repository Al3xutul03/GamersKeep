using BusinessLogic.Models.Review;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories;

namespace Tests.Integration;

[TestClass]
[DoNotParallelize]
[TestCategory("Integration")]
public class ReviewIntegrationTests
{
    [ClassInitialize]
    public static async Task StartContainer(TestContext _) => await MySqlContainerFixture.StartAsync();

    [ClassCleanup]
    public static async Task StopContainer() => await MySqlContainerFixture.StopAsync();

    [TestInitialize]
    public async Task ResetDatabase() => await MySqlContainerFixture.ResetAsync();

    [TestMethod]
    public async Task HasUserDeliveredProductAsync_TranslatesToSql_OnlyDeliveredQualifies()
    {
        ulong buyerId;
        ulong productId;

        await using (var context = MySqlContainerFixture.CreateContext())
        {
            var user = new User { Name = "BuyerSql", Email = "buyersql@test.com", PasswordHash = "h", Settings = "{}" };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            buyerId = user.Id;

            var product = await context.Products.FirstAsync(p => p.DeletedAt == null);
            var deliveryMethod = await context.DeliveryMethods.FirstAsync();
            productId = product.Id;

            await context.Orders.AddAsync(CreateOrder(buyerId, deliveryMethod.Id, productId, OrderStatusType.Shipped));
            await context.SaveChangesAsync();
        }

        await using (var checkContext = MySqlContainerFixture.CreateContext())
        {
            var orderRepo = new OrderRepository(checkContext);
            Assert.IsFalse(await orderRepo.HasUserDeliveredProductAsync(buyerId, productId));
        }

        await using (var deliverContext = MySqlContainerFixture.CreateContext())
        {
            var order = await deliverContext.Orders.FirstAsync(o => o.UserId == buyerId);
            order.Status = OrderStatusType.Delivered;
            order.DeliveredAt = DateTime.UtcNow;
            await deliverContext.SaveChangesAsync();
        }

        await using (var verifyContext = MySqlContainerFixture.CreateContext())
        {
            var orderRepo = new OrderRepository(verifyContext);
            Assert.IsTrue(await orderRepo.HasUserDeliveredProductAsync(buyerId, productId));
        }
    }

    [TestMethod]
    public async Task ReviewsTable_UniqueUserProductIndex_RejectsDuplicateInsert()
    {
        ulong buyerId;
        ulong productId;

        await using (var context = MySqlContainerFixture.CreateContext())
        {
            var user = new User { Name = "DupUser", Email = "dup@test.com", PasswordHash = "h", Settings = "{}" };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            buyerId = user.Id;

            productId = (await context.Products.FirstAsync(p => p.DeletedAt == null)).Id;
            var now = DateTime.UtcNow;

            await context.Reviews.AddAsync(new Review
            {
                UserId = buyerId,
                ProductId = productId,
                Rating = 5,
                Body = "First",
                CreatedAt = now,
                UpdatedAt = now
            });
            await context.SaveChangesAsync();
        }

        await using var dupContext = MySqlContainerFixture.CreateContext();
        var now2 = DateTime.UtcNow;
        await dupContext.Reviews.AddAsync(new Review
        {
            UserId = buyerId,
            ProductId = productId,
            Rating = 4,
            Body = "Duplicate",
            CreatedAt = now2,
            UpdatedAt = now2
        });

        await Assert.ThrowsExactlyAsync<DbUpdateException>(() => dupContext.SaveChangesAsync());
    }

    [TestMethod]
    public async Task ReviewService_EndToEndMySql_CreateUpdateAverageRatingAndAdminModeration()
    {
        ulong buyer1Id;
        ulong buyer2Id;
        ulong productId;

        await using (var seedContext = MySqlContainerFixture.CreateContext())
        {
            var u1 = new User { Name = "BuyerOne", Email = "b1@test.com", PasswordHash = "h", Settings = "{}" };
            var u2 = new User { Name = "BuyerTwo", Email = "b2@test.com", PasswordHash = "h", Settings = "{}" };
            await seedContext.Users.AddRangeAsync(u1, u2);
            await seedContext.SaveChangesAsync();
            buyer1Id = u1.Id;
            buyer2Id = u2.Id;

            var product = await seedContext.Products.FirstAsync(p => p.DeletedAt == null);
            var deliveryMethod = await seedContext.DeliveryMethods.FirstAsync();
            productId = product.Id;

            await seedContext.Orders.AddRangeAsync(
                CreateOrder(buyer1Id, deliveryMethod.Id, productId, OrderStatusType.Delivered),
                CreateOrder(buyer2Id, deliveryMethod.Id, productId, OrderStatusType.Delivered));
            await seedContext.SaveChangesAsync();
        }

        ulong review2Id;
        await using (var ctx = MySqlContainerFixture.CreateContext())
        {
            var service = new ReviewService(new ReviewRepository(ctx), new OrderRepository(ctx), new ProductRepository(ctx));

            // Star-only review from buyer 1, then updated with comment
            var r1 = await service.CreateOrUpdateAsync(new ReviewUpsertModel(buyer1Id, productId, 4, null));
            Assert.IsNull(r1.Body);

            var r1Updated = await service.CreateOrUpdateAsync(new ReviewUpsertModel(buyer1Id, productId, 5, "Excellent game!"));
            Assert.AreEqual(r1.Id, r1Updated.Id);
            Assert.AreEqual(5, r1Updated.Rating);
            Assert.AreEqual("Excellent game!", r1Updated.Body);

            // Review from buyer 2
            var r2 = await service.CreateOrUpdateAsync(new ReviewUpsertModel(buyer2Id, productId, 1, "Too hard"));
            review2Id = r2.Id;
        }

        await using (var readCtx = MySqlContainerFixture.CreateContext())
        {
            var service = new ReviewService(new ReviewRepository(readCtx), new OrderRepository(readCtx), new ProductRepository(readCtx));
            var summary = await service.GetProductReviewsSummaryAsync(productId, buyer1Id);

            Assert.AreEqual(2, summary.ReviewCount);
            Assert.AreEqual(3.0, summary.AverageRating);
            Assert.IsTrue(summary.CanUserReview);

            // Admin hides buyer 2's review
            var moderated = await service.SetVisibilityAsync(review2Id, isHidden: true);
            Assert.IsNotNull(moderated);
            Assert.IsTrue(moderated!.IsHidden);
        }

        await using (var finalCtx = MySqlContainerFixture.CreateContext())
        {
            var service = new ReviewService(new ReviewRepository(finalCtx), new OrderRepository(finalCtx), new ProductRepository(finalCtx));
            var summary = await service.GetProductReviewsSummaryAsync(productId);

            Assert.AreEqual(1, summary.ReviewCount);
            Assert.AreEqual(5.0, summary.AverageRating);
            Assert.AreEqual("BuyerOne", summary.Reviews[0].AuthorName);
        }
    }

    private static Order CreateOrder(ulong userId, ulong deliveryMethodId, ulong productId, OrderStatusType status)
    {
        var now = DateTime.UtcNow;
        return new Order
        {
            OrderNumber = $"GK-{Guid.NewGuid():N}"[..16],
            UserId = userId,
            Status = status,
            DeliveryMethodId = deliveryMethodId,
            DeliveryMethodName = "Curier",
            DeliveryCost = 19.99m,
            Subtotal = 100m,
            Total = 119.99m,
            Currency = "RON",
            ShippingFullName = "Test Buyer",
            ShippingPhone = "0700000000",
            ShippingStreet = "Str. Test 1",
            ShippingCity = "Bucuresti",
            ShippingCounty = "Bucuresti",
            ShippingPostalCode = "010101",
            CreatedAt = now,
            UpdatedAt = now,
            Items =
            [
                new OrderItem
                {
                    ProductId = productId,
                    ProductName = "Test Product",
                    UnitPrice = 100m,
                    Quantity = 1
                }
            ]
        };
    }
}
