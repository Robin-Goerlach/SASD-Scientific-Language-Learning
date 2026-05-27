using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Infrastructure.Repositories;

/// <summary>
/// In-memory profile repository for tests and prototypes.
/// </summary>
public sealed class InMemoryLearningProfileRepository : InMemoryRepository<LearningProfile>, ILearningProfileRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<LearningProfile>> ListBySourceLanguageAsync(Guid sourceLanguageId, CancellationToken cancellationToken = default)
    {
        var profiles = await ListAsync(cancellationToken);
        return profiles.Where(profile => profile.SourceLanguageId == sourceLanguageId).ToList();
    }
}
