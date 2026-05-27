using Sasd.LanguageLearning.Domain.Common;
using Sasd.LanguageLearning.Domain.Enums;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Stores scheduling information for a review card.
/// </summary>
/// <remarks>
/// Milestone 1 uses a deliberately small SM-2-inspired algorithm.
/// The details can be replaced later without changing the rest of the domain model.
/// </remarks>
public sealed class ReviewState : Entity
{
    /// <summary>
    /// Creates a new review state for a card that is due immediately.
    /// </summary>
    public ReviewState(Guid reviewCardId, DateTimeOffset createdAt)
    {
        ReviewCardId = reviewCardId;
        DueAt = createdAt;
        IntervalDays = 0;
        EaseFactor = 2.5m;
        RepetitionCount = 0;
        LapseCount = 0;
    }

    /// <summary>Gets the card this state belongs to.</summary>
    public Guid ReviewCardId { get; private set; }

    /// <summary>Gets the next due timestamp.</summary>
    public DateTimeOffset DueAt { get; private set; }

    /// <summary>Gets the current interval in days.</summary>
    public int IntervalDays { get; private set; }

    /// <summary>Gets the current ease factor used by the scheduler.</summary>
    public decimal EaseFactor { get; private set; }

    /// <summary>Gets the number of successful repetitions.</summary>
    public int RepetitionCount { get; private set; }

    /// <summary>Gets how often the card was forgotten.</summary>
    public int LapseCount { get; private set; }

    /// <summary>Gets when the card was reviewed last.</summary>
    public DateTimeOffset? LastReviewedAt { get; private set; }

    /// <summary>
    /// Applies a learner rating and calculates the next due date.
    /// </summary>
    /// <param name="rating">Learner's self-rating.</param>
    /// <param name="reviewedAt">Time of review.</param>
    public void ApplyReview(ReviewRating rating, DateTimeOffset reviewedAt)
    {
        LastReviewedAt = reviewedAt;

        if (rating == ReviewRating.Again)
        {
            // Forgotten cards return quickly and lose a little ease.
            LapseCount++;
            RepetitionCount = 0;
            IntervalDays = 0;
            EaseFactor = Math.Max(1.3m, EaseFactor - 0.2m);
            DueAt = reviewedAt.AddMinutes(10);
            Touch(reviewedAt);
            return;
        }

        RepetitionCount++;

        if (rating == ReviewRating.Hard)
        {
            EaseFactor = Math.Max(1.3m, EaseFactor - 0.15m);
            IntervalDays = Math.Max(1, IntervalDays == 0 ? 1 : (int)Math.Ceiling(IntervalDays * 1.2));
        }
        else if (rating == ReviewRating.Good)
        {
            IntervalDays = RepetitionCount switch
            {
                1 => 1,
                2 => 3,
                _ => Math.Max(4, (int)Math.Round(IntervalDays * EaseFactor))
            };
        }
        else if (rating == ReviewRating.Easy)
        {
            EaseFactor += 0.15m;
            IntervalDays = RepetitionCount switch
            {
                1 => 2,
                2 => 5,
                _ => Math.Max(6, (int)Math.Round(IntervalDays * EaseFactor * 1.3m))
            };
        }

        DueAt = reviewedAt.AddDays(IntervalDays);
        Touch(reviewedAt);
    }

    /// <summary>
    /// Determines whether the card is currently due.
    /// </summary>
    public bool IsDue(DateTimeOffset now) => DueAt <= now;
}
