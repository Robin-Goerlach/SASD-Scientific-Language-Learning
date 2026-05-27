namespace Sasd.LanguageLearning.Application.Dtos;

/// <summary>
/// Small read model used by the WPF shell dashboard.
/// </summary>
public sealed record ApplicationOverview(
    int LanguageCount,
    int LearningProfileCount,
    int DueReviewCount,
    string DatabasePath,
    string StatusText);
