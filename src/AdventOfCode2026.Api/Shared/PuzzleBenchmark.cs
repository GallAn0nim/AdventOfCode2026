using System.Diagnostics;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Api.Shared;

public class PuzzleBenchmark(IOptions<BenchmarkOptions> options)
{
    public PartBenchmark Measure(Func<string> solve)
    {
        var measuredRuns = options.Value.MeasuredRuns;
        var answer = solve();
        var timings = new List<double>();
        long allocatedBytes = 0;

        for (var i = 0; i < measuredRuns; i++)
        {
            var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
            var started = Stopwatch.GetTimestamp();

            solve();

            timings.Add(Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            allocatedBytes += GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
        }

        return new PartBenchmark(
            answer,
            measuredRuns,
            Median(timings),
            timings.Average(),
            timings.Min(),
            timings.Max(),
            allocatedBytes / measuredRuns);
    }

    public PartBenchmark? MeasureIfSolved(Func<string> solve)
    {
        try
        {
            return Measure(solve);
        }
        catch (NotImplementedException)
        {
            return null;
        }
    }

    private static double Median(List<double> values)
    {
        var sorted = values.Order().ToList();
        var middle = sorted.Count / 2;

        if (sorted.Count % 2 == 1)
        {
            return sorted[middle];
        }

        return (sorted[middle - 1] + sorted[middle]) / 2;
    }
}
