using System.Collections.Generic;

namespace Proxoft.DocxToPdf.Tests.Assertions;

internal static class Extensions
{
    public static string JoinToString(this IEnumerable<string> items, string separator = "") =>
        string.Join(separator, items);
}
