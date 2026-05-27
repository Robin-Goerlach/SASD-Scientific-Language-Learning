using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents an imported or manually created text used for language learning.
/// </summary>
public sealed class SourceDocument : Entity
{
    /// <summary>
    /// Creates a new source document.
    /// </summary>
    public SourceDocument(Guid learningProfileId, string title, string content, string sourceType = "manual", string? sourceReference = null)
    {
        LearningProfileId = learningProfileId;
        Title = Guard.NotWhiteSpace(title, nameof(title));
        Content = Guard.NotWhiteSpace(content, nameof(content));
        SourceType = Guard.NotWhiteSpace(sourceType, nameof(sourceType));
        SourceReference = sourceReference?.Trim() ?? string.Empty;
        ImportedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Creates a document from persisted data.
    /// </summary>
    public SourceDocument(Guid id, DateTimeOffset createdAt, Guid learningProfileId, string title, string content, string sourceType, string? sourceReference, DateTimeOffset importedAt)
        : base(id, createdAt)
    {
        LearningProfileId = learningProfileId;
        Title = Guard.NotWhiteSpace(title, nameof(title));
        Content = Guard.NotWhiteSpace(content, nameof(content));
        SourceType = Guard.NotWhiteSpace(sourceType, nameof(sourceType));
        SourceReference = sourceReference?.Trim() ?? string.Empty;
        ImportedAt = importedAt;
    }

    /// <summary>Gets the profile this document belongs to.</summary>
    public Guid LearningProfileId { get; private set; }

    /// <summary>Gets the document title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the raw text content.</summary>
    public string Content { get; private set; }

    /// <summary>Gets the source type, for example manual, web, pdf, rss, or text-file.</summary>
    public string SourceType { get; private set; }

    /// <summary>Gets an optional source reference such as a URL, file name, or citation note.</summary>
    public string SourceReference { get; private set; }

    /// <summary>Gets when the text was imported.</summary>
    public DateTimeOffset ImportedAt { get; private set; }
}
