namespace Sasd.LanguageLearning.Domain.Enums;

/// <summary>
/// Describes how a piece of imported text was segmented.
/// </summary>
public enum TextSegmentKind
{
    /// <summary>An entire paragraph.</summary>
    Paragraph = 0,

    /// <summary>A single sentence.</summary>
    Sentence = 1,

    /// <summary>A heading or title line.</summary>
    Heading = 2
}
