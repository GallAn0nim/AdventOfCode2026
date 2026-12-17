using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay09Tests
{
    private const string SmallBoard = """
        ...#..
        ......
        F...F.
        L..7..
        ......
        ...#..
        """;

    private const string LargeBoard = """
        ..........
        .|.F..|...
        ..|....-..
        ...L.F-..J
        L...#...-.
        .....-...|
        ..7#L..|..
        |.........
        ..||..-.-.
        ..........
        """;

    private static readonly AiDay09 Puzzle = new();

    [Theory]
    [InlineData("F-7\n|#|\nL-J", "50104")]
    [InlineData("...\n.#.\n...", "50104")]
    [InlineData(SmallBoard, "290521")]
    [InlineData(LargeBoard, "1853455")]
    public void PartOne_Examples_ReturnPrintTime(string board, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartOne(board));
    }

    [Theory]
    [InlineData("#")]
    [InlineData("##\n##")]
    public void PartOne_OnlyObstructions_ReturnsZero(string board)
    {
        Assert.Equal("0", Puzzle.SolvePartOne(board));
    }

    [Fact]
    public void PartOne_TallBoard_UsesPositionFactorOfLastCorner()
    {
        var sides = string.Concat(Enumerable.Repeat("|#|\n", 24));
        var cornerTimes = 5 + 3 * 1001 + 7 * 2001 + 11 * 26 + 3 * 1026 + 26338;
        var sideTimes = Enumerable.Range(2, 24).Sum(factor => 2 * factor + 2 * (factor + 2000));

        Assert.Equal((cornerTimes + sideTimes).ToString(), Puzzle.SolvePartOne($"F-7\n{sides}L-J"));
    }

    [Theory]
    [InlineData(".")]
    [InlineData("F7\n|J")]
    public void PartOne_ImpossibleBoard_Throws(string board)
    {
        Assert.Throws<InvalidOperationException>(() => Puzzle.SolvePartOne(board));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(9);

        Assert.Equal("8055225925", Puzzle.SolvePartOne(input!));
    }

    [Theory]
    [InlineData("F-7\n|#|\nL-J", "50104")]
    [InlineData(SmallBoard, "662985")]
    [InlineData(LargeBoard, "2663193")]
    public void PartTwo_Examples_ReturnPrintTimeOfSingleLoop(string board, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartTwo(board));
    }

    [Theory]
    [InlineData("F7#F7\nLJ#LJ")]
    [InlineData("..#..\n..#..")]
    [InlineData("...\n...\n...")]
    [InlineData(".....\n.....\n.....\n.....\n.....")]
    public void PartTwo_NoSingleLoop_Throws(string board)
    {
        Assert.Throws<InvalidOperationException>(() => Puzzle.SolvePartTwo(board));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(9);

        Assert.Equal("8748049684", Puzzle.SolvePartTwo(input!));
    }
}
