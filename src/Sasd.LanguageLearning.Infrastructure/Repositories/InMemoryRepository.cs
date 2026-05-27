using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Infrastructure.Repositories;

/// <summary>
/// Simple in-memory repository useful for tests and early prototypes.
/// </summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
public class InMemoryRepository<TEntity> : IRepository<TEntity>
    where TEntity : Entity
{
    private readonly Dictionary<Guid, TEntity> _entities = new();

    /// <inheritdoc />
    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _entities.TryGetValue(id, out var entity);
        return Task.FromResult(entity);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<TEntity>>(_entities.Values.ToList());
    }

    /// <inheritdoc />
    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        _entities.Add(entity.Id, entity);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _entities.Remove(id);
        return Task.CompletedTask;
    }
}
