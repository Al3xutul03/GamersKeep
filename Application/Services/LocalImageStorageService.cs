using Application.Services.Abstractions;
using System.Text;

namespace Application.Services;

/// <summary>
/// Local filesystem implementation of <see cref="IImageStorageService"/> storing uploaded product images
/// inside <c>{WebRootPath}/img/products/</c> with extension, MIME type, size, and magic-byte verification.
/// </summary>
public class LocalImageStorageService(
    IWebHostEnvironment environment,
    ILogger<LocalImageStorageService> logger) : IImageStorageService
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    public const string PublicUrlPrefix = "/img/products/";

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/jpg", "image/png", "image/webp"
    };

    private readonly IWebHostEnvironment _environment = environment;
    private readonly ILogger<LocalImageStorageService> _logger = logger;

    /// <inheritdoc />
    public async Task<string> SaveProductImageAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length <= 0)
        {
            throw new ArgumentException("Fișierul imagine este gol sau invalid.", nameof(file));
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new InvalidOperationException("Imaginea depășește dimensiunea maximă permisă de 5 MB.");
        }

        var rawExt = Path.GetExtension(file.FileName ?? string.Empty);
        if (string.IsNullOrWhiteSpace(rawExt) || !AllowedExtensions.Contains(rawExt))
        {
            throw new InvalidOperationException("Format de fișier neacceptat. Sunt permise doar imagini JPG, PNG sau WebP.");
        }

        if (!string.IsNullOrWhiteSpace(file.ContentType) && !AllowedContentTypes.Contains(file.ContentType))
        {
            throw new InvalidOperationException("Tipul MIME al fișierului nu corespunde unei imagini acceptate.");
        }

        await using var inputStream = file.OpenReadStream();
        var header = new byte[12];
        var bytesRead = await ReadHeaderAsync(inputStream, header, cancellationToken);

        var normalizedExt = rawExt.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
            ? ".jpg"
            : rawExt.ToLowerInvariant();

        if (!HasValidMagicBytes(normalizedExt, header.AsSpan(0, bytesRead)))
        {
            throw new InvalidOperationException("Conținutul fișierului nu corespunde unei imagini valide (JPEG, PNG sau WebP).");
        }

        inputStream.Position = 0;

        var uploadDir = GetProductsUploadDirectory();
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid():N}{normalizedExt}";
        var physicalPath = Path.Combine(uploadDir, fileName);

        await using (var outputStream = new FileStream(physicalPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            await inputStream.CopyToAsync(outputStream, cancellationToken);
        }

        var publicUrl = $"{PublicUrlPrefix}{fileName}";
        _logger.LogInformation("Saved uploaded product image to {PublicUrl}.", publicUrl);
        return publicUrl;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> SaveProductImagesAsync(IEnumerable<IFormFile> files, CancellationToken cancellationToken = default)
    {
        var fileList = files?.Where(f => f != null && f.Length > 0).ToList() ?? [];
        if (fileList.Count == 0)
        {
            return [];
        }

        var savedUrls = new List<string>(fileList.Count);
        try
        {
            foreach (var file in fileList)
            {
                var url = await SaveProductImageAsync(file, cancellationToken);
                savedUrls.Add(url);
            }
            return savedUrls;
        }
        catch
        {
            foreach (var url in savedUrls)
            {
                await DeleteProductImageAsync(url);
            }
            throw;
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteProductImageAsync(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return Task.FromResult(false);
        }

        var trimmed = imageUrl.Trim().Replace('\\', '/');
        if (!trimmed.StartsWith(PublicUrlPrefix, StringComparison.OrdinalIgnoreCase))
        {
            // Never delete seeded images in /img/ or external URLs.
            return Task.FromResult(false);
        }

        var fileName = trimmed[PublicUrlPrefix.Length..];
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Contains("..", StringComparison.Ordinal) ||
            fileName.IndexOfAny(['/', '\\']) >= 0 ||
            !string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal))
        {
            return Task.FromResult(false);
        }

        var uploadDir = Path.GetFullPath(GetProductsUploadDirectory());
        var candidatePath = Path.GetFullPath(Path.Combine(uploadDir, fileName));
        var expectedPrefix = uploadDir.EndsWith(Path.DirectorySeparatorChar)
            ? uploadDir
            : uploadDir + Path.DirectorySeparatorChar;

        if (!candidatePath.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(false);
        }

        if (!File.Exists(candidatePath))
        {
            return Task.FromResult(false);
        }

        try
        {
            File.Delete(candidatePath);
            _logger.LogInformation("Deleted uploaded product image {ImageUrl}.", imageUrl);
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete uploaded product image {ImageUrl}.", imageUrl);
            return Task.FromResult(false);
        }
    }

    private string GetProductsUploadDirectory()
    {
        var webRoot = !string.IsNullOrWhiteSpace(_environment.WebRootPath)
            ? _environment.WebRootPath
            : Path.Combine(_environment.ContentRootPath, "wwwroot");

        return Path.Combine(webRoot, "img", "products");
    }

    private static async Task<int> ReadHeaderAsync(Stream stream, byte[] buffer, CancellationToken cancellationToken)
    {
        var totalRead = 0;
        while (totalRead < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(totalRead, buffer.Length - totalRead), cancellationToken);
            if (read == 0)
            {
                break;
            }
            totalRead += read;
        }
        return totalRead;
    }

    private static bool HasValidMagicBytes(string normalizedExt, ReadOnlySpan<byte> header)
    {
        return normalizedExt switch
        {
            ".jpg" => header.Length >= 3 &&
                      header[0] == 0xFF &&
                      header[1] == 0xD8 &&
                      header[2] == 0xFF,

            ".png" => header.Length >= 8 &&
                      header[0] == 0x89 &&
                      header[1] == 0x50 &&
                      header[2] == 0x4E &&
                      header[3] == 0x47 &&
                      header[4] == 0x0D &&
                      header[5] == 0x0A &&
                      header[6] == 0x1A &&
                      header[7] == 0x0A,

            ".webp" => header.Length >= 12 &&
                       Encoding.ASCII.GetString(header[..4]) == "RIFF" &&
                       Encoding.ASCII.GetString(header.Slice(8, 4)) == "WEBP",

            _ => false
        };
    }
}
