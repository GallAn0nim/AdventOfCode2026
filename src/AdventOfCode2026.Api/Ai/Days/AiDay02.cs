using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay02(IOptions<DayTwoConfig> config) : IAiPuzzle
{
    private readonly string _colors = config.Value.Colors;

    public int Day => 2;

    public string SolvePartOne(string input)
    {
        var position = 0;
        var distance = 0L;

        foreach (var color in input.Trim())
        {
            var target = _colors.IndexOf(color);
            var step = (target - position + _colors.Length) % _colors.Length;
            distance += step == 0 ? _colors.Length : step;
            position = target;
        }

        return distance.ToString();
    }

    public string SolvePartTwo(string input)
    {
        var program = input.Trim();
        var remaining = new int[_colors.Length];

        foreach (var color in program)
            remaining[_colors.IndexOf(color)]++;

        var position = 0;
        var distance = 0L;

        for (var moves = 0; moves < program.Length; moves++)
        {
            for (var step = _colors.Length; step > 0; step--)
            {
                var target = (position + step) % _colors.Length;
                if (remaining[target] == 0) continue;

                remaining[target]--;
                distance += step;
                position = target;
                break;
            }
        }

        return distance.ToString();
    }
}
