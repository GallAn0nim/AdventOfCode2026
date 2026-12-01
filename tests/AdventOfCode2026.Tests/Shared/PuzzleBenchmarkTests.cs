using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Tests.Shared;

public class PuzzleBenchmarkTests
{
    private const int MeasuredRuns = 5;

    private readonly PuzzleBenchmark benchmark = new(Options.Create(new BenchmarkOptions { MeasuredRuns = MeasuredRuns }));

    [Fact]
    public void Measure_ReturnsAnswerOfSolve()
    {
        var result = benchmark.Measure(() => "42");

        Assert.Equal("42", result.Answer);
    }

    [Fact]
    public void Measure_RunsSolveOnceForAnswerAndThenForEachConfiguredRun()
    {
        var calls = 0;

        var result = benchmark.Measure(() =>
        {
            calls++;

            return "answer";
        });

        Assert.Equal(MeasuredRuns + 1, calls);
        Assert.Equal(MeasuredRuns, result.MeasuredRuns);
    }

    [Fact]
    public void Measure_ReportsTimingsBetweenMinimumAndMaximum()
    {
        var result = benchmark.Measure(() => new string('x', 1000));

        Assert.InRange(result.MedianMilliseconds, result.MinimumMilliseconds, result.MaximumMilliseconds);
        Assert.InRange(result.AverageMilliseconds, result.MinimumMilliseconds, result.MaximumMilliseconds);
    }

    [Fact]
    public void MeasureIfSolved_SolvedPart_ReturnsBenchmark()
    {
        var result = benchmark.MeasureIfSolved(() => "42");

        Assert.Equal("42", result?.Answer);
    }

    [Fact]
    public void MeasureIfSolved_UnsolvedPart_ReturnsNull()
    {
        var result = benchmark.MeasureIfSolved(() => throw new NotImplementedException());

        Assert.Null(result);
    }

    [Fact]
    public void Measure_ReportsAllocatedBytesPerRun()
    {
        var result = benchmark.Measure(() => new string('x', 1000));

        Assert.True(result.AllocatedBytes >= 2000);
    }
}
