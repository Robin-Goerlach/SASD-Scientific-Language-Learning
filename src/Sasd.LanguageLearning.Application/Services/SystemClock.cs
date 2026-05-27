using Sasd.LanguageLearning.Application.Abstractions;

namespace Sasd.LanguageLearning.Application.Services;

/// <summary>
/// Default clock implementation that returns the current system time.
/// </summary>
public sealed class SystemClock : IClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
