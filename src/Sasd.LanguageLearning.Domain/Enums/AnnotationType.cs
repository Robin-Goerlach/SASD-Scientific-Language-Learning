namespace Sasd.LanguageLearning.Domain.Enums;

/// <summary>
/// Describes the type of a user annotation inside a source text.
/// </summary>
public enum AnnotationType
{
    /// <summary>A normal vocabulary or phrase annotation.</summary>
    Vocabulary = 0,

    /// <summary>A grammar-related annotation.</summary>
    Grammar = 1,

    /// <summary>A note about style, register, or usage.</summary>
    Usage = 2,

    /// <summary>A scientific or technical concept annotation.</summary>
    ScientificConcept = 3,

    /// <summary>A free-form personal note.</summary>
    Note = 4
}
