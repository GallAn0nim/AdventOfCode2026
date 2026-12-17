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

    [Fact]
    public void PartOne_IncompleteGrid_Throws()
    {
        Assert.Throws<FormatException>(() => Puzzle.SolvePartOne("1-2\n2-3\n"));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(6);

        Assert.Equal("603", Puzzle.SolvePartOne(input!));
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
