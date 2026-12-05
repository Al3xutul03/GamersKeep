using AutoMapper;
using BusinessLogic.Enums.Types;
using BusinessLogic.Models;
using BusinessLogic.Models.Product;
using BusinessLogic.Services.Abstractions;
using BusinessLogic.Services.Generic;
using Microsoft.EntityFrameworkCore;
using Repository.Entity;
using Repository.Enums.Behaviours;
using Repository.Repositories.Abstractions;
using System.Linq.Expressions;

namespace BusinessLogic.Services;

public class ProductService(
    IMapper mapper,
    IProductRepository productRepository,
    ICartEntryRepository? cartEntryRepository = null,
    IWishlistRepository? wishlistRepository = null)
    : BaseService<ulong, Product, ProductReadModel, ProductCreateModel, ProductUpdateModel>(mapper, productRepository), IProductService
{
    private readonly ICartEntryRepository? _cartEntryRepository = cartEntryRepository;
    private readonly IWishlistRepository? _wishlistRepository = wishlistRepository;
    private IProductRepository ProductRepository => (IProductRepository)_repository;

    public override async Task<ProductReadModel?> GetByIdAsync(ulong id)
    {
        var product = await ProductRepository.GetByIdAsync(id, IncludeBehaviour.GivenIncludes, q =>
            q.Include(p => p.Images)
             .Include(p => p.Categories)
                .ThenInclude(pc => pc.Category)
             .Include(p => p.Reviews));

        if (product == null || product.DeletedAt != null)
        {
            return null;
        }

        return _mapper.Map<ProductReadModel>(product);
    }

    public override async Task<IEnumerable<ProductReadModel>> GetAllAsync()
    {
        var products = await ProductRepository.GetAllAsync(IncludeBehaviour.GivenIncludes, q =>
            q.Include(p => p.Images)
             .Include(p => p.Categories)
                .ThenInclude(pc => pc.Category)
             .Include(p => p.Reviews)
             .Where(p => p.DeletedAt == null));

        return _mapper.Map<IEnumerable<ProductReadModel>>(products);
    }

    public async Task<IReadOnlyList<ProductListingModel>> GetAllAdminAsync(string? searchQuery = null, ulong? categoryId = null)
    {
        var trimmedQuery = searchQuery?.Trim();
        var products = await ProductRepository.GetAllAsync(IncludeBehaviour.GivenIncludes, q =>
            q.Include(p => p.Images)
             .Include(p => p.Categories)
                .ThenInclude(pc => pc.Category)
             .Include(p => p.Reviews)
             .Where(p => p.DeletedAt == null &&
                         (string.IsNullOrEmpty(trimmedQuery) || p.Name.Contains(trimmedQuery)) &&
                         (!categoryId.HasValue || p.Categories.Any(pc => pc.DeletedAt == null && pc.CategoryId == categoryId.Value)))
             .OrderByDescending(p => p.Id));

        return products.Select(p => _mapper.Map<ProductListingModel>(p)).ToList();
    }

    public async Task<int> GetLowStockCountAsync(uint threshold = 5)
    {
        var count = await ProductRepository.GetNoProductsAsync(q =>
            q.Where(p => p.DeletedAt == null && p.Stock <= threshold));
        return (int)count;
    }

    public override async Task CreateAsync(ProductCreateModel entityCreateModel)
    {
        await CreateProductAsync(entityCreateModel);
    }

    public async Task<ulong> CreateProductAsync(ProductCreateModel createModel)
    {
        ValidateProductInput(createModel.Name, createModel.Description, createModel.Price);

        var now = DateTime.UtcNow;
        var categoryIds = (createModel.CategoryIds ?? []).Distinct().ToList();
        var imageUrls = NormalizeImageUrls(createModel.Images);

        var entity = new Product
        {
            Name = createModel.Name.Trim(),
            AgeRating = createModel.AgeRating,
            Description = createModel.Description.Trim(),
            Price = decimal.Round(createModel.Price, 2, MidpointRounding.AwayFromZero),
            Stock = createModel.Stock,
            CreatedAt = now,
            UpdatedAt = now,
            Categories = categoryIds.Select(catId => new ProductCategory
            {
                CategoryId = catId,
                CreatedAt = now,
                UpdatedAt = now
            }).ToList(),
            Images = imageUrls.Select(url => new ProductImage
            {
                ImageUrl = url,
                CreatedAt = now,
                UpdatedAt = now
            }).ToList()
        };

        await ProductRepository.AddAsync(entity);
        await ProductRepository.SaveAsync();
        return entity.Id;
    }

    public override async Task UpdateAsync(ProductUpdateModel updateModel)
    {
        await UpdateProductAsync(updateModel);
    }

    public async Task<IReadOnlyList<string>> UpdateProductAsync(ProductUpdateModel updateModel)
    {
        ValidateProductInput(updateModel.Name, updateModel.Description, updateModel.Price);

        var product = await ProductRepository.GetByIdAsync(
            updateModel.Id,
            IncludeBehaviour.GivenIncludes,
            q => q.Include(p => p.Categories).Include(p => p.Images));

        if (product == null || product.DeletedAt != null)
        {
            throw new KeyNotFoundException($"Produsul #{updateModel.Id} nu a fost găsit.");
        }

        var now = DateTime.UtcNow;
        product.Name = updateModel.Name.Trim();
        product.AgeRating = updateModel.AgeRating;
        product.Description = updateModel.Description.Trim();
        product.Price = decimal.Round(updateModel.Price, 2, MidpointRounding.AwayFromZero);
        product.Stock = updateModel.Stock;
        product.UpdatedAt = now;

        // Reconcile categories in-place on the tracked entity
        var desiredCategoryIds = (updateModel.CategoryIds ?? []).Distinct().ToHashSet();
        var categoriesToRemove = product.Categories
            .Where(pc => !desiredCategoryIds.Contains(pc.CategoryId))
            .ToList();

        foreach (var pc in categoriesToRemove)
        {
            product.Categories.Remove(pc);
        }

        var existingCategoryIds = product.Categories.Select(pc => pc.CategoryId).ToHashSet();
        foreach (var catId in desiredCategoryIds.Where(id => !existingCategoryIds.Contains(id)))
        {
            product.Categories.Add(new ProductCategory
            {
                ProductId = product.Id,
                CategoryId = catId,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        // Reconcile images in-place on the tracked entity
        var desiredImageUrls = NormalizeImageUrls(updateModel.Images);
        var desiredImageSet = desiredImageUrls.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var imagesToRemove = product.Images
            .Where(pi => !desiredImageSet.Contains(pi.ImageUrl))
            .ToList();

        var removedUrls = imagesToRemove.Select(pi => pi.ImageUrl).ToList();
        foreach (var pi in imagesToRemove)
        {
            product.Images.Remove(pi);
        }

        var existingImageSet = product.Images
            .Select(pi => pi.ImageUrl)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var url in desiredImageUrls.Where(u => !existingImageSet.Contains(u)))
        {
            product.Images.Add(new ProductImage
            {
                ProductId = product.Id,
                ImageUrl = url,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        await ProductRepository.SaveAsync();
        return removedUrls;
    }

    public override async Task DeleteAsync(ulong id)
    {
        await DeleteProductAsync(id);
    }

    public async Task<IReadOnlyList<string>> DeleteProductAsync(ulong id)
    {
        var product = await ProductRepository.GetByIdAsync(
            id,
            IncludeBehaviour.GivenIncludes,
            q => q.Include(p => p.Images).Include(p => p.Categories));

        if (product == null || product.DeletedAt != null)
        {
            throw new KeyNotFoundException($"Produsul #{id} nu a fost găsit.");
        }

        var formerImages = product.Images.Select(pi => pi.ImageUrl).ToList();
        product.Images.Clear();
        product.Categories.Clear();

        if (_cartEntryRepository != null)
        {
            await _cartEntryRepository.RemoveByProductIdAsync(id);
        }

        if (_wishlistRepository != null)
        {
            await _wishlistRepository.RemoveByProductIdAsync(id);
        }

        var now = DateTime.UtcNow;
        product.DeletedAt = now;
        product.UpdatedAt = now;

        await ProductRepository.SaveAsync();
        return formerImages;
    }

    public async Task<ulong> GetNoPages(ulong page_size, SearchFilterModel filter)
    {
        var count = await ProductRepository.GetNoPagesAsync(page_size, q =>
            q.Include(p => p.Images)
             .Include(p => p.Categories)
                .ThenInclude(pc => pc.Category)
             .Where(CreateFilterExpression(filter)));
        return count;
    }

    public async Task<ICollection<ProductListingModel>> GetProductListingsAsync(ulong page_no, ulong page_size, SearchFilterModel filter)
    {
        var products = await ProductRepository.GetProductPageAsync(page_no, page_size, IncludeBehaviour.GivenIncludes, q =>
            q.Include(p => p.Images)
             .Include(p => p.Categories)
                .ThenInclude(pc => pc.Category)
             .Include(p => p.Reviews)
             .Where(CreateFilterExpression(filter)));

        products = filter.SortBy switch
        {
            SortByType.Name => filter.SortDescending ? products.OrderByDescending(p => p.Name) : products.OrderBy(p => p.Name),
            SortByType.Price => filter.SortDescending ? products.OrderByDescending(p => p.Price) : products.OrderBy(p => p.Price),
            SortByType.Date => filter.SortDescending ? products.OrderByDescending(p => p.CreatedAt) : products.OrderBy(p => p.CreatedAt),
            SortByType.Rating => filter.SortDescending
                ? products.OrderByDescending(GetVisibleAverageRating).ThenByDescending(GetVisibleReviewCount)
                : products.OrderBy(GetVisibleAverageRating).ThenBy(GetVisibleReviewCount),
            _ => products
        };

        return [.. products.Select(p => _mapper.Map<ProductListingModel>(p))];
    }

    private static double GetVisibleAverageRating(Product product)
    {
        var visible = product.Reviews?.Where(r => !r.IsHidden).ToList();
        return visible is { Count: > 0 }
            ? visible.Average(r => r.Rating)
            : 0.0;
    }

    private static int GetVisibleReviewCount(Product product)
    {
        return product.Reviews?.Count(r => !r.IsHidden) ?? 0;
    }

    public async Task<IReadOnlyList<ProductListingModel>> GetRecommendationsAsync(ulong productId, int count = 8)
    {
        if (count <= 0)
        {
            return [];
        }

        var current = await ProductRepository.GetByIdAsync(productId, IncludeBehaviour.GivenIncludes, q =>
            q.Include(p => p.Categories));

        if (current == null || current.DeletedAt != null)
        {
            return [];
        }

        var categoryIds = current.Categories
            .Where(c => c.DeletedAt == null)
            .Select(c => c.CategoryId)
            .ToHashSet();

        var candidates = await ProductRepository.GetAllAsync(IncludeBehaviour.GivenIncludes, q =>
            q.Include(p => p.Images)
             .Include(p => p.Categories)
                .ThenInclude(pc => pc.Category)
             .Include(p => p.Reviews)
             .Where(p => p.Id != productId && p.DeletedAt == null && p.Stock > 0));

        var currentBaseName = BaseName(current.Name);

        return candidates
            .Where(p => BaseName(p.Name) != currentBaseName)
            .OrderByDescending(p => p.Categories.Count(c => c.DeletedAt == null && categoryIds.Contains(c.CategoryId)))
            .ThenBy(p => Math.Abs(p.Price - current.Price))
            .ThenBy(p => p.Id)
            .DistinctBy(p => BaseName(p.Name))
            .Take(count)
            .Select(p => _mapper.Map<ProductListingModel>(p))
            .ToList();
    }

    private static string BaseName(string name) => name.Split(" – ")[0];

    private static void ValidateProductInput(string? name, string? description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Numele produsului este obligatoriu.", nameof(name));
        }

        if (name.Trim().Length > 255)
        {
            throw new ArgumentException("Numele produsului nu poate depăși 255 de caractere.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Descrierea produsului este obligatorie.", nameof(description));
        }

        if (price < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Prețul produsului nu poate fi negativ.");
        }
    }

    private static List<string> NormalizeImageUrls(ICollection<string>? images)
    {
        if (images == null || images.Count == 0)
        {
            return [];
        }

        return images
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select(u => u.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static Expression<Func<Product, bool>> CreateFilterExpression(SearchFilterModel filter)
    {
        var normalizedSlug = string.IsNullOrWhiteSpace(filter.CategorySlug)
            ? null
            : CategoryService.GenerateSlug(filter.CategorySlug);

        return p => p.DeletedAt == null &&
                    (string.IsNullOrEmpty(filter.SearchQuery) || p.Name.Contains(filter.SearchQuery)) &&
                    (!filter.AgeRating.HasValue || p.AgeRating == filter.AgeRating.Value) &&
                    (!filter.CategoryId.HasValue || p.Categories.Any(c =>
                        c.DeletedAt == null &&
                        c.CategoryId == filter.CategoryId.Value &&
                        (c.Category == null || c.Category.DeletedAt == null))) &&
                    (normalizedSlug == null || p.Categories.Any(c =>
                        c.DeletedAt == null &&
                        c.Category != null &&
                        c.Category.DeletedAt == null &&
                        c.Category.Slug == normalizedSlug)) &&
                    (!filter.MinPrice.HasValue || p.Price >= filter.MinPrice.Value) &&
                    (!filter.MaxPrice.HasValue || p.Price <= filter.MaxPrice.Value) &&
                    (filter.IncludeOutOfStock || p.Stock > 0);
    }
}
