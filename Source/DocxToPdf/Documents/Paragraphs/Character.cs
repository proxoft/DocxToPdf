using System.Diagnostics;
using Proxoft.DocxToPdf.Documents.Styles.Texts;

namespace Proxoft.DocxToPdf.Documents.Paragraphs;

[DebuggerDisplay("{Id}: {Content}")]
internal record Character(ModelId Id, char Content, TextStyle TextStyle) : Element(Id, TextStyle);
