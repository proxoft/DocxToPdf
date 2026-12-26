using System.Drawing;

namespace Proxoft.DocxToPdf;

internal static class GraphicsService
{
    private static readonly object _lock = new();
    private static readonly Graphics _graphics;
    private static readonly StringFormat _stringFormat;


    static GraphicsService()
    {
        Bitmap b = new(1, 1);
        _graphics = Graphics.FromImage(b);
        _graphics.PageUnit = GraphicsUnit.Point;

        _stringFormat = StringFormat.GenericTypographic;
        _stringFormat.Alignment = StringAlignment.Center;
        _stringFormat.Trimming = StringTrimming.None;
        _stringFormat.FormatFlags = StringFormatFlags.MeasureTrailingSpaces;
    }

    public static SizeF MeasureString(string text, Font font)
    {
        SizeF sizeF;
        lock (_lock)
        {
            sizeF = _graphics.MeasureString(text, font, PointF.Empty, _stringFormat);
        }

        return sizeF;
    }
}
