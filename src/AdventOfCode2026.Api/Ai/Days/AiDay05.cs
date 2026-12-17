using System.Numerics;

namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay05 : IAiPuzzle
{
    private const int PartOnePresses = 3;
    private const int PartTwoScreenLimit = 9999;

    public int Day => 5;

    public string SolvePartOne(string input) =>
        SumReachable(input, maxPresses: PartOnePresses);

    public string SolvePartTwo(string input) =>
        SumReachable(input, screenLimit: PartTwoScreenLimit);

    private static string SumReachable(string input, int maxPresses = int.MaxValue, int? screenLimit = null)
    {
        var buttons = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var reached = new HashSet<BigInteger> { BigInteger.Zero };
        var newest = reached.ToList();

        for (var press = 0; press < maxPresses && newest.Count > 0; press++)
        {
            newest = [.. newest
                .SelectMany(value => buttons.Select(button => Press(button, value)))
                .Where(value => screenLimit is null || value <= screenLimit)
                .Where(reached.Add)];
        }

        return reached.Aggregate(BigInteger.Add).ToString();
    }

    // Parsing the edited digits back into a number drops leading zeros, which also covers appending to 0.
    public static BigInteger Press(string button, BigInteger value)
    {
        var label = button.Trim('[', ']');

        return label.Split("->") switch
        {
            ["oct"] => ToOctalDigits(value),
            ["bksp"] => value / 10,
            [['*', .. var factor]] => value * BigInteger.Parse(factor),
            [['/', .. var divisor]] => value / BigInteger.Parse(divisor),
            [var digits] => BigInteger.Parse($"{value}{digits}"),
            [var from, var to] => BigInteger.Parse(value.ToString().Replace(from, to)),
            _ => throw new FormatException($"Unknown button '{button}'.")
        };
    }

    private static BigInteger ToOctalDigits(BigInteger value) =>
        value < 8 ? value : ToOctalDigits(value / 8) * 10 + value % 8;
}
