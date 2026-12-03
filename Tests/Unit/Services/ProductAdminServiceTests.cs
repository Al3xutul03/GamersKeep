using AutoMapper;
using BusinessLogic.Mapper;
using BusinessLogic.Models;
using BusinessLogic.Models.Product;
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
public class ProductAdminServiceTests
{
    private AppDbContext _context = null!;
    private ProductService _productService = null!;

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
        var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();

        _productService = new ProductService(
            mapper,
            new ProductRepository(_context),
            new CartEntryRepository(_context),
            new WishlistRepository(_context));

        var now = DateTime.UtcNow;
        _context.Categories.AddRange(
            new Category { Id = 1, Name = "Strategy", Slug = "strategy", Description = "Strategy", CreatedAt = now, UpdatedAt = now },
            new Category { Id = 2, Name = "Family", Slug = "family", Description = "Family", CreatedAt = now, UpdatedAt = now },
            new Category { Id = 3, Name = "Fantasy", Slug = "fantasy", Description = "Fantasy", CreatedAt = now, UpdatedAt = now }
        );
        await _context.SaveChangesAsync();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public async Task CreateAndUpdateProductAsync_ReconcilesCategoriesAndImagesWithoutCollisions()
    {
        var createdId = await _productService.CreateProductAsync(new ProductCreateModel(
            "Brass: Birmingham",
            AgeRatingType.SixteenPlus,
            "Economic strategy game",
            349.99m,
            4u,
            [1ul, 2ul],
            ["/img/products/a.jpg", "/img/products/b.jpg"]));

        var created = await _productService.GetByIdAsync(createdId);
        Assert.IsNotNull(created);
        Assert.HasCount(2, created!.CategoryIds);
        Assert.HasCount(2, created.Images);

        // Update: keep category 1, drop 2, add 3; keep a.jpg, drop b.jpg, add c.jpg
        var removedImages = await _productService.UpdateProductAsync(new ProductUpdateModel(
            createdId,
            "Brass: Birmingham Deluxe",
            AgeRatingType.SixteenPlus,
            "Updated economic strategy game",
            399.50m,
            8u,
            [1ul, 3ul],
            ["/img/products/a.jpg", "/img/products/c.jpg"]));

        Assert.HasCount(1, removedImages);
        Assert.AreEqual("/img/products/b.jpg", removedImages[0]);

        var updated = await _productService.GetByIdAsync(createdId);
        Assert.IsNotNull(updated);
        Assert.AreEqual("Brass: Birmingham Deluxe", updated!.Name);
        Assert.AreEqual(399.50m, updated.Price);
        Assert.AreEqual(8u, updated.Stock);
        Assert.HasCount(2, updated.CategoryIds);
        Assert.Contains(1ul, updated.CategoryIds.ToList());
        Assert.Contains(3ul, updated.CategoryIds.ToList());
        Assert.HasCount(2, updated.Images);
        Assert.Contains("/img/products/a.jpg", updated.Images.ToList());
        Assert.Contains("/img/products/c.jpg", updated.Images.ToList());
    }

    [TestMethod]
    public async Task DeleteProductAsync_SoftDeletesPreservingOrderItemsAndCleansUpCartAndWishlist()
    {
        var now = DateTime.UtcNow;
        var productId = await _productService.CreateProductAsync(new ProductCreateModel(
            "Ordered Game",
            AgeRatingType.TwelvePlus,
            "Referenced by order",
            120m,
            3u,
            [1ul],
            ["/img/products/ordered.jpg"]));

        _context.OrderItems.Add(new OrderItem
        {
            OrderId = 10,
            ProductId = productId,
            ProductName = "Ordered Game",
            UnitPrice = 120m,
            Quantity = 1
        });
        _context.CartEntries.Add(new CartEntry { UserId = 1, ProductId = productId, Quantity = 1, CreatedAt = now, UpdatedAt = now });
        _context.WishlistEntries.Add(new WishlistEntry { UserId = 1, ProductId = productId, CreatedAt = now });
        await _context.SaveChangesAsync();

        var formerImages = await _productService.DeleteProductAsync(productId);

        Assert.HasCount(1, formerImages);
        Assert.AreEqual("/img/products/ordered.jpg", formerImages[0]);

        // Excluded from all reads and storefront listings
        Assert.IsNull(await _productService.GetByIdAsync(productId));
        Assert.HasCount(0, await _productService.GetProductListingsAsync(1, 10, new SearchFilterModel(IncludeOutOfStock: true)));
        Assert.HasCount(0, await _productService.GetAllAdminAsync());
        Assert.AreEqual(0, await _productService.GetLowStockCountAsync());

        // Cart and wishlist entries removed, while OrderItem and soft-deleted Product row remain intact
        Assert.AreEqual(0, await _context.CartEntries.CountAsync());
        Assert.AreEqual(0, await _context.WishlistEntries.CountAsync());
        Assert.AreEqual(1, await _context.OrderItems.CountAsync());
        var rawProduct = await _context.Products.FindAsync(productId);
        Assert.IsNotNull(rawProduct!.DeletedAt);
    }

    [TestMethod]
    public async Task GetAllAdminAsync_IncludesOutOfStockProductsAndFiltersByCategoryAndSearch()
    {
        await _productService.CreateProductAsync(new ProductCreateModel("Out of Stock Game", AgeRatingType.SevenPlus, "Desc", 99m, 0u, [1ul]));
        await _productService.CreateProductAsync(new ProductCreateModel("In Stock Family", AgeRatingType.SevenPlus, "Desc", 149m, 12u, [2ul]));

        var allAdmin = await _productService.GetAllAdminAsync();
        Assert.HasCount(2, allAdmin);

        var filtered = await _productService.GetAllAdminAsync(searchQuery: "Out", categoryId: 1ul);
        Assert.HasCount(1, filtered);
        Assert.AreEqual("Out of Stock Game", filtered[0].Name);

        Assert.AreEqual(1, await _productService.GetLowStockCountAsync(threshold: 5));
    }
}
