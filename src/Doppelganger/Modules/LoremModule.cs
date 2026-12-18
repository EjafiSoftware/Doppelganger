using Doppelganger.Data;

namespace Doppelganger.Modules;

/// <summary>Placeholder (lorem ipsum) text.</summary>
public sealed class LoremModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>A single word.</summary>
    public string Word() => Random.Pick(EnglishData.LoremWords);

    /// <summary>Several words.</summary>
    public string[] Words(int count = 3)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var words = new string[count];
        for (var i = 0; i < count; i++)
        {
            words[i] = Word();
        }

        return words;
    }

    /// <summary>A capitalized sentence ending in a period. Word count defaults to 4–12.</summary>
    public string Sentence(int? wordCount = null)
    {
        var count = wordCount ?? Random.Int(4, 12);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        return TextUtil.Capitalize(string.Join(' ', Words(count))) + ".";
    }

    /// <summary>Several sentences joined by spaces.</summary>
    public string Sentences(int count = 3) =>
        string.Join(' ', Enumerable.Range(0, count).Select(_ => Sentence()));

    /// <summary>A paragraph of <paramref name="sentenceCount"/> sentences (defaults to 3–6).</summary>
    public string Paragraph(int? sentenceCount = null) => Sentences(sentenceCount ?? Random.Int(3, 6));

    /// <summary>Several paragraphs separated by blank lines.</summary>
    public string Paragraphs(int count = 3) =>
        string.Join(Environment.NewLine + Environment.NewLine, Enumerable.Range(0, count).Select(_ => Paragraph()));

    /// <summary>Text no longer than <paramref name="maxLength"/> characters, cut on a word boundary.</summary>
    public string Text(int maxLength = 200)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, 1);
        var text = Paragraph();
        while (text.Length < maxLength)
        {
            text += " " + Paragraph();
        }

        var cut = text[..maxLength];
        var lastSpace = cut.LastIndexOf(' ');
        return (lastSpace > 0 ? cut[..lastSpace] : cut).TrimEnd('.', ',', ' ');
    }
}
