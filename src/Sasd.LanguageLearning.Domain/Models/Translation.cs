using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents one translation or paraphrase of a meaning in a target language.
/// </summary>
public sealed class Translation : Entity
{
    /// <summary>
    /// Creates a translation.
    /// </summary>
    public Translation(Guid meaningId, Guid targetLanguageId, string text, string? note = null)
    {
        MeaningId = meaningId;
        TargetLanguageId = targetLanguageId;
        Text = Guard.NotWhiteSpace(text, nameof(text));
        Note = note?.Trim() ?? string.Empty;
    }

    /// <summary>Gets the meaning that is translated.</summary>
    public Guid MeaningId { get; private set; }

    /// <summary>Gets the target language of the translation.</summary>
    public Guid TargetLanguageId { get; private set; }

    /// <summary>Gets the translated text or paraphrase.</summary>
    public string Text { get; private set; }

    /// <summary>Gets an optional translation note.</summary>
    public string Note { get; private set; }
}
