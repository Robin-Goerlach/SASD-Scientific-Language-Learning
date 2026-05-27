using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents one meaning of a lexical entry.
/// </summary>
/// <remarks>
/// A word may have several meanings. Keeping meanings separate avoids mixing unrelated translations.
/// </remarks>
public sealed class Meaning : Entity
{
    /// <summary>
    /// Creates a new meaning for a lexical entry.
    /// </summary>
    public Meaning(Guid lexicalEntryId, string definition, string? domain = null, string? exampleSentence = null)
    {
        LexicalEntryId = lexicalEntryId;
        Definition = Guard.NotWhiteSpace(definition, nameof(definition));
        Domain = domain?.Trim() ?? string.Empty;
        ExampleSentence = exampleSentence?.Trim() ?? string.Empty;
    }

    /// <summary>Gets the lexical entry to which this meaning belongs.</summary>
    public Guid LexicalEntryId { get; private set; }

    /// <summary>Gets a short explanation of the meaning.</summary>
    public string Definition { get; private set; }

    /// <summary>Gets an optional subject domain such as biology, informatics, or everyday language.</summary>
    public string Domain { get; private set; }

    /// <summary>Gets an optional example sentence.</summary>
    public string ExampleSentence { get; private set; }
}
