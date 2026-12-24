using Proxoft.DocxToPdf.Documents.Styles.Texts;

namespace Proxoft.DocxToPdf.Documents.Paragraphs;

internal record FormattingMarks(
    ModelId Id,
    string Content,
    TextStyle TextStyle
) : Element(Id, TextStyle);
