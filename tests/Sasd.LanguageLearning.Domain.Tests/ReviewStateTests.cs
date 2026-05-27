using Sasd.LanguageLearning.Domain.Enums;
using Sasd.LanguageLearning.Domain.Models;
using Xunit;

namespace Sasd.LanguageLearning.Domain.Tests;

/// <summary>
/// Tests the first scheduling behavior of review states.
/// </summary>
public sealed class ReviewStateTests
{
    [Fact]
    public void New_state_is_due_immediately()
    {
        var now = new DateTimeOffset(2026, 5, 27, 12, 0, 0, TimeSpan.Zero);
        var state = new ReviewState(Guid.NewGuid(), now);

        Assert.True(state.IsDue(now));
    }

    [Fact]
    public void Good_rating_schedules_first_success_for_tomorrow()
    {
        var now = new DateTimeOffset(2026, 5, 27, 12, 0, 0, TimeSpan.Zero);
        var state = new ReviewState(Guid.NewGuid(), now);

        state.ApplyReview(ReviewRating.Good, now);

        Assert.Equal(1, state.RepetitionCount);
        Assert.Equal(1, state.IntervalDays);
        Assert.Equal(now.AddDays(1), state.DueAt);
    }

    [Fact]
    public void Again_rating_resets_repetition_and_returns_card_soon()
    {
        var now = new DateTimeOffset(2026, 5, 27, 12, 0, 0, TimeSpan.Zero);
        var state = new ReviewState(Guid.NewGuid(), now);

        state.ApplyReview(ReviewRating.Good, now);
        state.ApplyReview(ReviewRating.Again, now.AddMinutes(5));

        Assert.Equal(0, state.RepetitionCount);
        Assert.Equal(1, state.LapseCount);
        Assert.Equal(now.AddMinutes(15), state.DueAt);
    }
}
