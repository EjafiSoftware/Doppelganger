namespace Doppelganger.AutoFill;

internal sealed record NameRule(string[] Keys, Func<Doppel, string> Generate);
