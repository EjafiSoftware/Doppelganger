using System.Text;

namespace Ejafi.Lookalike.Generators;

/// <summary>Fills free-text fields with lorem ipsum placeholder text.</summary>
public readonly struct TextModule(Generator generator)
{
    private const int MinSentenceWords = 4;
    private const int MaxSentenceWords = 12;
    private const int MinTitleWords = 2;
    private const int MaxTitleWords = 5;
    private const int MinParagraphSentences = 3;
    private const int MaxParagraphSentences = 6;

    private static readonly char[] _trailingPunctuation = ['.', ',', ' '];

    private RandomSource Random => generator.Random;

    /// <summary>Supplies one lowercase lorem ipsum word.</summary>
    public string Word() => Random.Pick(EnglishWords.LoremWords);

    /// <summary>Supplies <paramref name="count"/> lowercase lorem ipsum words.</summary>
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

    /// <summary>Supplies a capitalized sentence that ends in a period and has 4 to 12 words unless <paramref name="wordCount"/> is passed.</summary>
    public string Sentence(int? wordCount = null)
    {
        var text = StartText();
        AppendSentence(text, wordCount ?? DrawSentenceLength());
        return text.ToString();
    }

    /// <summary>Supplies <paramref name="count"/> sentences separated by spaces.</summary>
    public string Sentences(int count = 3)
    {
        var text = StartText();
        AppendSentences(text, count);
        return text.ToString();
    }

    /// <summary>Supplies a paragraph of 3 to 6 sentences unless <paramref name="sentenceCount"/> is passed.</summary>
    public string Paragraph(int? sentenceCount = null) => Sentences(sentenceCount ?? DrawParagraphLength());

    /// <summary>Supplies <paramref name="count"/> paragraphs separated by blank lines.</summary>
    public string Paragraphs(int count = 3)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var text = StartText();
        for (var i = 0; i < count; i++)
        {
            if (i > 0)
            {
                text.Append("\n\n");
            }

            AppendSentences(text, DrawParagraphLength());
        }

        return text.ToString();
    }

    /// <summary>Supplies text for a length-limited field, cut on a word boundary at <paramref name="maxLength"/> characters or fewer.</summary>
    public string Snippet(int maxLength = 200)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, 1);
        var text = StartText();
        while (text.Length < maxLength)
        {
            AppendSentences(text, 1);
            text.Append(' ');
        }

        var cut = text.ToString(0, maxLength);
        var lastSpace = cut.LastIndexOf(' ');
        return (lastSpace > 0 ? cut[..lastSpace] : cut).TrimEnd(_trailingPunctuation);
    }

    internal string Title()
    {
        var text = StartText();
        AppendCapitalizedWords(text, Random.Int(MinTitleWords, MaxTitleWords));
        return text.ToString();
    }

    internal string JoinWords(int count, char separator)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var text = StartText();
        AppendWords(text, count, separator);
        return text.ToString();
    }

    private StringBuilder StartText() => generator.TextBuffer.Clear();

    private int DrawSentenceLength() => Random.Int(MinSentenceWords, MaxSentenceWords);

    private int DrawParagraphLength() => Random.Int(MinParagraphSentences, MaxParagraphSentences);

    private void AppendSentences(StringBuilder text, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        for (var i = 0; i < count; i++)
        {
            if (i > 0)
            {
                text.Append(' ');
            }

            AppendSentence(text, DrawSentenceLength());
        }
    }

    private void AppendSentence(StringBuilder text, int wordCount)
    {
        AppendCapitalizedWords(text, wordCount);
        text.Append('.');
    }

    private void AppendCapitalizedWords(StringBuilder text, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        var firstWord = Word();
        text.Append(char.ToUpperInvariant(firstWord[0])).Append(firstWord, 1, firstWord.Length - 1);
        if (count > 1)
        {
            text.Append(' ');
            AppendWords(text, count - 1, ' ');
        }
    }

    private void AppendWords(StringBuilder text, int count, char separator)
    {
        for (var i = 0; i < count; i++)
        {
            if (i > 0)
            {
                text.Append(separator);
            }

            text.Append(Word());
        }
    }
}
