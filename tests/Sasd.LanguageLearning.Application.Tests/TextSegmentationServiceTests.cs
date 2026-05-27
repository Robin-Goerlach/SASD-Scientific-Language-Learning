using Sasd.LanguageLearning.Application.Services;
using Sasd.LanguageLearning.Domain.Enums;
using Sasd.LanguageLearning.Domain.Models;
using Xunit;

namespace Sasd.LanguageLearning.Application.Tests;

/// <summary>
/// Tests the first paragraph segmentation behavior.
/// </summary>
public sealed class TextSegmentationServiceTests
{
    [Fact]
    public void Create_paragraph_segments_ignores_empty_lines_and_preserves_order()
    {
        var document = new SourceDocument(
            Guid.NewGuid(),
            "Test Text",
            "First paragraph.\n\nSecond paragraph.\nThird paragraph.");
        var service = new TextSegmentationService();

        var segments = service.CreateParagraphSegments(document);

        Assert.Equal(3, segments.Count);
        Assert.Equal(0, segments[0].SegmentIndex);
        Assert.Equal("First paragraph.", segments[0].Text);
        Assert.Equal(TextSegmentKind.Paragraph, segments[0].Kind);
    }
}
