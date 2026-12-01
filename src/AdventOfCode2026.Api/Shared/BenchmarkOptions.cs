using System.ComponentModel.DataAnnotations;

namespace AdventOfCode2026.Api.Shared;

public class BenchmarkOptions
{
    public const string SectionName = "Benchmark";

    [Range(1, int.MaxValue)]
    public int MeasuredRuns { get; init; }
}
