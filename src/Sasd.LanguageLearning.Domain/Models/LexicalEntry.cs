using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents a reusable lexical entry such as a lemma or phrase in one language.
/// </summary>
public sealed class LexicalEntry : Entity
{
    /// <summary>
    /// Creates a lexical entry.
    /// </summary>
    public LexicalEntry(Guid languageId, string lemma, string? partOfSpeech = null)
    {
        LanguageId = languageId;
        Lemma = Guard.NotWhiteSpace(lemma, nameof(lemma));
        NormalizedLemma = Lemma.ToLowerInvariant();
        PartOfSpeech = partOfSpeech?.Trim() ?? string.Empty;
    }

    /// <summary>Gets the language of the entry.</summary>
    public Guid LanguageId { get; private set; }

    /// <summary>Gets the human-readable lemma or phrase.</summary>
    public string Lemma { get; private set; }

    /// <summary>Gets the normalized form used for search and duplicate detection.</summary>
    public string NormalizedLemma { get; private set; }

    /// <summary>Gets an optional part-of-speech label.</summary>
    public string PartOfSpeech { get; private set; }
}
