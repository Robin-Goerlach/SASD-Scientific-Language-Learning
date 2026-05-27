using Sasd.LanguageLearning.Application.Services;
using Sasd.LanguageLearning.Infrastructure.Repositories;
using Xunit;

namespace Sasd.LanguageLearning.Application.Tests;

/// <summary>
/// Tests the first language management use cases.
/// </summary>
public sealed class LanguageServiceTests
{
    [Fact]
    public async Task Create_language_stores_normalized_iso_code()
    {
        var repository = new InMemoryLanguageRepository();
        var service = new LanguageService(repository);

        var language = await service.CreateLanguageAsync("EN", "English", "English");

        Assert.Equal("en", language.IsoCode);
        Assert.Single(await service.ListLanguagesAsync());
    }

    [Fact]
    public async Task Create_language_rejects_duplicate_iso_code()
    {
        var repository = new InMemoryLanguageRepository();
        var service = new LanguageService(repository);

        await service.CreateLanguageAsync("de", "Deutsch", "Deutsch");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateLanguageAsync("DE", "German", "Deutsch"));
    }
}
