using Sasd.LanguageLearning.Domain.Models;
using Sasd.LanguageLearning.Infrastructure.Persistence;
using Sasd.LanguageLearning.Infrastructure.Repositories;
using Xunit;

namespace Sasd.LanguageLearning.Infrastructure.Tests;

/// <summary>
/// Tests the first SQLite repository implementation.
/// </summary>
public sealed class SqliteLanguageRepositoryTests
{
    [Fact]
    public async Task Add_and_find_language_by_iso_code_roundtrips_through_sqlite()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"sasd-language-learning-{Guid.NewGuid():N}.db");
        var factory = new SqliteConnectionFactory(databasePath);
        var initializer = new SqliteDatabaseInitializer(factory);
        var repository = new SqliteLanguageRepository(factory);

        await initializer.InitializeAsync();
        await repository.AddAsync(new Language("en", "English", "English"));

        var loaded = await repository.FindByIsoCodeAsync("en");

        Assert.NotNull(loaded);
        Assert.Equal("English", loaded.DisplayName);
    }
}
