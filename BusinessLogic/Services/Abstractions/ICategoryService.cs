using BusinessLogic.Models.Category;

namespace BusinessLogic.Services.Abstractions;

/// <summary>
/// Service managing dynamic product categories (CRUD, slug normalization, and soft-deletion).
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Retrieves all active (non-deleted) categories ordered alphabetically, including active product counts.
    /// </summary>
    public Task<IReadOnlyList<CategoryDto>> GetAllActiveAsync();

    /// <summary>
    /// Retrieves an active category by its primary key.
    /// </summary>
    public Task<CategoryDto?> GetByIdAsync(ulong id);

    /// <summary>
    /// Retrieves an active category by its URL slug.
    /// </summary>
    public Task<CategoryDto?> GetBySlugAsync(string slug);

    /// <summary>
    /// Creates a new category with a normalized unique slug.
    /// </summary>
    public Task<CategoryDto> CreateAsync(CategoryCreateModel model);

    /// <summary>
    /// Updates an existing active category's name, slug, and description.
    /// Returns <c>null</c> if the category does not exist or was deleted.
    /// </summary>
    public Task<CategoryDto?> UpdateAsync(CategoryUpdateModel model);

    /// <summary>
    /// Soft-deletes a category and detaches its product associations so it no longer appears in storefront filters.
    /// Returns <c>false</c> if the category was not found or already deleted.
    /// </summary>
    public Task<bool> DeleteAsync(ulong id);
}
