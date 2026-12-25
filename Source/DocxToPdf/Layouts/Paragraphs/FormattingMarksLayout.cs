using Proxoft.DocxToPdf.Documents;
using Proxoft.DocxToPdf.Documents.Common;
using Proxoft.DocxToPdf.Documents.Paragraphs;
using Proxoft.DocxToPdf.Documents.Shared;

namespace Proxoft.DocxToPdf.Layouts.Paragraphs;

internal record FormattingMarksLayout(
    ModelId Id,
    Size Size,
    float BaselineOffset,
    Rectangle BoundingBox,
    float LineBaseLineOffset,
    FormattingMarks Text,
    Borders Borders,
    LayoutPartition Partition) : Layout(Id, BoundingBox, Borders, Partition)
{
    public static readonly FormattingMarksLayout None = new(ModelId.None, Size.Zero, 0, Rectangle.Empty, 0, FormattingMarks.None, Borders.None, LayoutPartition.StartEnd);
}
