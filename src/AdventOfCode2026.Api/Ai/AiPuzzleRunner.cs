using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Shared;

namespace AdventOfCode2026.Api.Ai;

public sealed class AiPuzzleRunner(IEnumerable<IAiPuzzle> puzzles, ChallengeStore challenges, PuzzleBenchmark benchmark)
{
    private readonly Dictionary<int, IAiPuzzle> _puzzlesByDay = puzzles.ToDictionary(puzzle => puzzle.Day);

    public IReadOnlyList<int> SolvedDays => [.. _puzzlesByDay.Keys.Order()];

    public async Task<AiSolution?> RunAsync(int day) =>
        await challenges.ReadInputAsync(day) is { } input ? Run(day, input) : null;

    private AiSolution? Run(int day, string input)
    {
        if (!_puzzlesByDay.TryGetValue(day, out var puzzle)) return null;

        var partOne = benchmark.Measure(() => puzzle.SolvePartOne(input));
        var partTwo = puzzle.SolvePartTwo(input) is null
            ? null
            : benchmark.Measure(() => puzzle.SolvePartTwo(input)!);

        return new AiSolution(day, partOne, partTwo);
    }
}
