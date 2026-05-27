using Sasd.LanguageLearning.App.ViewModels;
using Sasd.LanguageLearning.Application.Services;
using Sasd.LanguageLearning.Infrastructure.Persistence;
using Sasd.LanguageLearning.Infrastructure.Repositories;

namespace Sasd.LanguageLearning.App;

/// <summary>
/// Very small composition root for Milestone 1.
/// </summary>
/// <remarks>
/// A full dependency injection container is intentionally deferred. Manual wiring keeps the first
/// milestone easy to understand and avoids unnecessary infrastructure.
/// </remarks>
internal static class AppBootstrapper
{
    /// <summary>
    /// Creates the main window ViewModel and all required services.
    /// </summary>
    public static MainWindowViewModel CreateMainWindowViewModel()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var databasePath = Path.Combine(appData, "SASD-GmbH", "ScientificLanguageLearning", "language-learning.db");

        var connectionFactory = new SqliteConnectionFactory(databasePath);
        var databaseInitializer = new SqliteDatabaseInitializer(connectionFactory);
        var languageRepository = new SqliteLanguageRepository(connectionFactory);
        var profileRepository = new SqliteLearningProfileRepository(connectionFactory);

        // Review states are not persisted in Milestone 1 yet. The table exists already,
        // but the repository implementation follows in a later milestone.
        var reviewStateRepository = new InMemoryReviewStateRepository();

        var languageService = new LanguageService(languageRepository);
        var profileService = new LearningProfileService(profileRepository, languageRepository);
        var clock = new SystemClock();
        var dashboardService = new DashboardService(languageRepository, profileRepository, reviewStateRepository, clock, databasePath);

        return new MainWindowViewModel(databaseInitializer, languageService, profileService, dashboardService);
    }
}
