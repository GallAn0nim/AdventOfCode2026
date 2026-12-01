using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay01(IOptions<DayOneConfig> config) : IAiPuzzle
{
    public int Day => 1;

    public string SolvePartOne(string input) =>
        MultiplyIds(CountIds(input).OrderByDescending(entry => entry.Value));

    public string SolvePartTwo(string input) =>
        MultiplyIds(CountIds(input).OrderBy(entry => entry.Value));

    private static IEnumerable<KeyValuePair<int, int>> CountIds(string input) =>
        input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .CountBy(id => id);

    private string MultiplyIds(IEnumerable<KeyValuePair<int, int>> rankedCounts) =>
        rankedCounts
            .Take(config.Value.IdsToMultiply)
            .Aggregate(1L, (product, entry) => product * entry.Key)
            .ToString();
}
