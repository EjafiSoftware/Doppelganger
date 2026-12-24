namespace Ejafi.Lookalike.TestSupport;

public static class Samples
{
    public static List<T> Draw<T>(int count, Func<T> draw) =>
        Enumerable.Range(0, count).Select(_ => draw()).ToList();
}
