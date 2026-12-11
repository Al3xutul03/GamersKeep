using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using BusinessLogic.Options;
using BusinessLogic.Services.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace BusinessLogic.Services;

/// <summary>
/// Creates consistent, gzip-compressed SQL backups of the configured MySQL database.
/// Works seamlessly both inside Docker (using <c>mysqldump</c>) and when running
/// directly on a host machine without <c>mysqldump</c> installed (using a built-in
/// consistent-snapshot SQL exporter over <see cref="MySqlConnection"/>).
/// </summary>
public class DatabaseBackupService(
    IConfiguration configuration,
    IOptions<DatabaseBackupOptions> options,
    IHostEnvironment hostEnvironment,
    ILogger<DatabaseBackupService> logger,
    TimeProvider? timeProvider = null) : IDatabaseBackupService
{
    private const int InsertBatchSize = 100;

    private readonly IConfiguration _configuration = configuration;
    private readonly DatabaseBackupOptions _options = options.Value;
    private readonly IHostEnvironment _hostEnvironment = hostEnvironment;
    private readonly ILogger<DatabaseBackupService> _logger = logger;
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;
    private readonly SemaphoreSlim _backupLock = new(1, 1);

    /// <inheritdoc />
    public string GetBackupDirectory()
    {
        var configured = string.IsNullOrWhiteSpace(_options.Directory)
            ? "backups"
            : _options.Directory.Trim();

        return Path.IsPathRooted(configured)
            ? Path.GetFullPath(configured)
            : Path.GetFullPath(Path.Combine(_hostEnvironment.ContentRootPath, configured));
    }

    /// <inheritdoc />
    public DateTime? GetLatestBackupTimestampUtc()
    {
        var dir = GetBackupDirectory();
        if (!Directory.Exists(dir))
        {
            return null;
        }

        var latest = new DirectoryInfo(dir)
            .EnumerateFiles("*.sql.gz", SearchOption.TopDirectoryOnly)
            .OrderByDescending(f => f.LastWriteTimeUtc)
            .FirstOrDefault();

        return latest?.LastWriteTimeUtc;
    }

    /// <inheritdoc />
    public async Task<DatabaseBackupResult> CreateBackupAsync(CancellationToken cancellationToken = default)
    {
        await _backupLock.WaitAsync(cancellationToken);
        try
        {
            var connectionString = ResolveConnectionString();
            var csBuilder = new MySqlConnectionStringBuilder(connectionString);

            if (string.IsNullOrWhiteSpace(csBuilder.Database))
            {
                throw new InvalidOperationException("Database name is missing from the configured MySQL connection string.");
            }

            var backupDir = GetBackupDirectory();
            Directory.CreateDirectory(backupDir);

            var utcNow = _timeProvider.GetUtcNow().UtcDateTime;
            var safeDbName = SanitizeFileName(csBuilder.Database);
            var fileName = $"{safeDbName}_{utcNow:yyyyMMdd_HHmmss}.sql.gz";
            var finalPath = Path.Combine(backupDir, fileName);
            var tempPath = finalPath + ".tmp";

            var mySqlDumpExecutable = FindMySqlDumpExecutable();
            string engine;

            try
            {
                if (mySqlDumpExecutable != null)
                {
                    try
                    {
                        engine = "mysqldump";
                        await DumpWithMySqlDumpAsync(mySqlDumpExecutable, csBuilder, tempPath, cancellationToken);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogWarning(
                            ex,
                            "mysqldump failed; falling back to built-in MySqlConnector SQL exporter for database '{Database}'.",
                            csBuilder.Database);
                        TryDeleteFile(tempPath);
                        engine = "built-in";
                        await DumpWithBuiltInExporterAsync(connectionString, csBuilder.Database, tempPath, utcNow, cancellationToken);
                    }
                }
                else
                {
                    engine = "built-in";
                    _logger.LogInformation(
                        "mysqldump executable not found; using built-in MySqlConnector SQL exporter for database '{Database}'.",
                        csBuilder.Database);
                    await DumpWithBuiltInExporterAsync(connectionString, csBuilder.Database, tempPath, utcNow, cancellationToken);
                }

                File.Move(tempPath, finalPath, overwrite: true);
                File.SetLastWriteTimeUtc(finalPath, utcNow);
            }
            catch
            {
                TryDeleteFile(tempPath);
                throw;
            }

            var sizeBytes = new FileInfo(finalPath).Length;
            _logger.LogInformation(
                "Database backup completed via {Engine}: {FilePath} ({SizeBytes} bytes).",
                engine, finalPath, sizeBytes);

            return new DatabaseBackupResult(finalPath, sizeBytes, utcNow, engine);
        }
        finally
        {
            _backupLock.Release();
        }
    }

    /// <inheritdoc />
    public int PruneOldBackups()
    {
        if (_options.RetentionDays <= 0)
        {
            return 0;
        }

        var dir = GetBackupDirectory();
        if (!Directory.Exists(dir))
        {
            return 0;
        }

        var cutoffUtc = _timeProvider.GetUtcNow().UtcDateTime.AddDays(-_options.RetentionDays);
        var deleted = 0;

        foreach (var file in new DirectoryInfo(dir).EnumerateFiles("*.sql.gz", SearchOption.TopDirectoryOnly))
        {
            if (file.LastWriteTimeUtc < cutoffUtc)
            {
                try
                {
                    file.Delete();
                    deleted++;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete expired backup file {FilePath}.", file.FullName);
                }
            }
        }

        if (deleted > 0)
        {
            _logger.LogInformation(
                "Pruned {Count} expired database backup(s) older than {RetentionDays} day(s).",
                deleted, _options.RetentionDays);
        }

        return deleted;
    }

    internal string? FindMySqlDumpExecutable()
    {
        if (!string.IsNullOrWhiteSpace(_options.MySqlDumpPath))
        {
            var configuredPath = _options.MySqlDumpPath.Trim();
            if (File.Exists(configuredPath))
            {
                return configuredPath;
            }

            _logger.LogWarning(
                "Configured DatabaseBackup:MySqlDumpPath '{Path}' does not exist; falling back to auto-detection.",
                configuredPath);
        }

        var executableName = OperatingSystem.IsWindows() ? "mysqldump.exe" : "mysqldump";
        var pathEnv = Environment.GetEnvironmentVariable("PATH");

        if (!string.IsNullOrWhiteSpace(pathEnv))
        {
            foreach (var segment in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
            {
                try
                {
                    var candidate = Path.Combine(segment.Trim(), executableName);
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
                catch
                {
                    // Ignore malformed PATH entries.
                }
            }
        }

        if (OperatingSystem.IsWindows())
        {
            string[] roots =
            [
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
            ];

            foreach (var root in roots.Where(r => !string.IsNullOrWhiteSpace(r)))
            {
                var mysqlDir = Path.Combine(root, "MySQL");
                if (Directory.Exists(mysqlDir))
                {
                    foreach (var serverDir in Directory.EnumerateDirectories(mysqlDir, "MySQL Server *")
                        .OrderByDescending(d => d, StringComparer.OrdinalIgnoreCase))
                    {
                        var candidate = Path.Combine(serverDir, "bin", "mysqldump.exe");
                        if (File.Exists(candidate))
                        {
                            return candidate;
                        }
                    }
                }
            }

            const string xamppCandidate = @"C:\xampp\mysql\bin\mysqldump.exe";
            if (File.Exists(xamppCandidate))
            {
                return xamppCandidate;
            }
        }

        return null;
    }

    private string ResolveConnectionString()
    {
        return Environment.GetEnvironmentVariable("DB_CONNECTION")
            ?? _configuration.GetConnectionString("DbDevConnection")
            ?? throw new InvalidOperationException("No database connection string configured for backups.");
    }

    private static async Task DumpWithMySqlDumpAsync(
        string executablePath,
        MySqlConnectionStringBuilder csBuilder,
        string outputPath,
        CancellationToken cancellationToken)
    {
        var psi = new ProcessStartInfo
        {
            FileName = executablePath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        psi.ArgumentList.Add($"--host={csBuilder.Server}");
        psi.ArgumentList.Add($"--port={csBuilder.Port}");
        psi.ArgumentList.Add("--protocol=TCP");
        if (!string.IsNullOrEmpty(csBuilder.UserID))
        {
            psi.ArgumentList.Add($"--user={csBuilder.UserID}");
        }
        psi.ArgumentList.Add("--single-transaction");
        psi.ArgumentList.Add("--routines");
        psi.ArgumentList.Add("--triggers");
        psi.ArgumentList.Add("--hex-blob");
        psi.ArgumentList.Add("--default-character-set=utf8mb4");
        psi.ArgumentList.Add("--set-gtid-purged=OFF");
        psi.ArgumentList.Add(csBuilder.Database);

        if (!string.IsNullOrEmpty(csBuilder.Password))
        {
            psi.Environment["MYSQL_PWD"] = csBuilder.Password;
        }

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException($"Failed to start mysqldump process '{executablePath}'.");

        var stderrTask = process.StandardError.ReadToEndAsync(cancellationToken);

        await using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        await using (var gzipStream = new GZipStream(fileStream, CompressionLevel.Optimal))
        {
            await process.StandardOutput.BaseStream.CopyToAsync(gzipStream, cancellationToken);
        }

        await process.WaitForExitAsync(cancellationToken);
        var stderr = await stderrTask;

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"mysqldump exited with code {process.ExitCode}: {stderr.Trim()}");
        }
    }

    internal static async Task DumpWithBuiltInExporterAsync(
        string connectionString,
        string databaseName,
        string outputPath,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using (var snapshotCmd = new MySqlCommand(
            "SET SESSION TRANSACTION ISOLATION LEVEL REPEATABLE READ; START TRANSACTION WITH CONSISTENT SNAPSHOT, READ ONLY;",
            connection))
        {
            await snapshotCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        try
        {
            var tables = new List<string>();
            await using (var tablesCmd = new MySqlCommand(
                "SHOW FULL TABLES WHERE Table_type = 'BASE TABLE';",
                connection))
            await using (var reader = await tablesCmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    tables.Add(reader.GetString(0));
                }
            }

            tables.Sort(StringComparer.Ordinal);

            await using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await using var gzipStream = new GZipStream(fileStream, CompressionLevel.Optimal);
            await using var writer = new StreamWriter(gzipStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            await writer.WriteLineAsync("-- GamersKeep MySQL Backup (built-in exporter)");
            await writer.WriteLineAsync($"-- Database: {EscapeIdentifier(databaseName)}");
            await writer.WriteLineAsync($"-- Generated UTC: {utcNow:yyyy-MM-ddTHH:mm:ssZ}");
            await writer.WriteLineAsync("SET NAMES utf8mb4;");
            await writer.WriteLineAsync("SET FOREIGN_KEY_CHECKS = 0;");
            await writer.WriteLineAsync("SET SQL_MODE = 'NO_AUTO_VALUE_ON_ZERO';");
            await writer.WriteLineAsync();

            foreach (var table in tables)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var escapedTable = EscapeIdentifier(table);
                string createSql;
                await using (var createCmd = new MySqlCommand($"SHOW CREATE TABLE {escapedTable};", connection))
                await using (var createReader = await createCmd.ExecuteReaderAsync(cancellationToken))
                {
                    if (!await createReader.ReadAsync(cancellationToken))
                    {
                        continue;
                    }

                    createSql = createReader.GetString(1);
                }

                await writer.WriteLineAsync($"-- Table: {escapedTable}");
                await writer.WriteLineAsync($"DROP TABLE IF EXISTS {escapedTable};");
                await writer.WriteLineAsync($"{createSql};");
                await writer.WriteLineAsync();

                await using var dataCmd = new MySqlCommand($"SELECT * FROM {escapedTable};", connection);
                await using var dataReader = await dataCmd.ExecuteReaderAsync(cancellationToken);

                var fieldCount = dataReader.FieldCount;
                var columns = new string[fieldCount];
                for (var i = 0; i < fieldCount; i++)
                {
                    columns[i] = EscapeIdentifier(dataReader.GetName(i));
                }

                var insertPrefix = $"INSERT INTO {escapedTable} ({string.Join(", ", columns)}) VALUES";
                var batchRows = new List<string>(InsertBatchSize);

                while (await dataReader.ReadAsync(cancellationToken))
                {
                    var rowBuilder = new StringBuilder();
                    rowBuilder.Append('(');
                    for (var i = 0; i < fieldCount; i++)
                    {
                        if (i > 0)
                        {
                            rowBuilder.Append(", ");
                        }

                        var value = dataReader.IsDBNull(i) ? null : dataReader.GetValue(i);
                        rowBuilder.Append(FormatSqlLiteral(value));
                    }
                    rowBuilder.Append(')');
                    batchRows.Add(rowBuilder.ToString());

                    if (batchRows.Count >= InsertBatchSize)
                    {
                        await WriteInsertBatchAsync(writer, insertPrefix, batchRows);
                        batchRows.Clear();
                    }
                }

                if (batchRows.Count > 0)
                {
                    await WriteInsertBatchAsync(writer, insertPrefix, batchRows);
                    batchRows.Clear();
                }

                await writer.WriteLineAsync();
            }

            await writer.WriteLineAsync("SET FOREIGN_KEY_CHECKS = 1;");
            await writer.FlushAsync(cancellationToken);
        }
        finally
        {
            await using var commitCmd = new MySqlCommand("COMMIT;", connection);
            await commitCmd.ExecuteNonQueryAsync(CancellationToken.None);
        }
    }

    private static async Task WriteInsertBatchAsync(StreamWriter writer, string insertPrefix, List<string> rows)
    {
        await writer.WriteLineAsync(insertPrefix);
        for (var i = 0; i < rows.Count; i++)
        {
            var suffix = i == rows.Count - 1 ? ";" : ",";
            await writer.WriteLineAsync($"  {rows[i]}{suffix}");
        }
    }

    internal static string FormatSqlLiteral(object? value) => value switch
    {
        null or DBNull => "NULL",
        bool b => b ? "1" : "0",
        byte or sbyte or short or ushort or int or uint or long or ulong or decimal or float or double
            => Convert.ToString(value, CultureInfo.InvariantCulture)!,
        DateTime dt => dt.Microsecond == 0 && dt.Millisecond == 0
            ? $"'{dt:yyyy-MM-dd HH:mm:ss}'"
            : $"'{dt:yyyy-MM-dd HH:mm:ss.ffffff}'",
        DateOnly d => $"'{d:yyyy-MM-dd}'",
        TimeSpan ts => $"'{ts:c}'",
        byte[] bytes => bytes.Length == 0 ? "X''" : $"0x{Convert.ToHexString(bytes)}",
        _ => QuoteString(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty)
    };

    private static string QuoteString(string input)
    {
        var sb = new StringBuilder(input.Length + 2);
        sb.Append('\'');
        foreach (var ch in input)
        {
            switch (ch)
            {
                case '\\': sb.Append(@"\\"); break;
                case '\'': sb.Append(@"\'"); break;
                case '\0': sb.Append(@"\0"); break;
                case '\n': sb.Append(@"\n"); break;
                case '\r': sb.Append(@"\r"); break;
                case '\x1a': sb.Append(@"\Z"); break;
                default: sb.Append(ch); break;
            }
        }
        sb.Append('\'');
        return sb.ToString();
    }

    private static string EscapeIdentifier(string identifier) =>
        $"`{identifier.Replace("`", "``", StringComparison.Ordinal)}`";

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sb = new StringBuilder(name.Length);
        foreach (var ch in name)
        {
            sb.Append(invalid.Contains(ch) ? '_' : ch);
        }
        return sb.Length > 0 ? sb.ToString() : "database";
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Best-effort cleanup.
        }
    }
}
