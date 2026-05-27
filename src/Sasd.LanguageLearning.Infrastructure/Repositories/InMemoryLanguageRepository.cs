using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Infrastructure.Repositories;

/// <summary>
/// In-memory language repository for tests and prototypes.
/// </summary>
public sealed class InMemoryLanguageRepository : InMemoryRepository<Language>, ILanguageRepository
{
    /// <inheritdoc />
    public async Task<Language?> FindByIsoCodeAsync(string isoCode, CancellationToken cancellationToken = default)
    {
        var normalized = isoCode.Trim().ToLowerInvariant();
        var languages = await ListAsync(cancellationToken);
        return languages.FirstOrDefault(language => language.IsoCode == normalized);
    }
}
