using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Defines a concrete learning context, for example "English -> German" or "Scientific English".
/// </summary>
/// <remarks>
/// A profile keeps language direction, content, review state, statistics, and journal entries separate.
/// This is important because a learner may study several languages or domains in parallel.
/// </remarks>
public sealed class LearningProfile : Entity
{
    /// <summary>
    /// Creates a new learning profile.
    /// </summary>
    public LearningProfile(string name, Guid sourceLanguageId, Guid targetLanguageId, string? description = null)
    {
        Name = Guard.NotWhiteSpace(name, nameof(name));
        SourceLanguageId = sourceLanguageId;
        TargetLanguageId = targetLanguageId;
        Description = description?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Creates a profile from persisted data.
    /// </summary>
    public LearningProfile(Guid id, DateTimeOffset createdAt, string name, Guid sourceLanguageId, Guid targetLanguageId, string? description)
        : base(id, createdAt)
    {
        Name = Guard.NotWhiteSpace(name, nameof(name));
        SourceLanguageId = sourceLanguageId;
        TargetLanguageId = targetLanguageId;
        Description = description?.Trim() ?? string.Empty;
    }

    /// <summary>Gets the profile name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the language that is learned or read.</summary>
    public Guid SourceLanguageId { get; private set; }

    /// <summary>Gets the reference language used for explanations or translations.</summary>
    public Guid TargetLanguageId { get; private set; }

    /// <summary>Gets an optional profile description.</summary>
    public string Description { get; private set; }

    /// <summary>
    /// Updates the human-readable profile metadata.
    /// </summary>
    public void UpdateDescription(string name, string? description, DateTimeOffset changedAt)
    {
        Name = Guard.NotWhiteSpace(name, nameof(name));
        Description = description?.Trim() ?? string.Empty;
        Touch(changedAt);
    }
}
