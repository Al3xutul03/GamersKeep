using AutoMapper;
using BusinessLogic.Mapper;
using BusinessLogic.Models.Category;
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
public class CategoryServiceTests
{
    private AppDbContext _context = null!;
    private CategoryService _categoryService = null!;

    [TestInitialize]
    public void Setup()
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

        _categoryService = new CategoryService(
            new CategoryRepository(_context),
            new ProductCategoryRepository(_context),
            mapper);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public async Task CreateAsync_GeneratesNormalizedSlugAndPersists()
    {
        var created = await _categoryService.CreateAsync(new CategoryCreateModel(
            "Jocuri de Societăți & Zaruri",
            "Jocuri clasice și accesorii cu zaruri."));

        Assert.IsGreaterThan(0ul, created.Id);
        Assert.AreEqual("Jocuri de Societăți & Zaruri", created.Name);
        Assert.AreEqual("jocuri-de-societati-and-zaruri", created.Slug);
        Assert.AreEqual(0, created.ProductCount);
    }

    [TestMethod]
    public async Task CreateAsync_DuplicateActiveName_ThrowsInvalidOperationException()
    {
        await _categoryService.CreateAsync(new CategoryCreateModel("Strategy", "Tactical games"));

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _categoryService.CreateAsync(new CategoryCreateModel("strategy", "Duplicate")));
    }

    [TestMethod]
    public async Task UpdateAsync_ModifiesNameSlugAndDescription()
    {
        var created = await _categoryService.CreateAsync(new CategoryCreateModel("Old Name", "Old desc"));

        var updated = await _categoryService.UpdateAsync(new CategoryUpdateModel(
            created.Id,
            "New Name",
            "Updated description",
            "custom-slug"));

        Assert.IsNotNull(updated);
        Assert.AreEqual("New Name", updated!.Name);
        Assert.AreEqual("custom-slug", updated.Slug);
        Assert.AreEqual("Updated description", updated.Description);
    }

    [TestMethod]
    public async Task DeleteAsync_SoftDeletesAndDetachesProductLinks_AndAllowsRecreatingWithUniqueSlug()
    {
        var now = DateTime.UtcNow;
        var created = await _categoryService.CreateAsync(new CategoryCreateModel("Deckbuilders", "Card drafting games"));

        var product = new Product
        {
            Id = 1,
            Name = "Dominion",
            AgeRating = AgeRatingType.TwelvePlus,
            Description = "Deckbuilding classic",
            Price = 180m,
            Stock = 5,
            CreatedAt = now,
            UpdatedAt = now
        };
        _context.Products.Add(product);
        _context.ProductCategories.Add(new ProductCategory
        {
            ProductId = 1,
            CategoryId = created.Id,
            CreatedAt = now,
            UpdatedAt = now
        });
        await _context.SaveChangesAsync();

        var activeBefore = await _categoryService.GetAllActiveAsync();
        Assert.HasCount(1, activeBefore);
        Assert.AreEqual(1, activeBefore[0].ProductCount);

        var deleted = await _categoryService.DeleteAsync(created.Id);
        Assert.IsTrue(deleted);

        Assert.IsNull(await _categoryService.GetByIdAsync(created.Id));
        Assert.IsNull(await _categoryService.GetBySlugAsync("deckbuilders"));
        Assert.HasCount(0, await _categoryService.GetAllActiveAsync());
        Assert.AreEqual(0, await _context.ProductCategories.CountAsync());

        // Recreating with the same name succeeds and avoids DB unique slug collision via suffix
        var recreated = await _categoryService.CreateAsync(new CategoryCreateModel("Deckbuilders", "Re-added category"));
        Assert.AreEqual("deckbuilders-2", recreated.Slug);
    }
}
