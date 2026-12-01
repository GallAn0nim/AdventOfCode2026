namespace AdventOfCode2026.Api.Shared;

public record PartBenchmark(
    string Answer,
    int MeasuredRuns,
    double MedianMilliseconds,
    double AverageMilliseconds,
    double MinimumMilliseconds,
    double MaximumMilliseconds,
    long AllocatedBytes);
