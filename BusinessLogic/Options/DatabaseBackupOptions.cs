namespace BusinessLogic.Options;

/// <summary>
/// Configuration settings for automated daily MySQL database backups.
/// </summary>
public class DatabaseBackupOptions
{
    public const string SectionName = "DatabaseBackup";

    /// <summary>
    /// Enables or disables the scheduled <c>DatabaseBackupWorker</c>.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Directory where compressed SQL backups (<c>.sql.gz</c>) are written.
    /// Relative paths are resolved against the application content root.
    /// </summary>
    public string Directory { get; set; } = "backups";

    /// <summary>
    /// Time of day in UTC (<c>HH:mm</c>) when the daily backup runs.
    /// </summary>
    public string DailyTimeUtc { get; set; } = "02:00";

    /// <summary>
    /// Number of days to keep backup files before automatic pruning.
    /// Values &lt;= 0 disable automatic cleanup.
    /// </summary>
    public int RetentionDays { get; set; } = 7;

    /// <summary>
    /// When true, runs a catch-up backup on startup if no backup exists
    /// within the last 24 hours (helpful when the app is not running 24/7).
    /// </summary>
    public bool RunOnStartupIfStale { get; set; } = true;

    /// <summary>
    /// Optional explicit path to the <c>mysqldump</c> executable.
    /// When omitted, PATH and standard MySQL install locations are searched
    /// before falling back to the built-in MySqlConnector SQL exporter.
    /// </summary>
    public string? MySqlDumpPath { get; set; }
}
