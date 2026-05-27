using Microsoft.Data.Sqlite;
using Sasd.LanguageLearning.Application.Abstractions;

namespace Sasd.LanguageLearning.Infrastructure.Persistence;

/// <summary>
/// Creates the first SQLite schema for Milestone 1.
/// </summary>
/// <remarks>
/// The schema is intentionally explicit instead of storing everything as JSON.
/// This keeps the future multi-language model, annotations, and review state queryable.
/// </remarks>
public sealed class SqliteDatabaseInitializer : IDatabaseInitializer
{
    private readonly SqliteConnectionFactory _connectionFactory;

    /// <summary>
    /// Creates the initializer.
    /// </summary>
    public SqliteDatabaseInitializer(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await ExecuteAsync(connection, SqliteSchema.CreateSchemaSql, cancellationToken);
    }

    private static async Task ExecuteAsync(SqliteConnection connection, string sql, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
