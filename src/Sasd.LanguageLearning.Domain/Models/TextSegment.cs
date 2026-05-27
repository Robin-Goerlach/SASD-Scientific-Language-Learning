using Sasd.LanguageLearning.Domain.Common;
using Sasd.LanguageLearning.Domain.Enums;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents a smaller part of a document, such as a paragraph or sentence.
/// </summary>
public sealed class TextSegment : Entity
{
    /// <summary>
    /// Creates a new segment.
    /// </summary>
    public TextSegment(Guid sourceDocumentId, int segmentIndex, string text, TextSegmentKind kind)
    {
        SourceDocumentId = sourceDocumentId;
        SegmentIndex = Guard.NotNegative(segmentIndex, nameof(segmentIndex));
        Text = Guard.NotWhiteSpace(text, nameof(text));
        Kind = kind;
    }

    /// <summary>
    /// Creates a segment from persisted data.
    /// </summary>
    public TextSegment(Guid id, DateTimeOffset createdAt, Guid sourceDocumentId, int segmentIndex, string text, TextSegmentKind kind)
        : base(id, createdAt)
    {
        SourceDocumentId = sourceDocumentId;
        SegmentIndex = Guard.NotNegative(segmentIndex, nameof(segmentIndex));
        Text = Guard.NotWhiteSpace(text, nameof(text));
        Kind = kind;
    }

    /// <summary>Gets the parent document identifier.</summary>
    public Guid SourceDocumentId { get; private set; }

    /// <summary>Gets the stable order of the segment inside the document.</summary>
    public int SegmentIndex { get; private set; }

    /// <summary>Gets the segment text.</summary>
    public string Text { get; private set; }

    /// <summary>Gets the segment kind.</summary>
    public TextSegmentKind Kind { get; private set; }
}
