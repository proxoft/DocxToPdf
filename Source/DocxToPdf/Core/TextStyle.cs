using System.Drawing;

namespace Proxoft.DocxToPdf.Core;

internal class TextStyle(Font font, Color brush, Color background)
{
    public Font Font { get; } = font;
    public Color Brush { get; } = brush;
    public Color Background { get; } = background;

    public double CellAscent
    {
        get
        {
            double ca = this.Font.SizeInPoints * (double)this.Font.FontFamily.GetCellAscent(this.Font.Style) / this.Font.FontFamily.GetEmHeight(this.Font.Style);
            return ca;
        }
    }

    public Size MeasureText(string text)
    {
        SizeF sizeF = GraphicsService.MeasureString(text, this.Font);
        return new Size(sizeF.Width, sizeF.Height);
    }

    public TextStyle WithChanged(Font? font = null, Color? brush = null, Color? background = null)
    {
        return new TextStyle(
            font ?? this.Font,
            brush ?? this.Brush,
            background ?? this.Background);
    }

    public static TextStyle Default() =>
        new(new Font("Arial", 11, FontStyle.Regular), Color.Black, Color.Empty);
}
