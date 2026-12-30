using System.Linq;

namespace NogginSign.Protocols;

internal static class Helpers
{
    public static string Repeat(this string value, int times)
    {
        return string.Concat(Enumerable.Repeat(value, times));
    }
}
