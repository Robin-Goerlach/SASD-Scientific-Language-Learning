using Sasd.LanguageLearning.Domain.Common;
using Sasd.LanguageLearning.Domain.Enums;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Marks a word, phrase, grammar structure, or concept inside a text segment.
/// </summary>
/// <remarks>
/// An annotation is intentionally not the same as a dictionary entry. It is tied to one concrete text location.
/// Later milestones may connect annotations to reusable lexical entries and meanings.
/// </remarks>
public sealed class Annotation : Entity
{
    /// <summary>
    /// Creates a new annotation.
    /// </summary>
    public Annotation(Guid textSegmentId, int startIndex, int length, string selectedText, AnnotationType type, string? note = null)
    {
        TextSegmentId = textSegmentId;
        StartIndex = Guard.NotNegative(startIndex, nameof(startIndex));
        Length = length > 0 ? length : throw new ArgumentOutOfRangeException(nameof(length), length, "Length must be positive.");
        SelectedText = Guard.NotWhiteSpace(selectedText, nameof(selectedText));
        Type = type;
        Note = note?.Trim() ?? string.Empty;
    }

    /// <summary>Gets the segment that contains this annotation.</summary>
    public Guid TextSegmentId { get; private set; }

    /// <summary>Gets the character index at which the annotation starts.</summary>
    public int StartIndex { get; private set; }

    /// <summary>Gets the length of the annotated text selection.</summary>
    public int Length { get; private set; }

    /// <summary>Gets the selected text as it appeared in the source segment.</summary>
    public string SelectedText { get; private set; }

    /// <summary>Gets the annotation type.</summary>
    public AnnotationType Type { get; private set; }

    /// <summary>Gets the learner's note.</summary>
    public string Note { get; private set; }
}
