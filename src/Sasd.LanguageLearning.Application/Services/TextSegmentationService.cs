using Sasd.LanguageLearning.Domain.Enums;
using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Services;

/// <summary>
/// Creates simple text segments from a source document.
/// </summary>
/// <remarks>
/// Milestone 1 deliberately segments by non-empty paragraphs. Sentence segmentation is language-dependent
/// and should be improved later instead of hiding complexity in a naive regular expression.
/// </remarks>
public sealed class TextSegmentationService
{
    /// <summary>
    /// Splits a document into paragraph segments.
    /// </summary>
    public IReadOnlyList<TextSegment> CreateParagraphSegments(SourceDocument document)
    {
        var paragraphs = document.Content
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();

        var result = new List<TextSegment>();
        for (var index = 0; index < paragraphs.Count; index++)
        {
            result.Add(new TextSegment(document.Id, index, paragraphs[index], TextSegmentKind.Paragraph));
        }

        return result;
    }
}
