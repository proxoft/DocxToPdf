using System.Linq;
using Proxoft.DocxToPdf.Documents.Common;
using Proxoft.DocxToPdf.Documents.Paragraphs;
using Proxoft.DocxToPdf.Documents.Paragraphs.Drawings;
using Proxoft.DocxToPdf.Documents.Paragraphs.Fields;
using Proxoft.DocxToPdf.Documents.Shared;
using Proxoft.DocxToPdf.Layouts;
using Proxoft.DocxToPdf.Layouts.Paragraphs;
using Proxoft.DocxToPdf.LayoutsBuilders.Common;

namespace Proxoft.DocxToPdf.LayoutsBuilders.Paragraphs;

internal static class ElementLayoutBuilder
{
    public static float CalculateHeight(
        this Element element,
        FieldVariables fieldVariables,
        LayoutServices services)
    {
        (Size size, _) = services.CalculateBoundingSizeAndBaseline(element, fieldVariables);
        return size.Height;
    }

    public static ElementLayout CreateElementLayout(
        this Element element,
        FieldVariables fieldVariables,
        float maxAvailableWidth,
        LayoutServices services)
    {
        ElementLayout layout = element switch
        {
            Text t => t.CreateTextLayout(maxAvailableWidth, services),
            Field f => f.CreateFieldVariablesLayout(fieldVariables, services),
            InlineDrawing i => i.CreateDrawingLayout(maxAvailableWidth, services),
            Space s => s.CreateSpaceLayout(services),
            Break b => new BreakLayout(element.Id, b.BreakType, b.TextStyle),
            _ => element.CreateEmptyLayout(fieldVariables, services)
        };

        return layout;
    }

    public static ElementLayout CreateElementLayout(
        this Element element,
        FieldVariables fieldVariables,
        LayoutServices services)
    {
        (Size size, float baseLineOffset) = services.CalculateBoundingSizeAndBaseline(element, fieldVariables);

        Rectangle boundingBox = new(Position.Zero, size);
        ElementLayout layout = element switch
        {
            Text t => new TextLayout(element.Id, t.OriginalContent[0].Id, t.OriginalContent[^1].Id, size, baseLineOffset, boundingBox, baseLineOffset, t, Borders.None, LayoutPartition.StartEnd),
            InlineDrawing i => new ImageLayout(element.Id, i.Image, size, baseLineOffset, boundingBox, baseLineOffset, element.TextStyle, Borders.None),
            Space => new SpaceLayout(element.Id, size, baseLineOffset, boundingBox, baseLineOffset, Borders.None, element.TextStyle),
            PageNumberField => new PageNumberLayout(element.Id, fieldVariables.CurrentPage.ToString(), size, baseLineOffset, boundingBox, baseLineOffset, Borders.None, element.TextStyle, LayoutPartition.StartEnd),
            TotalPagesField => new TotalPagesLayout(element.Id, fieldVariables.TotalPages.ToString(), size, baseLineOffset, boundingBox, baseLineOffset, Borders.None, element.TextStyle, LayoutPartition.StartEnd),
            Break b => new BreakLayout(element.Id, b.BreakType, b.TextStyle),
            _ => new EmptyLayout(element.Id, boundingBox, element.TextStyle)
        };

        return layout;
    }

    public static FormattingMarksLayout CreateFormattingMarksLayout(this FormattingMarks formattingMarks, LayoutServices services)
    {
        (Size size, float baseLineOffset) = services.CalculateBoundingSizeAndBaseline(formattingMarks);
        Rectangle boundingBox = new(Position.Zero, size);

        return new FormattingMarksLayout(
            formattingMarks.Id,
            size,
            baseLineOffset,
            boundingBox,
            baseLineOffset,
            formattingMarks,
            Borders.None,
            LayoutPartition.StartEnd);

    }

    public static ElementLayout UpdateBoudingBox(this ElementLayout layout, float lineHeight, float lineBaseLineOffset)
    {
        Rectangle bb = layout.BoundingBox
            .SetHeight(lineHeight);

        return layout with
        {
            BoundingBox = bb,
            LineBaseLineOffset = lineBaseLineOffset,
        };
    }

    public static ElementLayout Update(this ElementLayout layout, Element[] allElements, FieldVariables fieldVariables, LayoutServices services) =>
        layout
            .Update(allElements.Single(e => e.Id == layout.Id), fieldVariables, services)
            .ResetOffset();

    private static ElementLayout Update(this ElementLayout layout, Element element, FieldVariables fieldVariables, LayoutServices services) =>
        layout is TotalPagesLayout
            ? element.CreateElementLayout(fieldVariables, services)
            : layout;

    private static ElementLayout CreateFieldVariablesLayout(this Field element, FieldVariables fieldVariables, LayoutServices services)
    {
        (Size size, float baseLineOffset) = services.CalculateBoundingSizeAndBaseline(element, fieldVariables);

        Rectangle boundingBox = new(Position.Zero, size);
        ElementLayout layout = element switch
        {
            PageNumberField => new PageNumberLayout(element.Id, fieldVariables.CurrentPage.ToString(), size, baseLineOffset, boundingBox, baseLineOffset, Borders.None, element.TextStyle, LayoutPartition.StartEnd),
            TotalPagesField => new TotalPagesLayout(element.Id, fieldVariables.TotalPages.ToString(), size, baseLineOffset, boundingBox, baseLineOffset, Borders.None, element.TextStyle, LayoutPartition.StartEnd),
            _ => new EmptyLayout(element.Id, boundingBox, element.TextStyle)
        };

        return layout;
    }

    private static ElementLayout CreateDrawingLayout(this InlineDrawing drawing, float maxAvailableWidth, LayoutServices services)
    {
        (Size size, float baseLineOffset) = services.CalculateBoundingSizeAndBaseline(drawing, FieldVariables.None);
        Rectangle boundingBox = new(Position.Zero, size);
        return new ImageLayout(drawing.Id, drawing.Image, size, baseLineOffset, boundingBox, baseLineOffset, drawing.TextStyle, Borders.None);
    }

    private static ElementLayout CreateSpaceLayout(this Space space, LayoutServices services)
    {
        (Size size, float baseLineOffset) = services.CalculateBoundingSizeAndBaseline(space, FieldVariables.None);
        Rectangle boundingBox = new(Position.Zero, size);
        return new SpaceLayout(space.Id, size, baseLineOffset, boundingBox, baseLineOffset, Borders.None, space.TextStyle);
    }

    private static ElementLayout CreateEmptyLayout(this Element element, FieldVariables fieldVariables, LayoutServices services)
    {
        (Size size, float baseLineOffset) = services.CalculateBoundingSizeAndBaseline(element, fieldVariables);
        Rectangle boundingBox = new(Position.Zero, size);
        return new EmptyLayout(element.Id, boundingBox, element.TextStyle);
    }
}
