using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Abstractions;

/// <summary>
/// Repository for supported languages.
/// </summary>
public interface ILanguageRepository : IRepository<Language>
{
    /// <summary>
    /// Finds a language by normalized ISO/IETF code.
    /// </summary>
    Task<Language?> FindByIsoCodeAsync(string isoCode, CancellationToken cancellationToken = default);
}
