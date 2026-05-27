namespace Sasd.LanguageLearning.Domain.Enums;

/// <summary>
/// Defines the exercise style of a review card.
/// </summary>
public enum ReviewCardKind
{
    /// <summary>The learner sees a target-language prompt and recalls the meaning.</summary>
    Recognition = 0,

    /// <summary>The learner sees a meaning and recalls the target-language expression.</summary>
    Production = 1,

    /// <summary>The learner completes a missing expression in context.</summary>
    Cloze = 2,

    /// <summary>The learner explains a concept in their own words.</summary>
    Explanation = 3
}
