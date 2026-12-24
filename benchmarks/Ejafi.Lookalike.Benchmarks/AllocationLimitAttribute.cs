namespace Ejafi.Lookalike.Benchmarks;

[AttributeUsage(AttributeTargets.Method)]
public sealed class AllocationLimitAttribute(long bytes) : Attribute
{
    public long Bytes { get; } = bytes;
}
