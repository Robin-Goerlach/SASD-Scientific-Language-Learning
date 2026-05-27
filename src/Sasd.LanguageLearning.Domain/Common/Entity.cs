namespace Sasd.LanguageLearning.Domain.Common;

/// <summary>
/// Base class for domain entities that have a stable identity.
/// </summary>
/// <remarks>
/// The class intentionally contains only very small technical metadata.
/// Business rules should remain inside the concrete domain entities or services.
/// </remarks>
public abstract class Entity
{
    /// <summary>
    /// Initializes a new domain entity with a generated identifier.
    /// </summary>
    protected Entity()
        : this(Guid.NewGuid(), DateTimeOffset.UtcNow)
    {
    }

    /// <summary>
    /// Initializes a domain entity with an existing identifier.
    /// This constructor is mainly used when data is loaded from persistence.
    /// </summary>
    /// <param name="id">Stable entity identifier.</param>
    /// <param name="createdAt">Creation timestamp.</param>
    protected Entity(Guid id, DateTimeOffset createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    /// <summary>
    /// Gets the stable entity identifier.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Gets the timestamp at which the entity was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; protected set; }

    /// <summary>
    /// Gets the timestamp at which the entity was last changed.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>
    /// Marks the entity as changed at the supplied timestamp.
    /// </summary>
    /// <param name="changedAt">Timestamp of the change.</param>
    public void Touch(DateTimeOffset changedAt)
    {
        UpdatedAt = changedAt;
    }
}
