using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Application.Dtos;

namespace Sasd.LanguageLearning.Application.Services;

/// <summary>
/// Provides a small application overview for the WPF shell.
/// </summary>
public sealed class DashboardService
{
    private readonly ILanguageRepository _languages;
    private readonly ILearningProfileRepository _profiles;
    private readonly IReviewStateRepository _reviewStates;
    private readonly IClock _clock;
    private readonly string _databasePath;

    /// <summary>
    /// Creates the dashboard service.
    /// </summary>
    public DashboardService(
        ILanguageRepository languages,
        ILearningProfileRepository profiles,
        IReviewStateRepository reviewStates,
        IClock clock,
        string databasePath)
    {
        _languages = languages;
        _profiles = profiles;
        _reviewStates = reviewStates;
        _clock = clock;
        _databasePath = databasePath;
    }

    /// <summary>
    /// Loads the current dashboard overview.
    /// </summary>
    public async Task<ApplicationOverview> LoadOverviewAsync(CancellationToken cancellationToken = default)
    {
        var languages = await _languages.ListAsync(cancellationToken);
        var profiles = await _profiles.ListAsync(cancellationToken);
        var due = await _reviewStates.ListDueAsync(_clock.UtcNow, cancellationToken);

        return new ApplicationOverview(
            languages.Count,
            profiles.Count,
            due.Count,
            _databasePath,
            "Milestone 1 shell loaded. SQLite schema initialized.");
    }
}
