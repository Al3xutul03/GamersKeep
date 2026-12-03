using Microsoft.EntityFrameworkCore;
using Repository.Entity;
using Repository.Repositories.Abstractions;
using Repository.Repositories.Generic;

namespace Repository.Repositories;

/// <summary>
/// ProductCategory repository implementation for all product-category relationship information.
/// </summary>
/// <param name="context">The database context to use.</param>
public class ProductCategoryRepository(DbContext context)
    : BaseRepository<(ulong ProductId, ulong CategoryId), ProductCategory>(context, "ProductId", "CategoryId"), IProductCategoryRepository
{
    /// <inheritdoc />
    public async Task RemoveByCategoryIdAsync(ulong categoryId)
    {
        var links = await _dbSet.Where(pc => pc.CategoryId == categoryId).ToListAsync();
        if (links.Count > 0)
        {
            _dbSet.RemoveRange(links);
        }
    }
}
