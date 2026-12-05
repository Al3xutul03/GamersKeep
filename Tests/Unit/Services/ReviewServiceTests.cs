using BusinessLogic.Models.Review;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository.Context;
using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories;

namespace Tests.Unit.Services;

[TestClass]
[TestCategory("Unit")]
public class ReviewServiceTests
{
    private AppDbContext _context = null!;
    private ReviewRepository _reviewRepo = null!;
    private OrderRepository _orderRepo = null!;
    private ProductRepository _productRepo = null!;
    private ReviewService _service = null!;

    [TestInitialize]
    public async Task Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _reviewRepo = new ReviewRepository(_context);
        _orderRepo = new OrderRepository(_context);
        _productRepo = new ProductRepository(_context);
        _service = new ReviewService(_reviewRepo, _orderRepo, _productRepo);

        await SeedBaseDataAsync();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private async Task SeedBaseDataAsync()
    {
        var now = DateTime.UtcNow;

        await _context.Users.AddRangeAsync(
            new User { Id = 1, Name = "AlexBuyer", Email = "alex@test.com", PasswordHash = "h", Settings = "{}", CreatedAt = now, UpdatedAt = now },
            new User { Id = 2, Name = "MariaBuyer", Email = "maria@test.com", PasswordHash = "h", Settings = "{}", CreatedAt = now, UpdatedAt = now },
            new User { Id = 3, Name = "DanNonBuyer", Email = "dan@test.com", PasswordHash = "h", Settings = "{}", CreatedAt = now, UpdatedAt = now });

        await _context.Products.AddRangeAsync(
            new Product { Id = 10, Name = "Catan", AgeRating = AgeRatingType.SevenPlus, Description = "Board game", Price = 189.99m, Stock = 10, CreatedAt = now, UpdatedAt = now },
            new Product { Id = 20, Name = "Gloomhaven", AgeRating = AgeRatingType.SixteenPlus, Description = "Dungeon crawler", Price = 699.00m, Stock = 5, CreatedAt = now, UpdatedAt = now },
            new Product { Id = 30, Name = "Deleted Game", AgeRating = AgeRatingType.SevenPlus, Description = "Gone", Price = 50m, Stock = 0, CreatedAt = now, UpdatedAt = now, DeletedAt = now });

        await _context.DeliveryMethods.AddAsync(new DeliveryMethod
        {
            Id = 1,
            Name = "Curier",
            Description = "Standard",
            EstimatedDelivery = "2-3 zile",
            Price = 19.99m,
            IsActive = true,
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _context.SaveChangesAsync();
    }

    private async Task AddOrderAsync(ulong userId, ulong productId, OrderStatusType status)
    {
        var now = DateTime.UtcNow;
        var order = new Order
        {
            OrderNumber = $"GK-{Guid.NewGuid():N}"[..16],
            UserId = userId,
            Status = status,
            DeliveryMethodId = 1,
            DeliveryMethodName = "Curier",
            DeliveryCost = 19.99m,
            Subtotal = 189.99m,
            Total = 209.98m,
            Currency = "RON",
            ShippingFullName = "Test User",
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
                    ProductName = "Product",
                    UnitPrice = 189.99m,
                    Quantity = 1
                }
            ]
        };

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    [TestMethod]
    public async Task CreateOrUpdateAsync_DeliveredOrder_CreatesReviewWithTrimmedBody()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);

