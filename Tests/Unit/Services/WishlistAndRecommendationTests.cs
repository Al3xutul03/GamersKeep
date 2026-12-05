using AutoMapper;
using BusinessLogic.Exceptions;
using BusinessLogic.Mapper;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository.Context;
using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories;

namespace Tests.Unit.Services;

[TestClass]
[TestCategory("Unit")]
public class WishlistAndRecommendationTests
{
    private AppDbContext _context = null!;
    private ProductService _productService = null!;
    private WishlistService _wishlistService = null!;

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

        var productRepository = new ProductRepository(_context);
        var cartService = new CartService(mapper, new CartEntryRepository(_context), productRepository);

        _productService = new ProductService(mapper, productRepository);
        _wishlistService = new WishlistService(new WishlistRepository(_context), productRepository, cartService);

        var now = DateTime.UtcNow;
        _context.Categories.AddRange(
            new Category { Id = 1, Name = "Strategy", Slug = "strategy", Description = "Strategy", CreatedAt = now, UpdatedAt = now },
            new Category { Id = 2, Name = "Family", Slug = "family", Description = "Family", CreatedAt = now, UpdatedAt = now });
        _context.Products.AddRange(
            CreateProduct(1, "Catan", 5, 1),
            CreateProduct(2, "Dixit", 5, 2),
            CreateProduct(3, "Brass", 5, 1),
            CreateProduct(4, "Root", 0, 1));
        await _context.SaveChangesAsync();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public async Task GetRecommendationsAsync_PutsSharedCategoryFirstAndSkipsCurrentAndOutOfStock()
    {
        var result = await _productService.GetRecommendationsAsync(1);

        CollectionAssert.AreEqual(new ulong[] { 3, 2 }, result.Select(p => p.Id).ToArray());
    }

    [TestMethod]
    public async Task MoveToCartAsync_AddsToCartAndRemovesFromWishlist()
    {
        await _wishlistService.ToggleAsync(10, 1);

        await _wishlistService.MoveToCartAsync(10, 1);

        Assert.AreEqual(1, await _context.CartEntries.CountAsync(c => c.UserId == 10 && c.ProductId == 1));
        Assert.AreEqual(0, await _context.WishlistEntries.CountAsync());
    }

    [TestMethod]
    public async Task MoveToCartAsync_KeepsWishlistEntryWhenOutOfStock()
    {
        await _wishlistService.ToggleAsync(10, 4);

        await Assert.ThrowsExactlyAsync<InsufficientStockException>(() => _wishlistService.MoveToCartAsync(10, 4));

        Assert.AreEqual(1, await _context.WishlistEntries.CountAsync());
        Assert.AreEqual(0, await _context.CartEntries.CountAsync());
    }

    private static Product CreateProduct(ulong id, string name, uint stock, ulong categoryId)
    {
        var now = DateTime.UtcNow;
        return new Product
        {
            Id = id,
            Name = name,
            Description = name,
            AgeRating = AgeRatingType.SevenPlus,
            Price = 100m,
            Stock = stock,
            CreatedAt = now,
            UpdatedAt = now,
            Categories = [new ProductCategory { CategoryId = categoryId, CreatedAt = now, UpdatedAt = now }]
        };
    }
}
