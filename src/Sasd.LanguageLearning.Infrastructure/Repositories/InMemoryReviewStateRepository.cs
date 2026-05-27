using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Infrastructure.Repositories;

/// <summary>
/// In-memory review state repository for tests and prototypes.
/// </summary>
public sealed class InMemoryReviewStateRepository : InMemoryRepository<ReviewState>, IReviewStateRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ReviewState>> ListDueAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var states = await ListAsync(cancellationToken);
        return states.Where(state => state.IsDue(now)).OrderBy(state => state.DueAt).ToList();
    }
}
