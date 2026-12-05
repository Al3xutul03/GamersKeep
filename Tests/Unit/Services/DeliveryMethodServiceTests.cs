using AutoMapper;
using BusinessLogic.Mapper;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository.Context;
using Repository.Entity;
using Repository.Repositories;

namespace Tests.Unit.Services;

[TestClass]
[TestCategory("Unit")]
public class DeliveryMethodServiceTests
{
    private AppDbContext _context = null!;
    private DeliveryMethodService _service = null!;

    [TestInitialize]
    public async Task Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));
        var mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();

        _service = new DeliveryMethodService(mapper, new DeliveryMethodRepository(_context));

        var now = DateTime.UtcNow;
        await _context.DeliveryMethods.AddRangeAsync(
            new DeliveryMethod { Id = 1, Name = "Express", Description = "Fast", EstimatedDelivery = "1 zi", Price = 29.99m, IsActive = true, SortOrder = 2, CreatedAt = now, UpdatedAt = now },
            new DeliveryMethod { Id = 2, Name = "Standard", Description = "Normal", EstimatedDelivery = "2-3 zile", Price = 15.00m, IsActive = true, SortOrder = 1, CreatedAt = now, UpdatedAt = now },
            new DeliveryMethod { Id = 3, Name = "Inactive", Description = "Disabled", EstimatedDelivery = "N/A", Price = 0m, IsActive = false, SortOrder = 0, CreatedAt = now, UpdatedAt = now },
            new DeliveryMethod { Id = 4, Name = "Deleted", Description = "Removed", EstimatedDelivery = "N/A", Price = 10m, IsActive = true, SortOrder = 3, CreatedAt = now, UpdatedAt = now, DeletedAt = now });
        await _context.SaveChangesAsync();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public async Task GetActiveDeliveryMethodsAsync_ExcludesInactiveAndDeleted_AndOrdersBySortOrder()
    {
        var methods = await _service.GetActiveDeliveryMethodsAsync();

        Assert.HasCount(2, methods);
        Assert.AreEqual("Standard", methods[0].Name);
        Assert.AreEqual("Express", methods[1].Name);
    }

    [TestMethod]
    public async Task GetByIdAsync_ExistingAndMissing_ReturnsExpectedResult()
    {
        var existing = await _service.GetByIdAsync(1ul);
        var missing = await _service.GetByIdAsync(999ul);

        Assert.IsNotNull(existing);
        Assert.AreEqual("Express", existing!.Name);
        Assert.AreEqual(29.99m, existing.Price);
        Assert.IsNull(missing);
    }
}
