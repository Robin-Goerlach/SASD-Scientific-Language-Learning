using Microsoft.Data.Sqlite;
using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Models;
using Sasd.LanguageLearning.Infrastructure.Persistence;

namespace Sasd.LanguageLearning.Infrastructure.Repositories;

/// <summary>
/// SQLite repository for learning profiles.
/// </summary>
public sealed class SqliteLearningProfileRepository : ILearningProfileRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    public SqliteLearningProfileRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<LearningProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = SelectSql + " WHERE id = $id;";
        command.Parameters.AddWithValue("$id", SqliteValueConverter.FromGuid(id));

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<LearningProfile>> ListAsync(CancellationToken cancellationToken = default)
    {
        return QueryAsync(SelectSql + " ORDER BY name;", null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<LearningProfile>> ListBySourceLanguageAsync(Guid sourceLanguageId, CancellationToken cancellationToken = default)
    {
        return QueryAsync(SelectSql + " WHERE source_language_id = $sourceLanguageId ORDER BY name;", command =>
        {
            command.Parameters.AddWithValue("$sourceLanguageId", SqliteValueConverter.FromGuid(sourceLanguageId));
        }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(LearningProfile entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO learning_profiles(id, name, source_language_id, target_language_id, description, created_at, updated_at)
VALUES ($id, $name, $sourceLanguageId, $targetLanguageId, $description, $createdAt, $updatedAt);";
        AddParameters(command, entity);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(LearningProfile entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
UPDATE learning_profiles
SET name = $name,
    source_language_id = $sourceLanguageId,
    target_language_id = $targetLanguageId,
    description = $description,
    updated_at = $updatedAt
WHERE id = $id;";
        AddParameters(command, entity);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM learning_profiles WHERE id = $id;";
        command.Parameters.AddWithValue("$id", SqliteValueConverter.FromGuid(id));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private const string SelectSql = @"
SELECT id, created_at, name, source_language_id, target_language_id, description
FROM learning_profiles";

    private async Task<IReadOnlyList<LearningProfile>> QueryAsync(string sql, Action<SqliteCommand>? configure, CancellationToken cancellationToken)
    {
        var result = new List<LearningProfile>();
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        configure?.Invoke(command);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(Map(reader));
        }

        return result;
    }

    private static void AddParameters(SqliteCommand command, LearningProfile entity)
    {
        command.Parameters.AddWithValue("$id", SqliteValueConverter.FromGuid(entity.Id));
        command.Parameters.AddWithValue("$name", entity.Name);
        command.Parameters.AddWithValue("$sourceLanguageId", SqliteValueConverter.FromGuid(entity.SourceLanguageId));
        command.Parameters.AddWithValue("$targetLanguageId", SqliteValueConverter.FromGuid(entity.TargetLanguageId));
        command.Parameters.AddWithValue("$description", entity.Description);
        command.Parameters.AddWithValue("$createdAt", SqliteValueConverter.FromDateTimeOffset(entity.CreatedAt));
        command.Parameters.AddWithValue("$updatedAt", SqliteValueConverter.FromDateTimeOffset(entity.UpdatedAt));
    }

    private static LearningProfile Map(SqliteDataReader reader)
    {
        return new LearningProfile(
            SqliteValueConverter.ToGuid(reader.GetString(0)),
            SqliteValueConverter.ToDateTimeOffset(reader.GetString(1)),
            reader.GetString(2),
            SqliteValueConverter.ToGuid(reader.GetString(3)),
            SqliteValueConverter.ToGuid(reader.GetString(4)),
            reader.GetString(5));
    }
}
