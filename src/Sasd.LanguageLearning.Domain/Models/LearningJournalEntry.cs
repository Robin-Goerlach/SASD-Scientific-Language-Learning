using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents a metacognitive learning journal entry.
/// </summary>
/// <remarks>
/// The journal is a core "Scientific Learning" feature. It encourages planning, monitoring,
/// reflecting, and evidence-based improvement of learning habits.
/// </remarks>
public sealed class LearningJournalEntry : Entity
{
    /// <summary>
    /// Creates a new journal entry.
    /// </summary>
    public LearningJournalEntry(Guid learningProfileId, string title, string body, DateTimeOffset createdAt)
        : base(Guid.NewGuid(), createdAt)
    {
        LearningProfileId = learningProfileId;
        Title = Guard.NotWhiteSpace(title, nameof(title));
        Body = Guard.NotWhiteSpace(body, nameof(body));
    }

    /// <summary>Gets the profile to which this reflection belongs.</summary>
    public Guid LearningProfileId { get; private set; }

    /// <summary>Gets the journal entry title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the reflective journal text.</summary>
    public string Body { get; private set; }
}
