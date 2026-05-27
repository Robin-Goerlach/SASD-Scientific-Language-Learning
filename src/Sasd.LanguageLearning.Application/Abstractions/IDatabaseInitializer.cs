namespace Sasd.LanguageLearning.Application.Abstractions;

/// <summary>
/// Initializes the local database schema.
/// </summary>
public interface IDatabaseInitializer
{
    /// <summary>
    /// Creates or updates the database schema.
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
