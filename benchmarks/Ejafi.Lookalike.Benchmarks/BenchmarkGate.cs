using System.Reflection;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace Ejafi.Lookalike.Benchmarks;

internal static class BenchmarkGate
{
    public static IReadOnlyList<string> FindFailures(IReadOnlyList<Summary> summaries)
    {
        var cases = summaries.SelectMany(summary => summary.BenchmarksCases).ToList();
        return cases.Count == 0
            ? ["No benchmarks ran."]
            : [.. summaries.SelectMany(summary => summary.BenchmarksCases.SelectMany(benchmark => FindFailures(summary, benchmark)))];
    }

    private static IEnumerable<string> FindFailures(Summary summary, BenchmarkCase benchmark)
    {
        if (summary[benchmark] is not { Success: true } report)
        {
            yield return $"{benchmark.DisplayInfo} didn't complete.";
            yield break;
        }

        var limit = benchmark.Descriptor.WorkloadMethod.GetCustomAttribute<AllocationLimitAttribute>();
        var allocated = report.GcStats.GetBytesAllocatedPerOperation(benchmark);
        if (limit is not null && (allocated is null || allocated > limit.Bytes))
        {
            yield return $"{benchmark.DisplayInfo} allocated {allocated?.ToString() ?? "an unmeasured number of"} bytes, over its limit of {limit.Bytes}.";
        }
    }
}
