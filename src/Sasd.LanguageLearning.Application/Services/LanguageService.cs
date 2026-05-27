using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Services;

/// <summary>
/// Application service for managing supported languages.
/// </summary>
public sealed class LanguageService
{
    private readonly ILanguageRepository _languages;

    /// <summary>
    /// Creates the service.
    /// </summary>
    public LanguageService(ILanguageRepository languages)
    {
        _languages = languages;
    }

    /// <summary>
    /// Creates a language if the code is not already present.
    /// </summary>
    public async Task<Language> CreateLanguageAsync(string isoCode, string displayName, string nativeName, bool isRightToLeft = false, CancellationToken cancellationToken = default)
    {
        var normalized = isoCode.Trim().ToLowerInvariant();
        var existing = await _languages.FindByIsoCodeAsync(normalized, cancellationToken);

        if (existing is not null)
        {
            throw new InvalidOperationException($"The language '{normalized}' already exists.");
        }

        var language = new Language(normalized, displayName, nativeName, isRightToLeft);
        await _languages.AddAsync(language, cancellationToken);
        return language;
    }

    /// <summary>
    /// Lists all languages ordered by display name.
    /// </summary>
    public async Task<IReadOnlyList<Language>> ListLanguagesAsync(CancellationToken cancellationToken = default)
    {
        var languages = await _languages.ListAsync(cancellationToken);
        return languages.OrderBy(language => language.DisplayName).ToList();
    }

    /// <summary>
    /// Ensures that German and English exist as starter languages.
    /// </summary>
    public async Task EnsureStarterLanguagesAsync(CancellationToken cancellationToken = default)
    {
        await EnsureLanguageAsync("de", "Deutsch", "Deutsch", false, cancellationToken);
        await EnsureLanguageAsync("en", "English", "English", false, cancellationToken);
    }

    private async Task EnsureLanguageAsync(string isoCode, string displayName, string nativeName, bool isRightToLeft, CancellationToken cancellationToken)
    {
        var existing = await _languages.FindByIsoCodeAsync(isoCode, cancellationToken);
        if (existing is null)
        {
            await _languages.AddAsync(new Language(isoCode, displayName, nativeName, isRightToLeft), cancellationToken);
        }
    }
}
