namespace Sasd.LanguageLearning.Domain.Enums;

/// <summary>
/// Learner self-rating after a review attempt.
/// </summary>
public enum ReviewRating
{
    /// <summary>The card was forgotten and should come back soon.</summary>
    Again = 0,

    /// <summary>The card was remembered with difficulty.</summary>
    Hard = 1,

    /// <summary>The card was remembered correctly.</summary>
    Good = 2,

    /// <summary>The card was easy and can be scheduled further into the future.</summary>
    Easy = 3
}
