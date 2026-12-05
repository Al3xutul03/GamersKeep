using BusinessLogic.Models;
using BusinessLogic.Models.Product;
using BusinessLogic.Services.Generic;
using Repository.Entity;

namespace BusinessLogic.Services.Abstractions;

/// <summary>
/// Product service interface for storefront queries and administrative product CRUD.
/// </summary>
public interface IProductService
    : IBaseService<ulong, Product, ProductReadModel, ProductCreateModel, ProductUpdateModel>
{
    /// <summary>
    /// Retrieves the total number of pages available based on the provided page size and search filter.
    /// </summary>
    public Task<ulong> GetNoPages(ulong page_size, SearchFilterModel filter);

    /// <summary>
    /// Retrieves a paginated list of product listings based on the provided page number, page size, and search filter.
    /// </summary>
    public Task<ICollection<ProductListingModel>> GetProductListingsAsync(ulong page_no, ulong page_size, SearchFilterModel filter);

    public Task<IReadOnlyList<ProductListingModel>> GetRecommendationsAsync(ulong productId, int count = 8);

    /// <summary>
    /// Retrieves all non-deleted products for the admin panel (including out-of-stock items), optionally filtered by search query and category ID.
    /// </summary>
    public Task<IReadOnlyList<ProductListingModel>> GetAllAdminAsync(string? searchQuery = null, ulong? categoryId = null);

    /// <summary>
    /// Counts non-deleted products whose stock is at or below the specified threshold.
    /// </summary>
    public Task<int> GetLowStockCountAsync(uint threshold = 5);

    /// <summary>
    /// Creates a new product along with its categories and image URLs, returning the created product's ID.
    /// </summary>
    public Task<ulong> CreateProductAsync(ProductCreateModel createModel);

    /// <summary>
    /// Updates an existing product and reconciles its categories and image URLs in-place, returning any image URLs that were removed.
    /// </summary>
    public Task<IReadOnlyList<string>> UpdateProductAsync(ProductUpdateModel updateModel);

    /// <summary>
    /// Soft-deletes a product (preserving historical order items), cleans up cart/wishlist entries, and returns its former image URLs for file cleanup.
    /// </summary>
    public Task<IReadOnlyList<string>> DeleteProductAsync(ulong id);
}
