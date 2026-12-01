using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay01Tests
{
    private static readonly AiDay01 Puzzle = new(Options.Create(new DayOneConfig { IdsToMultiply = 3 }));

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(1);

        Assert.Equal("392977760", Puzzle.SolvePartOne(input!));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(1);

        Assert.Equal("93999312", Puzzle.SolvePartTwo(input!));
    }
}
