using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Proxoft.DocxToPdf.Documents.Styles.Texts;

namespace Proxoft.DocxToPdf.Documents.Paragraphs;

[DebuggerDisplay("{Id}: {GetContent()}")]
internal sealed record  Text(
    ModelId Id,
    Character[] OriginalContent,
    ModelId CharacterFrom,
    ModelId CharacterTo,
    TextStyle TextStyle
) : Element(Id, TextStyle)
{
    public string GetContent() => this.OriginalContent
        .SkipWhile(c => c.Id != this.CharacterFrom)
        .TakeUntil(c => c.Id == this.CharacterTo)
        .GetString();
}

file static class EnumerableExtensions
{
    public static IEnumerable<T> TakeUntil<T>(
        this IEnumerable<T> source,
        Func<T, bool> predicate)
    {
        foreach (T item in source)
        {
            yield return item;
            if (predicate(item))
                yield break;
        }
    }
}