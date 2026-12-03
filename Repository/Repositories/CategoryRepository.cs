using Microsoft.EntityFrameworkCore;
using Repository.Entity;
using Repository.Repositories.Abstractions;
using Repository.Repositories.Generic;

namespace Repository.Repositories;

/// <summary>
/// Category repository implementation for all category information.
/// </summary>
/// <param name="context">The database context to use.</param>
public class CategoryRepository(DbContext context) : BaseRepository<ulong, Category>(context, "Id"), ICategoryRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetAllActiveAsync()
    {
        return await _dbSet
            .Include(c => c.Products)
                .ThenInclude(pc => pc.Product)
            .Where(c => c.DeletedAt == null)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Category?> GetBySlugAsync(string slug)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        return await _dbSet
            .FirstOrDefaultAsync(c => c.DeletedAt == null && c.Slug == normalized);
    }

    /// <inheritdoc />
    public async Task<bool> SlugExistsAsync(string slug, ulong? excludeId = null)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        return await _dbSet.AnyAsync(c =>
            c.Slug == normalized &&
            (!excludeId.HasValue || c.Id != excludeId.Value));
    }
}
