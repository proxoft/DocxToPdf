using System.Linq;
using Proxoft.DocxToPdf.Documents;
using Proxoft.DocxToPdf.Layouts.Paragraphs;

namespace Proxoft.DocxToPdf.LayoutsBuilders.Paragraphs;

internal static class LineLayoutOperators
{
    public static bool ContainsUpdatableField(this LineLayout line) =>
        line.Words.Any(w => w is FieldLayout);

    public static ModelId LastProcessedElementId(this LineLayout[] lines) =>
        lines.Length == 0
            ? ModelId.None
            : lines.Last().LastProcessedElementId();

    public static (ModelId elementId, ModelId characterId) LastProcessedElementId2(this LineLayout[] lines) =>
        lines.Length == 0
            ? (ModelId.None, ModelId.None)
            : lines.Last().LastProcessedElementId2();

    private static ModelId LastProcessedElementId(this LineLayout lineLayout) =>
        lineLayout.Words.Length == 0
            ? ModelId.None
            : lineLayout.Words.Last().ModelId;

    private static (ModelId elementId, ModelId characterId) LastProcessedElementId2(this LineLayout lineLayout)
    {
        if (lineLayout.Words.Length == 0) return (ModelId.None, ModelId.None);

        ElementLayout el = lineLayout.Words.Last();
        (ModelId elementId, ModelId characterId) x = el is TextLayout tl
            ? (tl.ModelId, tl.ToCharacter)
            : (el.ModelId, ModelId.None);

        return x;
    }
}
