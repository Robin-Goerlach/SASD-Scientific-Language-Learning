namespace Sasd.LanguageLearning.Application.Abstractions;

/// <summary>
/// Provides the current time in a testable way.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Gets the current UTC time.
    /// </summary>
    DateTimeOffset UtcNow { get; }
}
