using Sasd.LanguageLearning.Domain.Common;
using Sasd.LanguageLearning.Domain.Enums;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents a unit of knowledge that the learner wants to remember.
/// </summary>
/// <remarks>
/// A learning item is the semantic layer. One item can later generate several review cards
/// with different exercise directions such as recognition, production, or cloze deletion.
/// </remarks>
public sealed class LearningItem : Entity
{
    /// <summary>
    /// Creates a new learning item.
    /// </summary>
    public LearningItem(Guid learningProfileId, LearningItemKind kind, string prompt, string answer, string? context = null, Guid? annotationId = null)
    {
        LearningProfileId = learningProfileId;
        Kind = kind;
        Prompt = Guard.NotWhiteSpace(prompt, nameof(prompt));
        Answer = Guard.NotWhiteSpace(answer, nameof(answer));
        Context = context?.Trim() ?? string.Empty;
        AnnotationId = annotationId;
    }

    /// <summary>Gets the profile this item belongs to.</summary>
    public Guid LearningProfileId { get; private set; }

    /// <summary>Gets the optional source annotation.</summary>
    public Guid? AnnotationId { get; private set; }

    /// <summary>Gets the item type.</summary>
    public LearningItemKind Kind { get; private set; }

    /// <summary>Gets the learner-facing prompt.</summary>
    public string Prompt { get; private set; }

    /// <summary>Gets the expected answer or explanation.</summary>
    public string Answer { get; private set; }

    /// <summary>Gets optional context text.</summary>
    public string Context { get; private set; }
}
