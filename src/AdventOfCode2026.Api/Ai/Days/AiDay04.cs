namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay04 : IAiPuzzle
{
    private const char Unknown = '?';

    public int Day => 4;

    public string SolvePartOne(string input) =>
        ReadLines(input).Sum(FewestInstructions).ToString();

    public string SolvePartTwo(string input) =>
        FewestInstructions(string.Concat(ReadLines(input))).ToString();

    private static string[] ReadLines(string input) =>
        input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static int FewestInstructions(string barcode)
    {
        var length = 1;
        while (!CanRepeatEvery(barcode, length)) length++;

        return length;
    }

    // Comparing only neighbours one period apart would miss conflicts across a '?' (r?v with period 1),
    // so each instruction slot remembers the colour it has been pinned to.
    private static bool CanRepeatEvery(string barcode, int length)
    {
        var instructions = new char[length];
        Array.Fill(instructions, Unknown);

        for (var i = 0; i < barcode.Length; i++)
        {
            if (barcode[i] == Unknown) continue;

            ref var instruction = ref instructions[i % length];
            if (instruction != Unknown && instruction != barcode[i]) return false;

            instruction = barcode[i];
        }

        return true;
    }
}
