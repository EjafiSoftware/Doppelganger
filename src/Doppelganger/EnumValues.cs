namespace Doppelganger;

internal static class EnumValues<TEnum>
    where TEnum : struct, Enum
{
    public static readonly TEnum[] All = Enum.GetValues<TEnum>();
}
