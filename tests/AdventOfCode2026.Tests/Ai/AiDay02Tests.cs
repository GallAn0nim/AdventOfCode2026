using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay02Tests
{
    private static readonly AiDay02 Puzzle = new(Options.Create(new DayTwoConfig { Colors = "roygbv" }));

    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void PartOne_Examples_ReturnTravelledDistance(string program, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartOne(program));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(2);

        Assert.Equal("3701", Puzzle.SolvePartOne(input!));
    }

    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void PartTwo_Examples_ReturnRearrangedDistance(string program, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartTwo(program));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(2);

        Assert.Equal("6091", Puzzle.SolvePartTwo(input!));
    }
}
