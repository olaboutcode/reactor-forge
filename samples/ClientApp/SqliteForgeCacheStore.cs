using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.Maui.Storage;
using ReactorForge;

namespace ClientApp;

/// <summary>
/// Stores one structure document per scope and URL in SQLite.
/// The file lives in the app data directory. The service does not dispose this store.
/// </summary>
public sealed class SqliteForgeCacheStore : IForgeCacheStore
{
    private const string CreateTable = """
        CREATE TABLE IF NOT EXISTS ForgeDocument (
            Scope TEXT NOT NULL,
            Url TEXT NOT NULL,
            Json TEXT NOT NULL,
            StoredAt TEXT NOT NULL,
            PRIMARY KEY (Scope, Url)
        );
        """;

    private readonly string _connectionString;

    private volatile bool _ready;

    /// <summary>
    /// Stores documents in the SQLite file at <paramref name="path"/>. The table is created on the first call.
    /// </summary>
    public SqliteForgeCacheStore(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWriteCreate,
            DefaultTimeout = 5,
        };
        _connectionString = builder.ToString();
    }

    /// <summary>
    /// Stores documents in <c>reactor-forge.db</c> under the app data directory.
    /// </summary>
    public static SqliteForgeCacheStore Create() =>
        new(Path.Combine(FileSystem.Current.AppDataDirectory, "reactor-forge.db"));

    /// <inheritdoc />
    public async ValueTask<ForgeCacheRecord?> ReadAsync(string scope, string url, CancellationToken cancellation = default)
    {
        Require(scope, url);
        var row = await QueryOneAsync(
            """
            SELECT Json, StoredAt
            FROM ForgeDocument
            WHERE Scope = $scope AND Url = $url
            """,
            command => Add(command, scope, url),
            cancellation).ConfigureAwait(false);
        if (row.Json is null || row.Stored is null)
        {
            return null;
        }

        if (!DateTimeOffset.TryParse(row.Stored, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var storedAt))
        {
            await DeleteAsync(scope, url, cancellation).ConfigureAwait(false);
            return null;
        }

        return new ForgeCacheRecord(row.Json, storedAt);
    }

    /// <inheritdoc />
    public async ValueTask WriteAsync(
        string scope,
        string url,
        string json,
        DateTimeOffset storedAt,
        CancellationToken cancellation = default)
    {
        Require(scope, url);
        ArgumentNullException.ThrowIfNull(json);
        await ExecuteAsync(
            """
            INSERT INTO ForgeDocument (Scope, Url, Json, StoredAt)
            VALUES ($scope, $url, $json, $storedAt)
            ON CONFLICT(Scope, Url) DO UPDATE SET
                Json = excluded.Json,
                StoredAt = excluded.StoredAt
            """,
            command =>
            {
                Add(command, scope, url);
                command.Parameters.AddWithValue("$json", json);
                command.Parameters.AddWithValue("$storedAt", storedAt.ToString("o", CultureInfo.InvariantCulture));
            },
            cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask RemoveAsync(string scope, string url, CancellationToken cancellation = default)
    {
        Require(scope, url);
        await DeleteAsync(scope, url, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask ClearAsync(string? scope, CancellationToken cancellation = default)
    {
        await ExecuteAsync(
            scope is null ? "DELETE FROM ForgeDocument" : "DELETE FROM ForgeDocument WHERE Scope = $scope",
            command =>
            {
                if (scope is not null)
                {
                    command.Parameters.AddWithValue("$scope", scope);
                }
            },
            cancellation).ConfigureAwait(false);
    }

    private async ValueTask DeleteAsync(string scope, string url, CancellationToken cancellation)
    {
        await ExecuteAsync(
            "DELETE FROM ForgeDocument WHERE Scope = $scope AND Url = $url",
            command => Add(command, scope, url),
            cancellation).ConfigureAwait(false);
    }

    private async ValueTask ExecuteAsync(string sql, Action<SqliteCommand> bind, CancellationToken cancellation)
    {
        var connection = await OpenAsync(cancellation).ConfigureAwait(false);
        try
        {
            var command = connection.CreateCommand();
            try
            {
                command.CommandText = sql;
                bind(command);
                await command.ExecuteNonQueryAsync(cancellation).ConfigureAwait(false);
            }
            finally
            {
                await command.DisposeAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }

    private async ValueTask<(string? Json, string? Stored)> QueryOneAsync(
        string sql,
        Action<SqliteCommand> bind,
        CancellationToken cancellation)
    {
        var connection = await OpenAsync(cancellation).ConfigureAwait(false);
        try
        {
            var command = connection.CreateCommand();
            try
            {
                command.CommandText = sql;
                bind(command);
                var reader = await command.ExecuteReaderAsync(cancellation).ConfigureAwait(false);
                try
                {
                    if (!await reader.ReadAsync(cancellation).ConfigureAwait(false))
                    {
                        return (null, null);
                    }

                    return (reader.GetString(0), reader.GetString(1));
                }
                finally
                {
                    await reader.DisposeAsync().ConfigureAwait(false);
                }
            }
            finally
            {
                await command.DisposeAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }

    private async ValueTask<SqliteConnection> OpenAsync(CancellationToken cancellation)
    {
        var connection = new SqliteConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellation).ConfigureAwait(false);
            if (!_ready)
            {
                var command = connection.CreateCommand();
                try
                {
                    command.CommandText = CreateTable;
                    await command.ExecuteNonQueryAsync(cancellation).ConfigureAwait(false);
                    _ready = true;
                }
                finally
                {
                    await command.DisposeAsync().ConfigureAwait(false);
                }
            }

            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    private static void Add(SqliteCommand command, string scope, string url)
    {
        command.Parameters.AddWithValue("$scope", scope);
        command.Parameters.AddWithValue("$url", url);
    }

    private static void Require(string scope, string url)
    {
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(url);
    }
}
