namespace Doppelganger.Modules;

/// <summary>Telephone numbers.</summary>
public sealed class PhoneModule(Doppel doppel)
{
    /// <summary>
    /// A North American number in the 555-0100 to 555-0199 range, which is reserved for
    /// fictional use, e.g. "(415) 555-0142".
    /// </summary>
    public string Number() => $"({AreaCode()}) 555-01{doppel.Random.Digits(2)}";

    /// <summary>A number in a custom pattern (<c>#</c> becomes a digit), e.g. "+1-###-###-####".</summary>
    public string Number(string pattern) => doppel.Random.Replace(pattern);

    /// <summary>A North American number in E.164 format, e.g. "+14155550142".</summary>
    public string E164() => $"+1{AreaCode()}55501{doppel.Random.Digits(2)}";

    /// <summary>A plausible area code (never starts with 0 or 1).</summary>
    public string AreaCode() => $"{doppel.Random.Int(2, 9)}{doppel.Random.Digits(2)}";
}
