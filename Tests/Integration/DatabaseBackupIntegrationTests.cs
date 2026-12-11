using System.IO.Compression;
using BusinessLogic.Options;
using BusinessLogic.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;

namespace Tests.Integration;

[TestClass]
[DoNotParallelize]
[TestCategory("Integration")]
public class DatabaseBackupIntegrationTests
{
    [ClassInitialize]
    public static async Task StartContainer(TestContext _) => await MySqlContainerFixture.StartAsync();

    [ClassCleanup]
    public static async Task StopContainer() => await MySqlContainerFixture.StopAsync();

    [TestMethod]
    public async Task BuiltInExporter_DumpsRealMySqlSchemaAndSeedDataAsValidGzipSql()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"gk-backup-int-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);

        try
        {
            var outputPath = Path.Combine(tempDir, "builtin_dump.sql.gz");

            await DatabaseBackupService.DumpWithBuiltInExporterAsync(
                MySqlContainerFixture.ConnectionString,
                "gamerskeep_test",
                outputPath,
                new DateTime(2026, 12, 11, 2, 0, 0, DateTimeKind.Utc),
                CancellationToken.None);

            Assert.IsTrue(File.Exists(outputPath));
            Assert.IsGreaterThan(0L, new FileInfo(outputPath).Length);

            string sql;
            await using (var fs = File.OpenRead(outputPath))
            await using (var gz = new GZipStream(fs, CompressionMode.Decompress))
            using (var reader = new StreamReader(gz))
            {
                sql = await reader.ReadToEndAsync();
            }

            Assert.Contains("CREATE TABLE `products`", sql);
            Assert.Contains("CREATE TABLE `categories`", sql);
            Assert.Contains("CREATE TABLE `orders`", sql);
            Assert.Contains("CREATE TABLE `reviews`", sql);
            Assert.Contains("INSERT INTO `products`", sql);
            Assert.Contains("'Catan'", sql);
            Assert.Contains("SET FOREIGN_KEY_CHECKS = 1;", sql);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [TestMethod]
    public async Task CreateBackupAsync_EndToEndMySql_CreatesCompressedBackupFile()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"gk-backup-e2e-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);

        try
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DbDevConnection"] = MySqlContainerFixture.ConnectionString
                })
                .Build();

            var env = Substitute.For<IHostEnvironment>();
            env.ContentRootPath.Returns(tempDir);

            var service = new DatabaseBackupService(
                config,
                Options.Create(new DatabaseBackupOptions
                {
                    Directory = tempDir,
                    RetentionDays = 7
                }),
                env,
                NullLogger<DatabaseBackupService>.Instance);

            var result = await service.CreateBackupAsync(CancellationToken.None);

            Assert.IsTrue(File.Exists(result.FilePath));
            Assert.IsTrue(result.FilePath.EndsWith(".sql.gz", StringComparison.OrdinalIgnoreCase));
            Assert.IsGreaterThan(0L, result.SizeBytes);
            Assert.IsNotNull(service.GetLatestBackupTimestampUtc());
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
