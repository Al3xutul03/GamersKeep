using BusinessLogic.Options;
using BusinessLogic.Services;
using BusinessLogic.Services.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;

namespace Tests.Unit.Services;

[TestClass]
[TestCategory("Unit")]
public class DatabaseBackupWorkerTests
{
    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    [TestMethod]
    public void ComputeDelayUntilNextRun_SchedulesSameDayOrNextDayCorrectly()
    {
        var beforeTarget = new DateTime(2026, 12, 11, 1, 15, 0, DateTimeKind.Utc);
        Assert.AreEqual(
            TimeSpan.FromMinutes(45),
            DatabaseBackupWorker.ComputeDelayUntilNextRun(beforeTarget, "02:00"));

        var exactTarget = new DateTime(2026, 12, 11, 2, 0, 0, DateTimeKind.Utc);
        Assert.AreEqual(
            TimeSpan.FromHours(24),
            DatabaseBackupWorker.ComputeDelayUntilNextRun(exactTarget, "02:00"));

        var afterTarget = new DateTime(2026, 12, 11, 14, 30, 0, DateTimeKind.Utc);
        Assert.AreEqual(
            TimeSpan.FromHours(11.5),
            DatabaseBackupWorker.ComputeDelayUntilNextRun(afterTarget, "02:00"));

        // Invalid time falls back to 02:00 UTC
        Assert.AreEqual(
            TimeSpan.FromMinutes(45),
            DatabaseBackupWorker.ComputeDelayUntilNextRun(beforeTarget, "not-a-time"));
    }

