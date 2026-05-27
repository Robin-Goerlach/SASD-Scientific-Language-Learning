using Sasd.LanguageLearning.Domain.Common;
using Sasd.LanguageLearning.Domain.Enums;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Immutable log entry for one card review attempt.
/// </summary>
public sealed class ReviewAttempt : Entity
{
    /// <summary>
    /// Creates a review attempt log entry.
    /// </summary>
    public ReviewAttempt(Guid reviewCardId, ReviewRating rating, DateTimeOffset reviewedAt, DateTimeOffset previousDueAt, DateTimeOffset newDueAt)
    {
        ReviewCardId = reviewCardId;
        Rating = rating;
        ReviewedAt = reviewedAt;
        PreviousDueAt = previousDueAt;
        NewDueAt = newDueAt;
    }

    /// <summary>Gets the reviewed card identifier.</summary>
    public Guid ReviewCardId { get; private set; }

    /// <summary>Gets the learner's rating.</summary>
    public ReviewRating Rating { get; private set; }

    /// <summary>Gets when the review happened.</summary>
    public DateTimeOffset ReviewedAt { get; private set; }

    /// <summary>Gets the due date before applying the rating.</summary>
    public DateTimeOffset PreviousDueAt { get; private set; }

    /// <summary>Gets the due date after applying the rating.</summary>
    public DateTimeOffset NewDueAt { get; private set; }
}
