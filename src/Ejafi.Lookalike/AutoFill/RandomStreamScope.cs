namespace Ejafi.Lookalike.AutoFill;

internal readonly struct RandomStreamScope(RandomSource random, ulong outerState) : IDisposable
{
    public void Dispose() => random.LeaveStream(outerState);
}
