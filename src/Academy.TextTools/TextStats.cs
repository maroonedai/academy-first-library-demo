namespace Academy.TextTools;

public static class TextStats
{
    private const char Apostrophe = '\'';

    public static int CountWords(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Words(text).Count();
    }

    public static IReadOnlyList<WordCount> TopWords(string text, int count)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);

        return Words(text)
            .Select(word => word.ToLowerInvariant())
            .GroupBy(word => word, StringComparer.Ordinal)
            .Select(group => new WordCount(group.Key, group.Count()))
            .OrderByDescending(item => item.Count)
            .ThenBy(item => item.Word, StringComparer.Ordinal)
            .Take(count)
            .ToList();
    }

    private static IEnumerable<string> Words(string text)
    {
        var start = -1;
        for (var i = 0; i <= text.Length; i++)
        {
            if (i < text.Length && IsWordChar(text, i))
            {
                if (start < 0) start = i;
                continue;
            }
            if (start >= 0) yield return text[start..i];
            start = -1;
        }
    }

    private static bool IsWordChar(string text, int i) =>
        char.IsLetterOrDigit(text[i]) || IsInnerApostrophe(text, i);

    private static bool IsInnerApostrophe(string text, int i) =>
        text[i] == Apostrophe
        && i > 0
        && i < text.Length - 1
        && char.IsLetterOrDigit(text[i - 1])
        && char.IsLetterOrDigit(text[i + 1]);
}
