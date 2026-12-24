namespace Ejafi.Lookalike.AutoFill;

internal static class RootFiller<T>
{
    public static readonly ValueFiller Fill = ValueFillers.Create(typeof(T), string.Empty);
}
