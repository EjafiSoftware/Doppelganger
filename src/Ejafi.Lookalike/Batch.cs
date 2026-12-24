namespace Ejafi.Lookalike;

internal static class Batch
{
    public static List<T> Make<T>(int count, Func<T> make)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var items = new List<T>(count);
        for (var i = 0; i < count; i++)
        {
            items.Add(make());
        }

        return items;
    }
}
