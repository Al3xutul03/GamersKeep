namespace BusinessLogic.Services.Abstractions;

/// <summary>
/// Result of a completed database backup operation.
/// </summary>
public sealed record DatabaseBackupResult(
    string FilePath,
    long SizeBytes,
    DateTime CreatedAtUtc,
    string Engine);

/// <summary>
/// Service responsible for creating compressed MySQL database backups
/// and enforcing retention policies.
/// </summary>
public interface IDatabaseBackupService
{
    /// <summary>
    /// Resolves the absolute directory path where backups are stored.
    /// </summary>
    string GetBackupDirectory();

    /// <summary>
    /// Returns the UTC timestamp of the most recent <c>.sql.gz</c> backup file,
    /// or <see langword="null"/> if none exists yet.
    /// </summary>
    DateTime? GetLatestBackupTimestampUtc();

    /// <summary>
    /// Creates a new compressed SQL backup (<c>.sql.gz</c>) of the configured database.
    /// Uses <c>mysqldump</c> when available and falls back to a built-in consistent-snapshot
    /// MySqlConnector SQL exporter when running without <c>mysqldump</c>.
    /// </summary>
    Task<DatabaseBackupResult> CreateBackupAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes backup files older than the configured retention period.
    /// </summary>
    /// <returns>The number of deleted backup files.</returns>
    int PruneOldBackups();
}
