using Proxoft.DocxToPdf.Documents.Styles.Texts;

namespace Proxoft.DocxToPdf.Documents.Paragraphs;

internal sealed record  Text(
    ModelId Id,
    string Content,
    Character[] Characters,
    TextStyle TextStyle
) : Element(Id, TextStyle);
