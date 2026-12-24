namespace Ejafi.Lookalike.AutoFill;

internal sealed class MemberName
{
    private readonly string[] _words;

    public MemberName(string name)
    {
        _words = [.. SplitWords(name)];
        Whole = string.Concat(_words);
    }

    public string Whole { get; }

    public bool HasAny(string[] words) => Array.Exists(_words, words.Contains);

    public T? FindLongestEnding<T>(Func<string, T?> find)
        where T : class
    {
        for (var start = 0; start < _words.Length; start++)
        {
            if (find(string.Concat(_words[start..])) is { } match)
            {
                return match;
            }
        }

        return null;
    }

    private static IEnumerable<string> SplitWords(string name)
    {
        var start = 0;
        for (var i = 1; i <= name.Length; i++)
        {
            if (i < name.Length && !IsWordStart(name, i))
            {
                continue;
            }

            var word = name[start..i].Trim('_');
            if (word.Length > 0)
            {
                yield return word.ToLowerInvariant();
            }

            start = i;
        }
    }

    private static bool IsWordStart(string name, int index) =>
        name[index - 1] == '_' ||
        (char.IsUpper(name[index]) &&
            (!char.IsUpper(name[index - 1]) || (index + 1 < name.Length && char.IsLower(name[index + 1]))));
}
