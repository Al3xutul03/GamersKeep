using Repository.Entity;
using Repository.Repositories.Generic;

namespace Repository.Repositories.Abstractions;

/// <summary>
/// Category repository interface for category information from the database.
/// </summary>
public interface ICategoryRepository : IBaseRepository<ulong, Category>
{
    /// <summary>
    /// Retrieves all non-deleted categories ordered by name, including their product associations.
    /// </summary>
    public Task<IReadOnlyList<Category>> GetAllActiveAsync();

    /// <summary>
    /// Retrieves a non-deleted category by its URL slug.
    /// </summary>
    public Task<Category?> GetBySlugAsync(string slug);

    /// <summary>
    /// Checks whether a slug is already used by any category (including soft-deleted rows due to unique DB constraint),
    /// optionally excluding a category ID being updated.
    /// </summary>
    public Task<bool> SlugExistsAsync(string slug, ulong? excludeId = null);
}
