using Proxoft.DocxToPdf.Documents.Styles.Borders;
using Proxoft.DocxToPdf.Layouts.Pages;
using Proxoft.DocxToPdf.Tests.Assertions;
using Proxoft.DocxToPdf.Tests.Tools;

namespace Proxoft.DocxToPdf.Tests;

[Collection("ParagraphTests")]
public class ParagraphV2Test
{
    private readonly DocxToPdfExecutor _executor = new(
        "Paragraphs/{0}.docx",
        "Paragraphs/{0}_v2.pdf",
        new()
        {
            // PageContentBorder = new BorderStyle(new Documents.Styles.Color("458976"), 1, Documents.Styles.Borders.LineStyle.Solid),
            // SectionBorder = new BorderStyle(new Documents.Styles.Color("FF0000"), 1, Documents.Styles.Borders.LineStyle.Solid),
            LineBorder = new BorderStyle(new Documents.Styles.Color("00FF00"), 1, Documents.Styles.Borders.LineStyle.Solid),
            //ParagraphBorder = new BorderStyle(new Documents.Styles.Color("FF0000"), 1, Documents.Styles.Borders.LineStyle.Solid),
            RenderWhitespaceCharacters = true,
            RenderParagraphCharacter = true,
        }
    );

    [Fact]
    public void Paragraph()
    {
        _executor.Convert("Paragraph", pages =>
        {
            pages.CountShouldBe(1);
            pages[0].ShouldContainSingleParagraph()
                .TextShouldStart("Lorem")
                .TextShouldEnd(" versions of Lorem Ipsum.");
        });
    }

    [Fact]
    public void DefaultStyles()
    {
        _executor.Convert("DefaultStyles", pages =>
        {
            pages
                .Should()
                .NotBeEmpty();
        });
    }

    [Fact]
    public void ParagraphSpacing()
    {
        _executor.Convert("ParagraphSpacing", pages =>
        {
            pages.CountShouldBe(1);

            PageLayout page = pages[0];

            page.ShouldContainParagraph(0)
                .TextShouldStart("Paragraph1")
                .TextShouldEnd("18pt.");

            page.ShouldContainParagraph(1)
                .TextShouldStart("Paragraph2")
                .TextShouldEnd("11.25pt");

            page.ShouldContainParagraph(2)
                .TextShouldStart("Paragraph3")
                .TextShouldEnd("30pt;");

            page.ShouldContainParagraph(3)
                .TextShouldStart("Paragraph4")
                .TextShouldEnd("50pt)");
        });
    }

    [Fact]
    public void ParagraphLineSpacing()
    {
        _executor.Convert("ParagraphLineSpacing", pages =>
        {
            pages
                .Should()
                .NotBeEmpty();
        });
    }

    [Fact]
    public void ParagraphOverPage()
    {
        _executor.Convert("ParagraphOverPage", pages =>
        {
            pages
                .Should()
                .NotBeEmpty();
        });
    }

    [Fact]
    public void ParagraphOverPageSimple()
    {
        _executor.Convert("ParagraphOverPageSimple", pages =>
        {
            pages
                .Should()
                .NotBeEmpty();
        });
    }

    [Fact]
    public void ParagraphFontStyles()
    {
        _executor.Convert("ParagraphFontStyles", pages =>
        {
            pages
                .Should()
                .NotBeEmpty();
        });
    }

    [Fact]
    public void ParagraphAlignments()
    {
        _executor.Convert("ParagraphAlignments", pages =>
        {
            pages
                .Should()
                .NotBeEmpty();
        });
    }

    [Fact]
    public void ParagraphWithWordsLongerThanWidth()
    {
        _executor.Convert(nameof(ParagraphWithWordsLongerThanWidth), pages =>
        {
            pages.CountShouldBe(1);
            pages[0].ShouldContainSingleParagraph()
                .TextShouldStart("LoremIpsum")
                .TextShouldEnd("VersionsOfLoremIpsum.");
        });
    }
}
