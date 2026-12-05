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
    private ReviewService _service = null!;

    [TestInitialize]
    public async Task Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _service = new ReviewService(new ReviewRepository(_context));

        var now = DateTime.UtcNow;
        _context.Orders.Add(new Order
        {
            Id = 1,
            UserId = 10,
            OrderNumber = "GK-1",
            Status = OrderStatusType.Paid,
            ShippingFullName = "Test",
            ShippingPhone = "0700000000",
            ShippingStreet = "Strada 1",
            ShippingCity = "Oras",
            ShippingCounty = "Judet",
            ShippingPostalCode = "000000",
            DeliveryMethodName = "Curier",
            CreatedAt = now,
            UpdatedAt = now,
            Items = [new OrderItem { ProductId = 5, ProductName = "Catan", UnitPrice = 100m, Quantity = 1 }]
        });
        await _context.SaveChangesAsync();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public async Task AddAsync_AllowsOneReviewForBuyer()
    {
        await _service.AddAsync(10, 5, 4, "  Bun  ");

        var summaries = await _service.GetSummariesAsync([5ul]);

        Assert.AreEqual(4d, summaries[5].Average);
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => _service.AddAsync(10, 5, 5, null));
    }

    [TestMethod]
    public async Task AddAsync_RejectsNonBuyerAndInvalidRating()
    {
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => _service.AddAsync(11, 5, 4, null));
        await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.AddAsync(10, 5, 6, null));
    }

    [TestMethod]
    public async Task ToggleVisibilityAsync_HidesReviewFromAverage()
    {
        await _service.AddAsync(10, 5, 4, null);
        var id = await _context.Reviews.Select(r => r.Id).SingleAsync();

        Assert.IsTrue(await _service.ToggleVisibilityAsync(id));

        Assert.IsEmpty(await _service.GetSummariesAsync([5ul]));
    }
}
