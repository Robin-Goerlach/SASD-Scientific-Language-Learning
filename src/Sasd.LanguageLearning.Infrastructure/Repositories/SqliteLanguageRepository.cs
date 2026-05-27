using Microsoft.Data.Sqlite;
using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Models;
using Sasd.LanguageLearning.Infrastructure.Persistence;

namespace Sasd.LanguageLearning.Infrastructure.Repositories;

/// <summary>
/// SQLite implementation for supported languages.
/// </summary>
public sealed class SqliteLanguageRepository : ILanguageRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    public SqliteLanguageRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<Language?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT id, created_at, iso_code, display_name, native_name, is_right_to_left
FROM languages
WHERE id = $id;";
        command.Parameters.AddWithValue("$id", SqliteValueConverter.FromGuid(id));

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Language>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = new List<Language>();
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT id, created_at, iso_code, display_name, native_name, is_right_to_left
FROM languages
ORDER BY display_name;";

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(Map(reader));
        }

        return result;
    }

    /// <inheritdoc />
    public async Task AddAsync(Language entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO languages(id, iso_code, display_name, native_name, is_right_to_left, created_at, updated_at)
VALUES ($id, $isoCode, $displayName, $nativeName, $isRightToLeft, $createdAt, $updatedAt);";
        AddCommonParameters(command, entity);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Language entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
UPDATE languages
SET iso_code = $isoCode,
    display_name = $displayName,
    native_name = $nativeName,
    is_right_to_left = $isRightToLeft,
    updated_at = $updatedAt
WHERE id = $id;";
        AddCommonParameters(command, entity);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM languages WHERE id = $id;";
        command.Parameters.AddWithValue("$id", SqliteValueConverter.FromGuid(id));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Language?> FindByIsoCodeAsync(string isoCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT id, created_at, iso_code, display_name, native_name, is_right_to_left
FROM languages
WHERE iso_code = $isoCode;";
        command.Parameters.AddWithValue("$isoCode", isoCode.Trim().ToLowerInvariant());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    private static void AddCommonParameters(SqliteCommand command, Language entity)
    {
        command.Parameters.AddWithValue("$id", SqliteValueConverter.FromGuid(entity.Id));
        command.Parameters.AddWithValue("$isoCode", entity.IsoCode);
        command.Parameters.AddWithValue("$displayName", entity.DisplayName);
        command.Parameters.AddWithValue("$nativeName", entity.NativeName);
        command.Parameters.AddWithValue("$isRightToLeft", entity.IsRightToLeft ? 1 : 0);
        command.Parameters.AddWithValue("$createdAt", SqliteValueConverter.FromDateTimeOffset(entity.CreatedAt));
        command.Parameters.AddWithValue("$updatedAt", SqliteValueConverter.FromDateTimeOffset(entity.UpdatedAt));
    }

    private static Language Map(SqliteDataReader reader)
    {
        return new Language(
            SqliteValueConverter.ToGuid(reader.GetString(0)),
            SqliteValueConverter.ToDateTimeOffset(reader.GetString(1)),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetInt32(5) == 1);
    }
}