        var dto = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 5, "  Joc excelent!  "));

        Assert.AreEqual(1ul, dto.UserId);
        Assert.AreEqual(10ul, dto.ProductId);
        Assert.AreEqual("AlexBuyer", dto.AuthorName);
        Assert.AreEqual(5, dto.Rating);
        Assert.AreEqual("Joc excelent!", dto.Body);
    }

    [TestMethod]
    public async Task CreateOrUpdateAsync_DeliveredOrderWithEmptyBody_AllowsStarOnlyReview()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);

        var dto = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 4, "   "));

        Assert.AreEqual(4, dto.Rating);
        Assert.IsNull(dto.Body);
    }

    [TestMethod]
    [DataRow(OrderStatusType.Unpaid)]
    [DataRow(OrderStatusType.Paid)]
    [DataRow(OrderStatusType.Shipped)]
    [DataRow(OrderStatusType.Cancelled)]
    public async Task CreateOrUpdateAsync_NonDeliveredOrderStatus_ThrowsInvalidOperationException(OrderStatusType status)
    {
        await AddOrderAsync(userId: 1, productId: 10, status);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 5, "Great")));
    }

    [TestMethod]
    public async Task CreateOrUpdateAsync_UserWithoutOrderOrDifferentProduct_ThrowsInvalidOperationException()
    {
        await AddOrderAsync(userId: 1, productId: 20, OrderStatusType.Delivered);

        // User 1 bought product 20, not 10
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 5, "Wrong product")));

        // User 3 has no orders at all
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(3, 10, 5, "Never bought")));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(6)]
    public async Task CreateOrUpdateAsync_InvalidRating_ThrowsArgumentOutOfRangeException(int rating)
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);

        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, rating, "Test")));
    }

    [TestMethod]
    public async Task CreateOrUpdateAsync_BodyExceedsMaxLength_ThrowsArgumentException()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);
        var tooLong = new string('a', ReviewService.MaxBodyLength + 1);

        await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 4, tooLong)));
    }

    [TestMethod]
    public async Task CreateOrUpdateAsync_DeletedOrMissingProduct_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsExactlyAsync<KeyNotFoundException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 30, 5, "Deleted")));

        await Assert.ThrowsExactlyAsync<KeyNotFoundException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 999, 5, "Missing")));
    }

    [TestMethod]
    public async Task CreateOrUpdateAsync_RepeatSubmissionBySameBuyer_UpdatesExistingReview()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);

        var first = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 3, "Ok"));
        var updated = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 5, "Actually amazing!"));

        Assert.AreEqual(first.Id, updated.Id);
        Assert.AreEqual(5, updated.Rating);
        Assert.AreEqual("Actually amazing!", updated.Body);

        var summary = await _service.GetProductReviewsSummaryAsync(10, currentUserId: 1);
        Assert.AreEqual(1, summary.ReviewCount);
        Assert.AreEqual(5.0, summary.AverageRating);
    }

    [TestMethod]
    public async Task CreateOrUpdateAsync_WhenHiddenByAdmin_BlocksBuyerEditAndDelete()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);
        var created = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 1, "Spam"));

        var moderated = await _service.SetVisibilityAsync(created.Id, isHidden: true);
        Assert.IsNotNull(moderated);
        Assert.IsTrue(moderated!.IsHidden);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 5, "Trying to bypass")));

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.DeleteOwnReviewAsync(1, 10));

        var summary = await _service.GetProductReviewsSummaryAsync(10, currentUserId: 1);
        Assert.IsFalse(summary.CanUserReview);
        Assert.IsTrue(summary.IsCurrentUserReviewHidden);
        Assert.IsNull(summary.CurrentUserReview);
    }

    [TestMethod]
    public async Task DeleteOwnReviewAsync_VisibleReview_DeletesAndReturnsTrue()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);
        await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 4, "Nice"));

        var deleted = await _service.DeleteOwnReviewAsync(1, 10);
        var secondAttempt = await _service.DeleteOwnReviewAsync(1, 10);

        Assert.IsTrue(deleted);
        Assert.IsFalse(secondAttempt);

        var summary = await _service.GetProductReviewsSummaryAsync(10, currentUserId: 1);
        Assert.AreEqual(0, summary.ReviewCount);
        Assert.AreEqual(0.0, summary.AverageRating);
        Assert.IsTrue(summary.CanUserReview);
    }

    [TestMethod]
    public async Task GetSummariesAsync_ComputesVisibleAveragesPerProductAndExcludesHidden()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);
        await AddOrderAsync(userId: 2, productId: 10, OrderStatusType.Delivered);
        await AddOrderAsync(userId: 1, productId: 20, OrderStatusType.Delivered);

        await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 5, "Great"));
        var hiddenTarget = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(2, 10, 1, "Hidden"));
        await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 20, 4, null));

        await _service.SetVisibilityAsync(hiddenTarget.Id, isHidden: true);

        var summaries = await _service.GetSummariesAsync([10ul, 20ul, 999ul]);

        Assert.HasCount(2, summaries);
        Assert.AreEqual(5.0, summaries[10ul].Average);
        Assert.AreEqual(1, summaries[10ul].Count);
        Assert.AreEqual(4.0, summaries[20ul].Average);
        Assert.AreEqual(1, summaries[20ul].Count);
    }

    [TestMethod]
    public async Task AdminModeration_HideAndUnhide_UpdatesAverageRatingAndFilterResults()
    {
        await AddOrderAsync(userId: 1, productId: 10, OrderStatusType.Delivered);
        await AddOrderAsync(userId: 2, productId: 10, OrderStatusType.Delivered);

        var r1 = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(1, 10, 5, "Super"));
        var r2 = await _service.CreateOrUpdateAsync(new ReviewUpsertModel(2, 10, 2, "Meh"));

        var before = await _service.GetProductReviewsSummaryAsync(10);
        Assert.AreEqual(2, before.ReviewCount);
        Assert.AreEqual(3.5, before.AverageRating);

        // Hide r2 -> average becomes 5.0
        await _service.SetVisibilityAsync(r2.Id, isHidden: true);
        var afterHide = await _service.GetProductReviewsSummaryAsync(10);
        Assert.AreEqual(1, afterHide.ReviewCount);
        Assert.AreEqual(5.0, afterHide.AverageRating);
        Assert.AreEqual(r1.Id, afterHide.Reviews[0].Id);

        // Admin filters
        var hiddenOnly = await _service.GetAllForAdminAsync(isHidden: true);
        var visibleOnly = await _service.GetAllForAdminAsync(isHidden: false);
        var byProduct = await _service.GetAllForAdminAsync(productId: 10);

        Assert.HasCount(1, hiddenOnly);
        Assert.AreEqual(r2.Id, hiddenOnly[0].Id);
        Assert.HasCount(1, visibleOnly);
        Assert.AreEqual(r1.Id, visibleOnly[0].Id);
        Assert.HasCount(2, byProduct);

        // Unhide r2 -> average returns to 3.5
        await _service.SetVisibilityAsync(r2.Id, isHidden: false);
        var afterUnhide = await _service.GetProductReviewsSummaryAsync(10);
        Assert.AreEqual(2, afterUnhide.ReviewCount);
        Assert.AreEqual(3.5, afterUnhide.AverageRating);
    }
}
