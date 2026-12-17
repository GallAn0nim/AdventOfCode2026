using System.Numerics;
using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay05Tests
{
    private static readonly AiDay05 Puzzle = new();

    [Theory]
    [InlineData("[3]", 0, 3)]
    [InlineData("[3]", 3, 33)]
    [InlineData("[*11]", 0, 0)]
    [InlineData("[*11]", 123, 1353)]
    [InlineData("[/7]", 118, 16)]
    [InlineData("[/7]", 16, 2)]
    [InlineData("[1->8]", 101, 808)]
    [InlineData("[0->8]", 0, 8)]
    [InlineData("[1->0]", 12, 2)]
    [InlineData("[oct]", 123, 173)]
    [InlineData("[oct]", 173, 255)]
    [InlineData("[bksp]", 26, 2)]
    [InlineData("[bksp]", 2, 0)]
    [InlineData("[bksp]", 0, 0)]
    public void Press_Examples_ChangeDisplayedValue(string button, int value, int expected)
    {
        Assert.Equal(new BigInteger(expected), AiDay05.Press(button, value));
    }

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]")]
    [InlineData("[9]\n[*9]\n[/2]\n[1->9]\n[oct]\n[bksp]\n")]
    public void PartOne_Example_ReturnsSumOfReachableNumbers(string buttons)
    {
        Assert.Equal("4268", Puzzle.SolvePartOne(buttons));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(5);

        Assert.Equal("23055", Puzzle.SolvePartOne(input!));
    }

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647")]
    [InlineData("[4096] [*2]", "12288")]
    [InlineData("[9999] [*2]", "9999")]
    public void PartTwo_Examples_ReturnSumWithinFourDigits(string buttons, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartTwo(buttons));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(5);

        Assert.Equal("38595490", Puzzle.SolvePartTwo(input!));
    }
}
