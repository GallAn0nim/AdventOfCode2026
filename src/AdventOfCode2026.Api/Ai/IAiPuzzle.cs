namespace AdventOfCode2026.Api.Ai;

public interface IAiPuzzle
{
    int Day { get; }

    string SolvePartOne(string input);

    string? SolvePartTwo(string input) => null;
}
