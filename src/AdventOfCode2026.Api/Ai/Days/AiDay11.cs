namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay11 : IAiPuzzle
{
    private const long ItemNumber = 2026;

    public int Day => 11;

    public string SolvePartOne(string input) =>
        input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Aggregate(ItemNumber, Run)
            .ToString();

    public static long Run(long accumulator, string instruction) =>
        instruction.Split(' ') switch
        {
            ["acc", "=", .. var operation, "if", "acc", "<", var limit] =>
                accumulator < long.Parse(limit) ? Calculate(accumulator, operation) : accumulator,
            ["acc", "=", .. var operation, "if", "acc", ">", var limit] =>
                accumulator > long.Parse(limit) ? Calculate(accumulator, operation) : accumulator,
            ["acc", "=", .. var operation] => Calculate(accumulator, operation),
            _ => throw new FormatException($"Unknown instruction '{instruction}'.")
        };

    private static long Calculate(long accumulator, string[] operation) =>
        operation switch
        {
            ["acc", "+", var number] => accumulator + long.Parse(number),
            [var number, "-", "acc"] => long.Parse(number) - accumulator,
            _ => throw new FormatException($"Unknown operation '{string.Join(' ', operation)}'.")
        };
}
