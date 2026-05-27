using Sasd.LanguageLearning.Application.Abstractions;

namespace Sasd.LanguageLearning.Infrastructure.Clock;

/// <summary>
/// Test helper clock with a fixed timestamp.
/// </summary>
public sealed class FixedClock : IClock
{
    /// <summary>
    /// Creates a fixed clock.
    /// </summary>
    public FixedClock(DateTimeOffset utcNow)
    {
        UtcNow = utcNow;
    }

    /// <inheritdoc />
    public DateTimeOffset UtcNow { get; private set; }

    /// <summary>
    /// Moves the clock to a new point in time.
    /// </summary>
    public void Set(DateTimeOffset utcNow) => UtcNow = utcNow;
}
