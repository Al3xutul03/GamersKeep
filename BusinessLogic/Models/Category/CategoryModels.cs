namespace BusinessLogic.Models.Category;

/// <summary>
/// Read model representing a product category and its active product count.
/// </summary>
public record CategoryDto(
    ulong Id,
    string Name,
    string Slug,
    string Description,
    int ProductCount);

/// <summary>
/// Data transfer object for creating a new category.
/// </summary>
public record CategoryCreateModel(
    string Name,
    string Description,
    string? Slug = null);

/// <summary>
/// Data transfer object for updating an existing category.
/// </summary>
public record CategoryUpdateModel(
    ulong Id,
    string Name,
    string Description,
    string? Slug = null);
