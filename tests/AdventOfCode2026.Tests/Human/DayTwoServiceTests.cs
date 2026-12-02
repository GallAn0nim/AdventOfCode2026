using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Human.Services;
using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Tests.Human;

public class DayTwoServiceTests
{
    private const string Colors = "roygbv";
    private const string ColorOrder = "rvbgyo";

    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void Solve_Examples_ReturnsTravelledDistance(string program, string expected)
    {
        var result = CreateService().Solve(program);

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task Solve_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(2);

        var result = CreateService().Solve(input!);

        Assert.Equal("3701", result);
    }

    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void SolvePartTwo_Examples_ReturnsRearrangedDistance(string program, string expected)
    {
        var result = CreateService().SolvePartTwo(program);

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task SolvePartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(2);

        var result = CreateService().SolvePartTwo(input!);

        Assert.Equal("6091", result);
    }

    private static DayTwoService CreateService()
    {
        return new DayTwoService(Options.Create(new DayTwoConfig { Colors = Colors, ColorOrder = ColorOrder }));
    }
}
