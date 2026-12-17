using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay08Tests
{
    private static readonly AiDay08 Puzzle = new();

    [Theory]
    [InlineData(60, 8, "dceacbed")]
    [InlineData(1, 5, "abcde")]
    [InlineData(1, 71, "abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc")]
    public void PartOne_ExampleSeed_ReturnsPassword(int start, int length, string expected)
    {
        Assert.Equal(expected, Puzzle.SolvePartOne(Describe("abcde", start, length)));
    }

    [Theory]
    [InlineData("xy")]
    [InlineData("qwertyuiop")]
    public void PartOne_OtherSeeds_MatchExtendedString(string seed)
    {
        const int length = 5000;

        Assert.Equal(Extend(seed, length), Puzzle.SolvePartOne(Describe(seed, 1, length)));
    }

    [Fact]
    public void PartOne_SeedTooShortToExtend_Throws()
    {
        Assert.Throws<FormatException>(() => Puzzle.SolvePartOne(Describe("a", 3, 1)));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(8);

        Assert.Equal("sgpnwrsgjdgpdrsg", Puzzle.SolvePartOne(input!));
    }

    [Fact]
    public void PartTwo_Example_ReturnsPassword()
    {
        Assert.Equal("edebcaac", Puzzle.SolvePartTwo(Describe("abcde", 60, 8)));
    }

    [Fact]
    public async Task PartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(8);

        Assert.Equal("wrrdpgjdnwgsgjdn", Puzzle.SolvePartTwo(input!));
    }

    private static string Describe(string seed, int start, int length)
    {
        return $"Seed: {seed}\nPassword start: {start}\nPassword length: {length}\n";
    }

    private static string Extend(string seed, int length)
    {
        var letters = seed;

        for (var step = 1; letters.Length < length; step++)
        {
            letters += string.Concat(letters.Substring(step - 1, step).Reverse());
        }

        return letters[..length];
    }
}
