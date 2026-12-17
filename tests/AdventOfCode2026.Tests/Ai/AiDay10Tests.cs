using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay10Tests
{
    private const string FirstRegion = """
        ###################
        #@#...#@....#@....#
        #.#.#.#.###.#.#####
        #...#.#.#.#.#.#...#
        #.#####.#.#.#.#.#.#
        #....S#...#S#...#S#
        ###################
        """;

    private const string SecondRegion = """
        #########################
        #@..#.#@....#@..#.#@....#
        #.###.#.#####.#.#.#####.#
        #.....#.#...#.#.#.#.#...#
        #####.#.#.###.###.#.#.###
        #....S#....S#....S#....S#
        #########################
        """;

    private const string ThirdRegion = """
        #########################
        #@..#...#@....#.#@......#
        #.#.#.#.#.#####.#.#.#####
        #.#...#.#.#.....#.#.....#
        #.#######.#.###.#.#####.#
        #...#...#.#...#.#.#...#.#
        #.#.#.###.###.#.#.###.#.#
        #.#....S#.....#S#...#..S#
        #########################
        """;

    private static readonly AiDay10 Puzzle = new();

    [Theory]
    [InlineData(FirstRegion, "28")]
    [InlineData(SecondRegion, "36")]
    [InlineData(ThirdRegion, "48")]
    [InlineData(FirstRegion + "\n\n" + SecondRegion + "\n\n" + ThirdRegion + "\n", "48384")]
    public void PartOne_Examples_ReturnProductOfInstructions(string regions, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartOne(regions));
    }

    [Theory]
    [InlineData("#####\n#@#S#\n#####")]
    [InlineData("#####\n#S@S#\n#####")]
    [InlineData("#####\n#@S@#\n#####")]
    public void PartOne_RobotWithoutShelterOfItsOwn_Throws(string region)
    {
        Assert.Throws<InvalidOperationException>(() => Puzzle.SolvePartOne(region));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(10);

        Assert.Equal("47448391680", Puzzle.SolvePartOne(input!));
    }

    [Theory]
    [InlineData(FirstRegion, "21")]
    [InlineData(SecondRegion, "16")]
    [InlineData(ThirdRegion, "34")]
    [InlineData(FirstRegion + "\n\n" + SecondRegion + "\n\n" + ThirdRegion + "\n", "11424")]
    [InlineData("#####\n#@.S#\n#####", "2")]
    [InlineData("########\n#@S#@S.#\n########", "1")]
    [InlineData("#########\n#@S#@..S#\n#########", "3")]
    public void PartTwo_Examples_ReturnProductOfBroadcasts(string regions, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartTwo(regions));
    }

    [Fact]
    public void PartTwo_RobotsNeverShelteredTogether_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Puzzle.SolvePartTwo("#######\n#@S#S@#\n#######"));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(10);

        Assert.Equal("872606600", Puzzle.SolvePartTwo(input!));
    }
}
