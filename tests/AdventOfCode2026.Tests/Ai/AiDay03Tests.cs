using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay03Tests
{
    private static readonly AiDay03 Puzzle = new();

    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", "1")]
    [InlineData(".#..#\n.....\n.....\n.#..#\n.....", "1")]
    [InlineData(".....\n.....\n.##..\n.##..\n.....", "1")]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", "1")]
    [InlineData("#..#\n.##.\n.##.\n#..#", "2")]
    [InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", "2")]
    [InlineData("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", "2")]
    [InlineData(".##..\n.##.#\n.....\n#.##.\n..##.", "2")]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", "5")]
    [InlineData("#####\n#####\n#####\n#####\n#####", "30")]
    public void PartOne_Examples_ReturnSquareCount(string map, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartOne(map));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(3);

        Assert.Equal("331", Puzzle.SolvePartOne(input!));
    }

    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", "1")]
    [InlineData(".#...\n....#\n.....\n#....\n...#.", "1")]
    [InlineData("..#..\n.....\n#...#\n.....\n..#..", "1")]
    [InlineData("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", "1")]
    [InlineData("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", "6")]
    [InlineData("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", "6")]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", "5")]
    [InlineData("#######\n#######\n#######\n#######\n#######\n#######\n#######", "196")]
    public void PartTwo_Examples_ReturnRotatedSquareCount(string map, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartTwo(map));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(3);

        Assert.Equal("1369", Puzzle.SolvePartTwo(input!));
    }
}
