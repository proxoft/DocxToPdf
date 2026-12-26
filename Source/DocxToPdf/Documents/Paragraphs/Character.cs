using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Proxoft.DocxToPdf.Documents.Styles.Texts;

namespace Proxoft.DocxToPdf.Documents.Paragraphs;

[DebuggerDisplay("{Id}: {Content}")]
internal record Character(ModelId Id, char Content, TextStyle TextStyle) : Element(Id, TextStyle);

internal static class CharacterFunctions
{
    extension(IEnumerable<Character> characters)
    {
        public string GetString() =>
            string.Join("", characters.Select(c => c.Content));
    }
}
