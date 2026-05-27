using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Abstractions;

/// <summary>
/// Repository for source documents.
/// </summary>
public interface ISourceDocumentRepository : IRepository<SourceDocument>
{
    /// <summary>
    /// Lists documents belonging to a learning profile.
    /// </summary>
    Task<IReadOnlyList<SourceDocument>> ListByProfileAsync(Guid learningProfileId, CancellationToken cancellationToken = default);
}
