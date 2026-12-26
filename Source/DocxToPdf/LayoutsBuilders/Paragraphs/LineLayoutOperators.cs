using System.Linq;
using Proxoft.DocxToPdf.Documents;
using Proxoft.DocxToPdf.Layouts.Paragraphs;

namespace Proxoft.DocxToPdf.LayoutsBuilders.Paragraphs;

internal static class LineLayoutOperators
{
    public static bool ContainsUpdatableField(this LineLayout line) =>
        line.Words.Any(w => w is FieldLayout);

    public static (ModelId elementId, ModelId characterId) LastProcessedElementAndCharacterId(this LineLayout[] lines) =>
        lines.Length == 0
            ? (ModelId.None, ModelId.None)
            : lines.Last().LastProcessedElementAndCharacterId();

    public static (ModelId elementId, ModelId characterId) LastProcessedElementAndCharacterId(this LineLayout lineLayout)
    {
        if (lineLayout.Words.Length == 0) return (ModelId.None, ModelId.None);
        return lineLayout.Words.Last().LastProcessedElementAndCharacterId();
    }

    public static (ModelId elementId, ModelId characterId) LastProcessedElementAndCharacterId(this ElementLayout element)
    {
        ModelId elementId = element.Id;
        ModelId characterId = element is TextLayout tl
            ? tl.ToCharacter
            : ModelId.None;

        return (elementId, characterId);
    }
}
