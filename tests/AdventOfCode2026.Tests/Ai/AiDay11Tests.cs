using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay11Tests
{
    private const string Example = """
        acc = acc + 48 if acc < 460
        acc = 1538 - acc
        acc = 2109 - acc if acc > 1055
        acc = acc + 513
        acc = acc + -8 if acc > 1554
        acc = 3937 - acc
        acc = 4773 - acc if acc > 2385
        acc = acc + 1 if acc > 2380
        acc = 4765 - acc if acc < 2382
        acc = acc + -1 if acc < 2384
        acc = 4769 - acc if acc < 2385
        acc = acc + -359
        """;

    private static readonly AiDay11 Puzzle = new();

    [Theory]
    [InlineData("acc = acc + -3", 11, 8)]
    [InlineData("acc = 93 - acc", 8, 85)]
    [InlineData("acc = -93 - acc", 8, -101)]
    [InlineData("acc = acc + 10 if acc < 100", 90, 100)]
    [InlineData("acc = acc + 10 if acc < 100", 100, 100)]
    [InlineData("acc = 50 - acc if acc > 100", 101, -51)]
    [InlineData("acc = 50 - acc if acc > 100", 100, 100)]
    [InlineData("acc = acc + 1 if acc > -5", -4, -3)]
    public void Run_Instruction_ChangesAccumulator(string instruction, long accumulator, long expected)
    {
        Assert.Equal(expected, AiDay11.Run(accumulator, instruction));
    }

    [Theory]
    [InlineData("acc = acc * 2")]
    [InlineData("acc = acc + 2 if acc = 3")]
    [InlineData("jump 3")]
    public void Run_UnknownInstruction_Throws(string instruction)
    {
        Assert.Throws<FormatException>(() => AiDay11.Run(1, instruction));
    }

    [Fact]
    public void PartOne_Example_ReturnsLocation()
    {
        Assert.Equal("3545", Puzzle.SolvePartOne(Example));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(11);

        Assert.Equal("13059428", Puzzle.SolvePartOne(input!));
    }

    [Theory]
    [InlineData(Example, "40")]
    [InlineData("acc = acc + 1", "1")]
    [InlineData("acc = acc + 2 if acc < 2026", "2")]
    [InlineData("acc = acc + 1 if acc > 2025", "0")]
    [InlineData("acc = 5000 - acc if acc > 2500", "2")]
    [InlineData("acc = -10 - acc\nacc = 5000 - acc if acc < 3000", "1")]
    public void PartTwo_Programs_ReturnNumberOfLocations(string program, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartTwo(program));
    }

    [Fact]
    public void PartTwo_Example_MatchesRunningEveryLocation()
    {
        var locations = Enumerable.Range(-20_000, 40_000)
            .Count(location => Example.Split('\n').Aggregate((long)location, AiDay11.Run) == 2026);

        Assert.Equal(locations.ToString(), Puzzle.SolvePartTwo(Example));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(11);

        Assert.Equal("142216182003510", Puzzle.SolvePartTwo(input!));
    }
}
