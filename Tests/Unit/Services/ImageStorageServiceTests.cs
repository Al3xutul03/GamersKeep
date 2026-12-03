using Application.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System.Text;

namespace Tests.Unit.Services;

[TestClass]
[TestCategory("Unit")]
public class ImageStorageServiceTests
{
    private string _tempWebRoot = null!;
    private LocalImageStorageService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _tempWebRoot = Path.Combine(Path.GetTempPath(), "gk_img_tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(_tempWebRoot, "img"));

        var env = Substitute.For<IWebHostEnvironment>();
        env.WebRootPath.Returns(_tempWebRoot);
        env.ContentRootPath.Returns(_tempWebRoot);

        _service = new LocalImageStorageService(env, NullLogger<LocalImageStorageService>.Instance);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_tempWebRoot))
        {
            Directory.Delete(_tempWebRoot, recursive: true);
        }
    }

    private static IFormFile CreateFormFile(byte[] content, string fileName, string contentType)
    {
        var stream = new MemoryStream(content);
        return new FormFile(stream, 0, content.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
    }

    [TestMethod]
    public async Task SaveProductImageAsync_ValidJpegPngWebp_SavesFilesUnderProductsFolder()
    {
        var jpegBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46, 0x00, 0x01 };
        var pngBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D };
        var webpBytes = Encoding.ASCII.GetBytes("RIFF\x24\x00\x00\x00WEBP");

        var jpegUrl = await _service.SaveProductImageAsync(CreateFormFile(jpegBytes, "box.jpeg", "image/jpeg"));
        var pngUrl = await _service.SaveProductImageAsync(CreateFormFile(pngBytes, "board.png", "image/png"));
        var webpUrl = await _service.SaveProductImageAsync(CreateFormFile(webpBytes, "mini.webp", "image/webp"));

        Assert.StartsWith("/img/products/", jpegUrl);
        Assert.EndsWith(".jpg", jpegUrl);
        Assert.StartsWith("/img/products/", pngUrl);
        Assert.StartsWith("/img/products/", webpUrl);

        Assert.IsTrue(File.Exists(Path.Combine(_tempWebRoot, jpegUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar))));
        Assert.IsTrue(File.Exists(Path.Combine(_tempWebRoot, pngUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar))));
        Assert.IsTrue(File.Exists(Path.Combine(_tempWebRoot, webpUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar))));
    }

    [TestMethod]
    public async Task SaveProductImageAsync_RejectsSpoofedMagicBytesOversizedAndBadExtensions()
    {
        // Spoofed JPEG (plain text pretending to be .jpg)
        var spoofed = CreateFormFile(Encoding.UTF8.GetBytes("<script>alert(1)</script>"), "evil.jpg", "image/jpeg");
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => _service.SaveProductImageAsync(spoofed));

        // Disallowed extension
        var badExt = CreateFormFile(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, "script.svg", "image/svg+xml");
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => _service.SaveProductImageAsync(badExt));

        // Oversized (> 5 MB)
        var oversizedBytes = new byte[LocalImageStorageService.MaxFileSizeBytes + 1];
        oversizedBytes[0] = 0xFF;
        oversizedBytes[1] = 0xD8;
        oversizedBytes[2] = 0xFF;
        var oversized = CreateFormFile(oversizedBytes, "huge.jpg", "image/jpeg");
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => _service.SaveProductImageAsync(oversized));
    }

    [TestMethod]
    public async Task SaveProductImagesAsync_RollsBackSavedFilesWhenSecondFileIsInvalid()
    {
        var validJpeg = CreateFormFile(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x01, 0x02 }, "ok.jpg", "image/jpeg");
        var spoofedPng = CreateFormFile(Encoding.UTF8.GetBytes("not-a-png-file"), "bad.png", "image/png");

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.SaveProductImagesAsync([validJpeg, spoofedPng]));

        var productsDir = Path.Combine(_tempWebRoot, "img", "products");
        var remaining = Directory.Exists(productsDir) ? Directory.GetFiles(productsDir) : [];
        Assert.HasCount(0, remaining);
    }

    [TestMethod]
    public async Task DeleteProductImageAsync_DeletesOnlyUploadedFilesAndBlocksTraversalOrSeededAssets()
    {
        var seededPath = Path.Combine(_tempWebRoot, "img", "Catan.jpg");
        await File.WriteAllBytesAsync(seededPath, [0xFF, 0xD8, 0xFF]);

        var jpegBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
        var uploadedUrl = await _service.SaveProductImageAsync(CreateFormFile(jpegBytes, "custom.jpg", "image/jpeg"));

        // Refuses seeded asset and traversal attempts
        Assert.IsFalse(await _service.DeleteProductImageAsync("/img/Catan.jpg"));
        Assert.IsFalse(await _service.DeleteProductImageAsync("/img/products/../Catan.jpg"));
        Assert.IsFalse(await _service.DeleteProductImageAsync("https://example.com/pic.jpg"));
        Assert.IsTrue(File.Exists(seededPath));

        // Deletes uploaded product image
        Assert.IsTrue(await _service.DeleteProductImageAsync(uploadedUrl));
        var physicalUploaded = Path.Combine(_tempWebRoot, uploadedUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        Assert.IsFalse(File.Exists(physicalUploaded));
    }
}
