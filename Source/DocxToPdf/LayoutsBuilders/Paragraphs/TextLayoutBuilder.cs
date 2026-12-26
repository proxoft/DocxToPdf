using DocumentFormat.OpenXml.Office2010.Drawing;
using Proxoft.DocxToPdf.Documents;
using Proxoft.DocxToPdf.Documents.Common;
using Proxoft.DocxToPdf.Documents.Paragraphs;
using Proxoft.DocxToPdf.Documents.Shared;
using Proxoft.DocxToPdf.Extensions;
using Proxoft.DocxToPdf.Layouts;
using Proxoft.DocxToPdf.Layouts.Paragraphs;
using Proxoft.DocxToPdf.LayoutsBuilders.Common;

namespace Proxoft.DocxToPdf.LayoutsBuilders.Paragraphs;

internal static class TextLayoutBuilder
{
    public static ElementLayout CreateTextLayout(this Text text, float maxAvailableWidth, LayoutServices services)
    {
        (Text cutText, Size size, float baseLineOffset, LayoutPartition layoutPartition) = text.SplitTextToFitAvailableWidth(maxAvailableWidth, services);
        Rectangle boundingBox = new(Position.Zero, size);

        return new TextLayout(
            cutText.Id,
            cutText.CharacterFrom,
            cutText.CharacterTo,
            size, baseLineOffset,
            boundingBox,
            baseLineOffset,
            cutText,
            Borders.None,
            layoutPartition
        );
    }

    private static (Text text, Size size, float baseLineOffset, LayoutPartition layoutPartition) SplitTextToFitAvailableWidth(this Text text, float maxAvailableWidth, LayoutServices services)
    {
        Text temp = text;
        (Size size, float baseLineOffset) = services.CalculateBoundingSizeAndBaseline(temp, FieldVariables.None);
        while(size.Width > maxAvailableWidth && temp.CanCutLastCharacter())
        {
            temp = temp.CutCharacterFromEnd();
            (size, baseLineOffset) = services.CalculateBoundingSizeAndBaseline(temp, FieldVariables.None);
        }

        LayoutPartition partition = LayoutPartition.Middle;
        if (temp.CharacterFrom == temp.OriginalContent[0].Id) partition |= LayoutPartition.Start;
        if (temp.CharacterTo == temp.OriginalContent[^1].Id) partition |= LayoutPartition.End;

        return (temp, size, baseLineOffset, partition);
    }
}

file static class TextFunctions
{
    extension(Text text)
    {
        public bool CanCutLastCharacter()
        {
            int startIndex = text.OriginalContent.IndexOf(c => c.Id == text.CharacterFrom);
            int endIndex = text.OriginalContent.IndexOf(c => c.Id == text.CharacterTo);

            return startIndex < endIndex;
        }

        public Text CutCharacterFromEnd()
        {
            int index = text.OriginalContent.IndexOf(c => c.Id == text.CharacterTo);
            ModelId characterTo = text.OriginalContent[index - 1].Id;
            return new Text(
                text.Id,
                text.OriginalContent,
                text.CharacterFrom,
                characterTo,
                text.TextStyle
            );
        }
    }
}
