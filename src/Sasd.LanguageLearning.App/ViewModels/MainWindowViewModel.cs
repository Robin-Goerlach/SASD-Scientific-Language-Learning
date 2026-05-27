using System.Windows.Input;
using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Application.Services;

namespace Sasd.LanguageLearning.App.ViewModels;

/// <summary>
/// ViewModel for the application shell.
/// </summary>
public sealed class MainWindowViewModel : ObservableObject
{
    private readonly IDatabaseInitializer _databaseInitializer;
    private readonly LanguageService _languageService;
    private readonly LearningProfileService _profileService;
    private readonly DashboardService _dashboardService;

    private string _statusText = "Wird geladen...";
    private string _databasePath = string.Empty;
    private int _languageCount;
    private int _profileCount;
    private int _dueReviewCount;

    /// <summary>
    /// Creates the ViewModel.
    /// </summary>
    public MainWindowViewModel(
        IDatabaseInitializer databaseInitializer,
        LanguageService languageService,
        LearningProfileService profileService,
        DashboardService dashboardService)
    {
        _databaseInitializer = databaseInitializer;
        _languageService = languageService;
        _profileService = profileService;
        _dashboardService = dashboardService;
        InitializeCommand = new AsyncRelayCommand(InitializeAsync);
    }

    /// <summary>
    /// Gets the command that initializes starter data.
    /// </summary>
    public ICommand InitializeCommand { get; }

    /// <summary>Gets the current status text.</summary>
    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    /// <summary>Gets the SQLite database path.</summary>
    public string DatabasePath
    {
        get => _databasePath;
        private set => SetProperty(ref _databasePath, value);
    }

    /// <summary>Gets the number of configured languages.</summary>
    public int LanguageCount
    {
        get => _languageCount;
        private set => SetProperty(ref _languageCount, value);
    }

    /// <summary>Gets the number of learning profiles.</summary>
    public int ProfileCount
    {
        get => _profileCount;
        private set => SetProperty(ref _profileCount, value);
    }

    /// <summary>Gets the number of currently due reviews.</summary>
    public int DueReviewCount
    {
        get => _dueReviewCount;
        private set => SetProperty(ref _dueReviewCount, value);
    }

    /// <summary>Gets a small footer text.</summary>
    public string FooterText => "SASD Scientific Language Learning · Local-first · Milestone 1";

    /// <summary>
    /// Initializes database schema, starter languages, starter profile, and dashboard data.
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            StatusText = "Initialisiere lokale Datenbank...";
            await _databaseInitializer.InitializeAsync();
            await _languageService.EnsureStarterLanguagesAsync();
            await _profileService.EnsureStarterProfileAsync();
            await RefreshOverviewAsync();
        }
        catch (Exception ex)
        {
            // For Milestone 1 we show the error in the shell. Later milestones should add structured logging.
            StatusText = "Fehler beim Initialisieren: " + ex.Message;
        }
    }

    private async Task RefreshOverviewAsync()
    {
        var overview = await _dashboardService.LoadOverviewAsync();
        LanguageCount = overview.LanguageCount;
        ProfileCount = overview.LearningProfileCount;
        DueReviewCount = overview.DueReviewCount;
        DatabasePath = overview.DatabasePath;
        StatusText = overview.StatusText;
    }
}
