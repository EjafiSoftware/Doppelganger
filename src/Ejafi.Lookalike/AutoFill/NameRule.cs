namespace Ejafi.Lookalike.AutoFill;

internal sealed record NameRule(string[] Keys, Func<Generator, string> Generate);
