using System.Collections.Generic;
using System.Linq;
using Proxoft.DocxToPdf.Documents;
using Proxoft.DocxToPdf.Documents.Paragraphs;

namespace Proxoft.DocxToPdf.LayoutsBuilders.Paragraphs;

internal static class ElementFunctions
{
    public static IEnumerable<Element> PrepareUnprocessed(
        this IEnumerable<Element> elements,
        (ModelId elementId, ModelId characterId) lastProcessed
    )
    {
        bool skip = lastProcessed.elementId != ModelId.None;
        foreach(Element e in elements)
        {
            if(skip && e.Id != lastProcessed.elementId)
            {
                continue;
            }

            if(skip)
            {
                skip = false;
                (Element partialElement, bool isPartiallyUnprocessed) = e.CreatePartiallyUnprocessed(lastProcessed.characterId);
                if (isPartiallyUnprocessed) yield return partialElement;
                continue;
            }

            yield return e;
        }
    }

    private static (Element partialElement, bool isPartiallyUnprocessed) CreatePartiallyUnprocessed(this Element element, ModelId lastProcessedCharacter)
    {
        if (lastProcessedCharacter == ModelId.None) return (element, false);
        if (element is not Text text) return (element, false); // maybe throw?
        if (lastProcessedCharacter == text.CharacterTo) return (element, false);

        ModelId charFrom = text.OriginalContent
            .SkipWhile(c => c.Id != lastProcessedCharacter)
            .Skip(1)
            .First()
            .Id;

        Text t = new(element.Id, text.OriginalContent, charFrom, text.OriginalContent[^1].Id, element.TextStyle);
        return (t, true);
    }
}