    [TestMethod]
    public async Task Worker_WhenDisabled_DoesNotTriggerBackup()
    {
        var service = Substitute.For<IDatabaseBackupService>();
        var opts = Options.Create(new DatabaseBackupOptions { Enabled = false });
        var worker = new DatabaseBackupWorker(service, opts, NullLogger<DatabaseBackupWorker>.Instance);

        await worker.StartAsync(CancellationToken.None);
        await Task.Delay(50);
        await worker.StopAsync(CancellationToken.None);

        await service.DidNotReceive().CreateBackupAsync(Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Worker_RunOnStartupIfStale_RunsWhenNoPriorBackupAndPrunes()
    {
        var service = Substitute.For<IDatabaseBackupService>();
        var backupCompleted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        service.GetBackupDirectory().Returns("/backups");
        service.GetLatestBackupTimestampUtc().Returns((DateTime?)null);
        service.CreateBackupAsync(Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                backupCompleted.TrySetResult();
                return Task.FromResult(new DatabaseBackupResult("/backups/db.sql.gz", 512, DateTime.UtcNow, "built-in"));
            });

        var opts = Options.Create(new DatabaseBackupOptions
        {
            Enabled = true,
            DailyTimeUtc = "23:59",
            RunOnStartupIfStale = true
        });

        var fixedTime = new FixedTimeProvider(new DateTimeOffset(2026, 12, 11, 10, 0, 0, TimeSpan.Zero));
        var worker = new DatabaseBackupWorker(service, opts, NullLogger<DatabaseBackupWorker>.Instance, fixedTime);

        await worker.StartAsync(CancellationToken.None);
        var done = await Task.WhenAny(backupCompleted.Task, Task.Delay(TimeSpan.FromSeconds(3)));
        await worker.StopAsync(CancellationToken.None);

        Assert.AreSame(backupCompleted.Task, done);
        await service.Received(1).CreateBackupAsync(Arg.Any<CancellationToken>());
        service.Received(1).PruneOldBackups();
    }

    [TestMethod]
    public async Task Worker_RunOnStartupIfStale_SkipsWhenRecentBackupExists()
    {
        var now = new DateTimeOffset(2026, 12, 11, 10, 0, 0, TimeSpan.Zero);
        var service = Substitute.For<IDatabaseBackupService>();
        service.GetBackupDirectory().Returns("/backups");
        service.GetLatestBackupTimestampUtc().Returns(now.UtcDateTime.AddHours(-3));

        var opts = Options.Create(new DatabaseBackupOptions
        {
            Enabled = true,
            DailyTimeUtc = "23:59",
            RunOnStartupIfStale = true
        });

        var worker = new DatabaseBackupWorker(
            service,
            opts,
            NullLogger<DatabaseBackupWorker>.Instance,
            new FixedTimeProvider(now));

        await worker.StartAsync(CancellationToken.None);
        await Task.Delay(100);
        await worker.StopAsync(CancellationToken.None);

        await service.DidNotReceive().CreateBackupAsync(Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Worker_SurvivesBackupExceptionWithoutCrashing()
    {
        var service = Substitute.For<IDatabaseBackupService>();
        service.CreateBackupAsync(Arg.Any<CancellationToken>())
            .Returns<Task<DatabaseBackupResult>>(_ => throw new InvalidOperationException("Simulated DB down"));

        var worker = new DatabaseBackupWorker(
            service,
            Options.Create(new DatabaseBackupOptions()),
            NullLogger<DatabaseBackupWorker>.Instance);

        await worker.RunBackupAndPruneSafeAsync(CancellationToken.None);

        await service.Received(1).CreateBackupAsync(Arg.Any<CancellationToken>());
        service.DidNotReceive().PruneOldBackups();
    }

    [TestMethod]
    public void PruneOldBackups_DeletesOnlyExpiredSqlGzFiles()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"gk-backup-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);

        try
        {
            var now = new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);
            var oldBackup = Path.Combine(tempDir, "gamerskeep_20261201_020000.sql.gz");
            var freshBackup = Path.Combine(tempDir, "gamerskeep_20261210_020000.sql.gz");
            var unrelatedFile = Path.Combine(tempDir, "notes.txt");

            File.WriteAllText(oldBackup, "old");
            File.WriteAllText(freshBackup, "fresh");
            File.WriteAllText(unrelatedFile, "keep");

            File.SetLastWriteTimeUtc(oldBackup, now.UtcDateTime.AddDays(-10));
            File.SetLastWriteTimeUtc(freshBackup, now.UtcDateTime.AddDays(-1));
            File.SetLastWriteTimeUtc(unrelatedFile, now.UtcDateTime.AddDays(-30));

            var env = Substitute.For<IHostEnvironment>();
            env.ContentRootPath.Returns(tempDir);

            var service = new DatabaseBackupService(
                new ConfigurationBuilder().Build(),
                Options.Create(new DatabaseBackupOptions { Directory = tempDir, RetentionDays = 7 }),
                env,
                NullLogger<DatabaseBackupService>.Instance,
                new FixedTimeProvider(now));

            var deleted = service.PruneOldBackups();

            Assert.AreEqual(1, deleted);
            Assert.IsFalse(File.Exists(oldBackup));
            Assert.IsTrue(File.Exists(freshBackup));
            Assert.IsTrue(File.Exists(unrelatedFile));
            Assert.AreEqual(now.UtcDateTime.AddDays(-1), service.GetLatestBackupTimestampUtc());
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
    public void FormatSqlLiteral_EscapesSpecialValuesCorrectly()
    {
        Assert.AreEqual("NULL", DatabaseBackupService.FormatSqlLiteral(null));
        Assert.AreEqual("NULL", DatabaseBackupService.FormatSqlLiteral(DBNull.Value));
        Assert.AreEqual("1", DatabaseBackupService.FormatSqlLiteral(true));
        Assert.AreEqual("0", DatabaseBackupService.FormatSqlLiteral(false));
        Assert.AreEqual("189.99", DatabaseBackupService.FormatSqlLiteral(189.99m));
        Assert.AreEqual("'2026-12-11 02:00:00'", DatabaseBackupService.FormatSqlLiteral(new DateTime(2026, 12, 11, 2, 0, 0, DateTimeKind.Utc)));
        Assert.AreEqual("0xDEADBEEF", DatabaseBackupService.FormatSqlLiteral(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }));
        Assert.AreEqual(@"'Gamer\'s \\Keep\nLine2'", DatabaseBackupService.FormatSqlLiteral("Gamer's \\Keep\nLine2"));
    }
}
