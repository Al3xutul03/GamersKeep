using System.Globalization;
using BusinessLogic.Options;
using BusinessLogic.Services.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BusinessLogic.Services;

/// <summary>
/// Hosted background service that runs a daily compressed MySQL database backup
/// at the configured UTC time and prunes backups older than the retention window.
/// </summary>
public class DatabaseBackupWorker(
    IDatabaseBackupService backupService,
    IOptions<DatabaseBackupOptions> options,
    ILogger<DatabaseBackupWorker> logger,
    TimeProvider? timeProvider = null) : BackgroundService
{
    private static readonly TimeSpan DefaultDailyTime = new(2, 0, 0);
    private static readonly TimeSpan StaleThreshold = TimeSpan.FromHours(24);
    private static readonly string[] TimeFormats = ["hh\\:mm", "h\\:mm", "hh\\:mm\\:ss", "h\\:mm\\:ss"];

    private readonly IDatabaseBackupService _backupService = backupService;
    private readonly DatabaseBackupOptions _options = options.Value;
    private readonly ILogger<DatabaseBackupWorker> _logger = logger;
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("DatabaseBackupWorker is disabled via configuration.");
            return;
        }

        _logger.LogInformation(
            "DatabaseBackupWorker started. Schedule: daily at {DailyTimeUtc} UTC. Directory: {Directory}. Retention: {RetentionDays} day(s).",
            _options.DailyTimeUtc, _backupService.GetBackupDirectory(), _options.RetentionDays);

        if (_options.RunOnStartupIfStale)
        {
            var latestUtc = _backupService.GetLatestBackupTimestampUtc();
            var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

            if (latestUtc == null || nowUtc - latestUtc.Value >= StaleThreshold)
            {
                _logger.LogInformation(
                    latestUtc == null
                        ? "No existing database backup found. Running initial backup."
                        : "Latest database backup ({LatestUtc:u}) is older than 24h. Running catch-up backup.",
                    latestUtc);

                await RunBackupAndPruneSafeAsync(stoppingToken);
            }
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;
            var delay = ComputeDelayUntilNextRun(nowUtc, _options.DailyTimeUtc);
            var nextRunUtc = nowUtc + delay;

            _logger.LogInformation(
                "Next scheduled database backup at {NextRunUtc:yyyy-MM-dd HH:mm:ss} UTC (in {Delay}).",
                nextRunUtc, delay);

            try
            {
                await Task.Delay(delay, _timeProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            await RunBackupAndPruneSafeAsync(stoppingToken);
        }

        _logger.LogInformation("DatabaseBackupWorker stopped.");
    }

    internal async Task RunBackupAndPruneSafeAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _backupService.CreateBackupAsync(cancellationToken);
            _backupService.PruneOldBackups();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Expected during host shutdown.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Scheduled database backup failed. Will retry at the next scheduled window.");
        }
    }

    internal static TimeSpan ComputeDelayUntilNextRun(DateTime nowUtc, string? dailyTimeUtc)
    {
        var targetTime = ParseDailyTime(dailyTimeUtc);
        var nextRun = nowUtc.Date.Add(targetTime);

        if (nextRun <= nowUtc)
        {
            nextRun = nextRun.AddDays(1);
        }

        return nextRun - nowUtc;
    }

    internal static TimeSpan ParseDailyTime(string? dailyTimeUtc)
    {
        if (!string.IsNullOrWhiteSpace(dailyTimeUtc) &&
            TimeSpan.TryParseExact(dailyTimeUtc.Trim(), TimeFormats, CultureInfo.InvariantCulture, out var parsed) &&
            parsed >= TimeSpan.Zero &&
            parsed < TimeSpan.FromDays(1))
        {
            return parsed;
        }

        return DefaultDailyTime;
    }
}
