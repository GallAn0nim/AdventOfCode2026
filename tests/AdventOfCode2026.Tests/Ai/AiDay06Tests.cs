using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay06Tests
{
    private const string Example = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3\n";

    private static readonly AiDay06 Puzzle = new();

    [Fact]
    public void PartOne_Example_ReturnsMiddleLight()
    {
        Assert.Equal("6", Puzzle.SolvePartOne(Example));
    }

    [Fact]
    public void PartOne_WireListedFromBothEnds_CountsItOnce()
    {
        Assert.Equal("6", Puzzle.SolvePartOne(Example + "8-7,6\n"));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(9)]
    public void PartOne_ShuffledGrid_ReturnsMiddleLight(int size)
    {
        var lights = Enumerable.Range(1, size * size).ToArray();
        new Random(size).Shuffle(lights);

        Assert.Equal(lights[size * size / 2].ToString(), Puzzle.SolvePartOne(DescribeGrid(lights, size)));
    }

    [Fact]
    public void PartOne_GridWithoutMiddle_Throws()
    {
        var lights = Enumerable.Range(1, 16).ToArray();

        Assert.Throws<InvalidOperationException>(() => Puzzle.SolvePartOne(DescribeGrid(lights, 4)));
    }

    [Theory]
    [InlineData("1-2\n2-3\n")]
    [InlineData("7-8\n6-9,8\n1-4,6\n5-6,2\n9-2,4\n3-1\n8-3\n")]
    [InlineData(Example + "6-7\n")]
    public void PartOne_IncompleteGrid_Throws(string manual)
    {
        Assert.Throws<FormatException>(() => Puzzle.SolvePartOne(manual));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(6);

        Assert.Equal("603", Puzzle.SolvePartOne(input!));
    }

    [Fact]
    public void Locate_Example_ReturnsCoordinates()
    {
        var knownLights = new Dictionary<int, (int X, int Y)> { [1] = (11, 20), [2] = (10, 22), [3] = (12, 20) };

        Assert.Equal("12,22", AiDay06.Locate(Example, knownLights, 7));
    }

    [Theory]
    [InlineData(0, 1, 2, 0, 0, 2, "2,2")]
    [InlineData(0, 1, -2, 0, 0, 2, "-2,2")]
    [InlineData(0, -1, 2, 0, 0, -2, "2,-2")]
    [InlineData(0, -1, -2, 0, 0, -2, "-2,-2")]
    [InlineData(1, 0, 0, 2, 2, 0, "2,2")]
    [InlineData(-1, 0, 0, 2, -2, 0, "-2,2")]
    [InlineData(1, 0, 0, -2, 2, 0, "2,-2")]
    [InlineData(-1, 0, 0, -2, -2, 0, "-2,-2")]
    public void Locate_EveryOrientation_ReturnsCoordinates(int x1, int y1, int x2, int y2, int x3, int y3, string expected)
    {
        var knownLights = new Dictionary<int, (int X, int Y)> { [1] = (x1, y1), [2] = (x2, y2), [3] = (x3, y3) };

        Assert.Equal(expected, AiDay06.Locate(Example, knownLights, 7));
    }

    [Fact]
    public void Locate_ImpossibleCoordinates_Throws()
    {
        var knownLights = new Dictionary<int, (int X, int Y)> { [1] = (0, 0), [2] = (9, 9), [3] = (0, 1) };

        Assert.Throws<InvalidOperationException>(() => AiDay06.Locate(Example, knownLights, 7));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(6);

        Assert.Equal("27,45", Puzzle.SolvePartTwo(input!));
    }

    private static string DescribeGrid(int[] lights, int size)
    {
        var lines = new List<string>();

        for (var i = 0; i < lights.Length; i++)
        {
            if (i % size < size - 1)
            {
                lines.Add($"{lights[i]}-{lights[i + 1]}");
            }

            if (i + size < lights.Length)
            {
                lines.Add($"{lights[i]}-{lights[i + size]}");
            }
        }

        return string.Join('\n', lines);
    }
}
