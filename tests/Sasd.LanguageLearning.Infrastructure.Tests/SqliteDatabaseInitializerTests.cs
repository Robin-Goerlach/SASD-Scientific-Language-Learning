using Microsoft.Data.Sqlite;
using Sasd.LanguageLearning.Infrastructure.Persistence;
using Xunit;

namespace Sasd.LanguageLearning.Infrastructure.Tests;

/// <summary>
/// Tests the Milestone 1 SQLite schema initialization.
/// </summary>
public sealed class SqliteDatabaseInitializerTests
{
    [Fact]
    public async Task Initialize_creates_core_tables()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"sasd-language-learning-{Guid.NewGuid():N}.db");
        var factory = new SqliteConnectionFactory(databasePath);
        var initializer = new SqliteDatabaseInitializer(factory);

        await initializer.InitializeAsync();

        await using var connection = await factory.OpenConnectionAsync();
        var tableCount = await CountTablesAsync(connection);

        Assert.True(tableCount >= 10);
        Assert.True(File.Exists(databasePath));
    }

    private static async Task<long> CountTablesAsync(SqliteConnection connection)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%';";
        var value = await command.ExecuteScalarAsync();
        return (long)(value ?? 0L);
    }
}
