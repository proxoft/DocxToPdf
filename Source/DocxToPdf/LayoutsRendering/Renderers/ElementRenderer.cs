using PdfSharp.Drawing;
using Proxoft.DocxToPdf.Documents.Common;
using Proxoft.DocxToPdf.Documents.Styles;
using Proxoft.DocxToPdf.Layouts.Paragraphs;

namespace Proxoft.DocxToPdf.LayoutsRendering.Renderers;

internal static class ElementRenderer
{
    public static void RenderText(this ElementLayout layout, Position offset, XGraphics graphics, RenderOptions renderOptions)
    {
        XFont font = layout.GetTextStyle().ToXFont();
        XBrush brush = layout.GetTextStyle().Brush.ToXBrush();

        string text = layout switch
        {
            TextLayout t => t.Text.Content,
            FormattingMarksLayout f => f.Text.Content,
            SpaceLayout => renderOptions.RenderWhitespaceCharacters ? "·" : " ",
            FieldLayout f => f.Content,
            _ => ""
        };

        if(layout.GetTextStyle().Background != Color.Empty)
        {
            XBrush backgroundBrush = layout.GetTextStyle().Background.ToXBrush();
            XRect rect = layout.BoundingBox
                .MoveBy(offset.X, offset.Y)
                .ToXRect();

            graphics.DrawRectangle(backgroundBrush, rect);
        }

        // space layout can have resized bounding box due to justification
        // therefore it should be rendered in the middle of the bounding box
        float xDelta = layout.BoundingBox.Width - layout.Size.Width;
        Position position = new Position(layout.BoundingBox.X + xDelta / 2, layout.BoundingBox.Bottom - layout.LineBaseLineOffset)
            .Shift(offset.X, offset.Y);

        graphics.DrawString(text, font, brush, position.ToXPoint());
    }
}
