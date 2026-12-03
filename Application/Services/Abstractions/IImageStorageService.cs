namespace Application.Services.Abstractions;

/// <summary>
/// Service handling validated upload, storage, and safe deletion of product images under wwwroot.
/// </summary>
public interface IImageStorageService
{
    /// <summary>
    /// Validates and saves a single uploaded product image, returning its public URL path (e.g. "/img/products/{guid}.jpg").
    /// </summary>
    public Task<string> SaveProductImageAsync(IFormFile file, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates and saves multiple uploaded product images atomically (cleaning up partial writes on failure).
    /// </summary>
    public Task<IReadOnlyList<string>> SaveProductImagesAsync(IEnumerable<IFormFile> files, CancellationToken cancellationToken = default);

    /// <summary>
    /// Safely deletes an uploaded image if and only if it resides inside "/img/products/".
    /// Seeded static images in "/img/" and external URLs are never deleted.
    /// </summary>
    public Task<bool> DeleteProductImageAsync(string? imageUrl);
}
