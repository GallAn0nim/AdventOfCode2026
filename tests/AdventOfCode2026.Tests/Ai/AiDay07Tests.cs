using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay07Tests
{
    private static readonly AiDay07 Puzzle = new();

    [Fact]
    public void PartOne_Example_ReturnsShovelCoordinates()
    {
        const string instructions = """
            A is at 10606,13707
            B is +17,-161 from A
            C is -91,+60 from D
            E is at 10379,13888
            G is +0,-0 from H
            SHOVEL is between F and C
            F is at 9960,13817
            D is between E and B
            """;

        Assert.Equal("10185,13797", Puzzle.SolvePartOne(instructions));
    }

    [Theory]
    [InlineData("SHOVEL is at 123,456", "123,456")]
    [InlineData("SHOVEL is at -5,-7", "-5,-7")]
    [InlineData("SHOVEL is -2,+8 from X\nX is at 123,456", "121,464")]
    [InlineData("SHOVEL is between X and Y\nX is at 123,456\nY is at 121,464", "122,460")]
    [InlineData("SHOVEL is between X and Y\nX is at -3,-9\nY is at 1,3", "-1,-3")]
    public void PartOne_EachInstruction_ReturnsCoordinates(string instructions, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartOne(instructions));
    }

    [Theory]
    [InlineData("SHOVEL is +1,+1 from LOST\nSHOVEL is +1,+1 from X\nX is at 1,1")]
    [InlineData("SHOVEL is +1,+1 from X\nX is -1,-1 from SHOVEL\nX is at 1,1")]
    public void PartOne_LocationDescribedTwice_UsesSolvableDescription(string instructions)
    {
        Assert.Equal("2,2", Puzzle.SolvePartOne(instructions));
    }

    [Theory]
    [InlineData("SHOVEL is +1,+1 from LOST")]
    [InlineData("SHOVEL is +1,+1 from X\nX is -1,-1 from SHOVEL")]
    [InlineData("SHOVEL is between X and Y\nX is at 0,0\nY is at 1,2")]
    public void PartOne_UnsolvableInstructions_Throw(string instructions)
    {
        Assert.Throws<InvalidOperationException>(() => Puzzle.SolvePartOne(instructions));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(7);

        Assert.Equal("19959,11185", Puzzle.SolvePartOne(input!));
    }

    [Theory]
    [InlineData("X is at 123,-456", "123,-456")]
    [InlineData("X is -2,+8 from P\nP is at 123,456", "121,464")]
    [InlineData("P is at 10,20\nP is +3,-4 from X", "7,24")]
    [InlineData("P is at 5,5\nP is between X and Q\nQ is at 0,0", "10,10")]
    [InlineData("X is between P and Q\nP is +2,+4 from X\nQ is at 10,20", "12,24")]
    [InlineData("X is +1,+1 from LOST\nX is at 3,4\nA is +0,-0 from B", "3,4")]
    public void PartTwo_SolvableInstructions_ReturnCoordinatesOfX(string instructions, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartTwo(instructions));
    }

    [Theory]
    [InlineData("X is +1,+1 from LOST")]
    [InlineData("X is +1,+1 from P\nP is -1,-1 from X")]
    [InlineData("X is between P and Q\nP is at 0,0\nQ is at 1,2")]
    public void PartTwo_UnsolvableInstructions_Throw(string instructions)
    {
        Assert.Throws<InvalidOperationException>(() => Puzzle.SolvePartTwo(instructions));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(7);

        Assert.Equal("17537,13787", Puzzle.SolvePartTwo(input!));
    }
}
