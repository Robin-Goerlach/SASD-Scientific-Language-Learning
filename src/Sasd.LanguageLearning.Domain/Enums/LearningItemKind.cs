namespace Sasd.LanguageLearning.Domain.Enums;

/// <summary>
/// Classifies what kind of knowledge a learning item represents.
/// </summary>
public enum LearningItemKind
{
    /// <summary>A single word or lemma.</summary>
    Word = 0,

    /// <summary>A multi-word expression or phrase.</summary>
    Phrase = 1,

    /// <summary>A grammar pattern or rule.</summary>
    GrammarPattern = 2,

    /// <summary>A scientific or domain-specific concept.</summary>
    ScientificConcept = 3,

    /// <summary>A complete example sentence.</summary>
    Sentence = 4
}
