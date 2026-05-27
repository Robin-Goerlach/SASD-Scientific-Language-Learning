using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Abstractions;

/// <summary>
/// Repository for learning profiles.
/// </summary>
public interface ILearningProfileRepository : IRepository<LearningProfile>
{
    /// <summary>
    /// Lists all profiles that use a given source language.
    /// </summary>
    Task<IReadOnlyList<LearningProfile>> ListBySourceLanguageAsync(Guid sourceLanguageId, CancellationToken cancellationToken = default);
}
