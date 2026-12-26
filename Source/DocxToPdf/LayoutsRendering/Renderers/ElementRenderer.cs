using PdfSharp.Drawing;
using Proxoft.DocxToPdf.Documents.Common;
using Proxoft.DocxToPdf.Documents.Styles;
using Proxoft.DocxToPdf.Documents.Styles.Texts;
using Proxoft.DocxToPdf.Layouts.Paragraphs;

namespace Proxoft.DocxToPdf.LayoutsRendering.Renderers;

internal static class ElementRenderer
{
    public static void RenderText(this ElementLayout layout, Position offset, XGraphics graphics, RenderOptions renderOptions)
    {
        string text = layout switch
        {
            TextLayout t => t.Text.GetContent(),
            SpaceLayout => renderOptions.RenderWhitespaceCharacters ? "·" : " ",
            FieldLayout f => f.Content,
            _ => ""
        };

        text.RenderText(
            layout.GetTextStyle(),
            layout.LineBaseLineOffset,
            offset,
            layout.Size,
            layout.BoundingBox,
            graphics
        );
    }

    public static void RenderText(this FormattingMarksLayout layout, Position offset, XGraphics graphics, RenderOptions renderOptions)
    {
        if (layout == FormattingMarksLayout.None) return;

        string text = layout.Text.Content;

        text.RenderText(
            layout.Text.TextStyle,
            layout.LineBaseLineOffset,
            offset,
            layout.Size,
            layout.BoundingBox,
            graphics
        );
    }

    private static void RenderText(
        this string text,
        TextStyle textStyle,
        float lineBaseLineOffset,
        Position offset,
        Size size,
        Rectangle boundingBox,
        XGraphics graphics)
    {
        XFont font = textStyle.ToXFont();
        XBrush brush = textStyle.Brush.ToXBrush();

        if (textStyle.Background != Color.Empty)
        {
            XBrush backgroundBrush = textStyle.Background.ToXBrush();
            XRect rect = boundingBox
                .MoveBy(offset.X, offset.Y)
                .ToXRect();

            graphics.DrawRectangle(backgroundBrush, rect);
        }

        // space layout can have resized bounding box due to justification
        // therefore it should be rendered in the middle of the bounding box
        float xDelta = boundingBox.Width - size.Width;
        Position position = new Position(boundingBox.X + xDelta / 2, boundingBox.Bottom - lineBaseLineOffset)
            .Shift(offset.X, offset.Y);

        graphics.DrawString(text, font, brush, position.ToXPoint());
    }
}
