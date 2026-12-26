using Proxoft.DocxToPdf.Documents.Styles.Texts;

namespace Proxoft.DocxToPdf.Documents.Paragraphs;

internal record FormattingMarks(
    ModelId Id,
    string Content,
    TextStyle TextStyle
) : Model(Id)
{
    public static readonly FormattingMarks None = new(ModelId.None, "", TextStyle.Default);
}
