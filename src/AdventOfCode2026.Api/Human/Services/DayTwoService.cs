using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Api.Human.Services;

public class DayTwoService(IOptions<DayTwoConfig> dayTwoConfig)
{
    private readonly string colors = dayTwoConfig.Value.Colors;
    private readonly string colorOrder = dayTwoConfig.Value.ColorOrder;

    public string Solve(string input)
    {
        var steps = 0;
        var currentPosition = 0;

        foreach (var color in input.Trim())
        {
            var target = colors.IndexOf(color);
            steps += ForwardModularDistance(currentPosition,target,colors.Length);
            currentPosition = target;
        }

        return steps.ToString();
    }

    public string SolvePartTwo(string input)
    {
        var steps = 0;
        var currentPosition = 0;
        
        var sortedInput = sortCode(input.Trim());

        foreach (var color in sortedInput)
        {
            var target = colors.IndexOf(color);
            steps += ForwardModularDistance(currentPosition,target,colors.Length);
            currentPosition = target;
        }

        return steps.ToString();
    }
    
    private static int ForwardModularDistance(int currentPosition, int targetPosition, int length)
    {
        var distance = (targetPosition - currentPosition + length) % length;

        return distance == 0 ? length : distance;
    }

    private string sortCode(string input)
    {
        var sorted = new string(input
            .OrderBy(color => colorOrder.IndexOf(color))
            .ToArray());
        
        return sorted;
    }
}
