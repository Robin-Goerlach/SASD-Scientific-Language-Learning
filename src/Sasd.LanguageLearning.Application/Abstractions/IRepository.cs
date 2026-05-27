using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Application.Abstractions;

/// <summary>
/// Minimal asynchronous repository abstraction for aggregate persistence.
/// </summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
public interface IRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>Gets an entity by identifier.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lists all entities in this repository.</summary>
    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds a new entity.</summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing entity.</summary>
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Deletes an entity by identifier.</summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
