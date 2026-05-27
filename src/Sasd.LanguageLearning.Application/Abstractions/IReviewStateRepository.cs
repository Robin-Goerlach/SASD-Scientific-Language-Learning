using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Abstractions;

/// <summary>
/// Repository for review scheduling state.
/// </summary>
public interface IReviewStateRepository : IRepository<ReviewState>
{
    /// <summary>
    /// Lists all review states that are due at or before the supplied time.
    /// </summary>
    Task<IReadOnlyList<ReviewState>> ListDueAsync(DateTimeOffset now, CancellationToken cancellationToken = default);
}
