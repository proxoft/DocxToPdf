using System.Linq;
using Proxoft.DocxToPdf.Layouts.Paragraphs;

namespace Proxoft.DocxToPdf.Tests.Assertions;

internal static class ParagraphAssertions
{
    extension(ParagraphLayout paragraph)
    {
        public ParagraphLayout TextShouldBeEmpty()
        {
            paragraph.GetText()
                .Should()
                .BeEmpty();

            return paragraph;
        }

        public ParagraphLayout TextShouldBe(string text)
        {
            paragraph.GetText()
                .Should()
                .Be(text);

            return paragraph;
        }

        public ParagraphLayout TextShouldStartAndEnd(string startText, string endText) =>
            paragraph
                .TextShouldStart(startText)
                .TextShouldEnd(endText);

        public ParagraphLayout TextShouldStart(string text)
        {
            paragraph
                .GetText()
                .Should()
                .StartWith(text);

            return paragraph;
        }

        public ParagraphLayout TextShouldEnd(string text)
        {
            paragraph
                .GetText()
                .Should()
                .EndWith(text);

            return paragraph;
        }

        public ParagraphLayout ShouldHaveLinesCount(int count)
        {
            paragraph.Lines
                .Should()
                .HaveCount(count);

            return paragraph;
        }
    }

    extension(LineLayout line)
    {
        public LineLayout TextShouldBeEmpty()
        {
            line.GetText()
                .Should()
                .BeEmpty();

            return line;
        }

        public LineLayout TextShouldStart(string text)
        {
            string lineText = line.GetText();
            lineText.Should().StartWith(text);
            return line;
        }

        public LineLayout TextShouldEnd(string text)
        {
            string lineText = line.GetText();
            lineText.Should().EndWith(text);
            return line;
        }
    }
}

file static class Helpers
{
    public static string GetText(this ParagraphLayout paragraph) =>
        paragraph.Lines
        .Select(l => l.GetText())
        .JoinToString();

    public static string GetText(this LineLayout line) =>
        string.Concat(line.Words.Select(w => w.GetText()));

    public static string GetText(this ElementLayout element) =>
        element switch
        {
            TextLayout t => t.Text.GetContent(),
            SpaceLayout => " ",
            FieldLayout p => p.Content,
            _ => "",
        };
}
