using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Services;

/// <summary>
/// Application service for learning profiles.
/// </summary>
public sealed class LearningProfileService
{
    private readonly ILearningProfileRepository _profiles;
    private readonly ILanguageRepository _languages;

    /// <summary>
    /// Creates the service.
    /// </summary>
    public LearningProfileService(ILearningProfileRepository profiles, ILanguageRepository languages)
    {
        _profiles = profiles;
        _languages = languages;
    }

    /// <summary>
    /// Creates a learning profile after checking that both languages exist.
    /// </summary>
    public async Task<LearningProfile> CreateProfileAsync(string name, Guid sourceLanguageId, Guid targetLanguageId, string? description = null, CancellationToken cancellationToken = default)
    {
        var source = await _languages.GetByIdAsync(sourceLanguageId, cancellationToken);
        var target = await _languages.GetByIdAsync(targetLanguageId, cancellationToken);

        if (source is null)
        {
            throw new InvalidOperationException("The source language does not exist.");
        }

        if (target is null)
        {
            throw new InvalidOperationException("The target language does not exist.");
        }

        var profile = new LearningProfile(name, sourceLanguageId, targetLanguageId, description);
        await _profiles.AddAsync(profile, cancellationToken);
        return profile;
    }

    /// <summary>
    /// Lists all profiles ordered by name.
    /// </summary>
    public async Task<IReadOnlyList<LearningProfile>> ListProfilesAsync(CancellationToken cancellationToken = default)
    {
        var profiles = await _profiles.ListAsync(cancellationToken);
        return profiles.OrderBy(profile => profile.Name).ToList();
    }

    /// <summary>
    /// Ensures that a starter profile "Scientific English" exists when German and English are available.
    /// </summary>
    public async Task EnsureStarterProfileAsync(CancellationToken cancellationToken = default)
    {
        var languages = await _languages.ListAsync(cancellationToken);
        var english = languages.FirstOrDefault(language => language.IsoCode == "en");
        var german = languages.FirstOrDefault(language => language.IsoCode == "de");

        if (english is null || german is null)
        {
            return;
        }

        var profiles = await _profiles.ListAsync(cancellationToken);
        if (profiles.Any(profile => profile.Name.Equals("Scientific English", StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        await _profiles.AddAsync(new LearningProfile(
            "Scientific English",
            english.Id,
            german.Id,
            "Starter profile for reading and reviewing scientific English texts."), cancellationToken);
    }
}
