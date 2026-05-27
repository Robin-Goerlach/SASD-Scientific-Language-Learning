using Sasd.LanguageLearning.Domain.Common;
using Sasd.LanguageLearning.Domain.Enums;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents one concrete review exercise generated from a learning item.
/// </summary>
public sealed class ReviewCard : Entity
{
    /// <summary>
    /// Creates a review card.
    /// </summary>
    public ReviewCard(Guid learningItemId, ReviewCardKind kind, string front, string back)
    {
        LearningItemId = learningItemId;
        Kind = kind;
        Front = Guard.NotWhiteSpace(front, nameof(front));
        Back = Guard.NotWhiteSpace(back, nameof(back));
    }

    /// <summary>Gets the learning item that this card trains.</summary>
    public Guid LearningItemId { get; private set; }

    /// <summary>Gets the exercise style.</summary>
    public ReviewCardKind Kind { get; private set; }

    /// <summary>Gets the front side shown first.</summary>
    public string Front { get; private set; }

    /// <summary>Gets the answer side.</summary>
    public string Back { get; private set; }
}
