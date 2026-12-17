using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay04Tests
{
    private static readonly AiDay04 Puzzle = new();

    [Theory]
    [InlineData("rgbrgbrgbr", "3")]
    [InlineData("?rv", "2")]
    [InlineData("o??v???y", "5")]
    [InlineData("??bg?v??", "4")]
    [InlineData("??b?????", "1")]
    [InlineData("???", "1")]
    [InlineData("r?v", "3")]
    [InlineData("rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???\n", "16")]
    public void PartOne_Examples_ReturnFewestInstructions(string barcodes, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartOne(barcodes));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(4);

        Assert.Equal("8023", Puzzle.SolvePartOne(input!));
    }

    [Fact]
    public void PartTwo_Example_ReturnsFewestInstructionsForJoinedBarcode()
    {
        const string document = "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r";

        Assert.Equal("16", Puzzle.SolvePartTwo(document));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(4);

        Assert.Equal("1524", Puzzle.SolvePartTwo(input!));
    }
}
