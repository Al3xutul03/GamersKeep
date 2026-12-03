using Repository.Entity;
using Repository.Repositories.Generic;

namespace Repository.Repositories.Abstractions;

/// <summary>
/// ProductCategory repository interface for product-category relationship information from the database.
/// </summary>
public interface IProductCategoryRepository : IBaseRepository<(ulong ProductId, ulong CategoryId), ProductCategory>
{
    /// <summary>
    /// Removes all product-category links referencing the specified category ID.
    /// </summary>
    public Task RemoveByCategoryIdAsync(ulong categoryId);
}
