using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Api.Human.Services;

public class DayOneService(IOptions<DayOneConfig> dayOneConfig)
{
    public string Solve(string rawInput)
    {
        var result = SolveInternal(rawInput, descending: true);

        return result;
    }

    public string SolvePartTwo(string rawInput)
    {
        var result = SolveInternal(rawInput, descending: false);

        return result;
    }

    private string SolveInternal(string rawInput, bool descending)
    {
        var groups = rawInput
            .Split('\n', StringSplitOptions.TrimEntries |
                         StringSplitOptions.RemoveEmptyEntries)
            .GroupBy(row => row);

        var orderedGroups = descending
            ? groups.OrderByDescending(group => group.Count())
            : groups.OrderBy(group => group.Count());

        return orderedGroups
            .Take(dayOneConfig.Value.IdsToMultiply)
            .Select(group => int.Parse(group.Key))
            .Aggregate(1, (product, id) => product * id)
            .ToString();
    }
}
