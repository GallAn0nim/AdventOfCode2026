using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Human.Services;
using AdventOfCode2026.Api.Shared;
using Microsoft.Extensions.Options;

namespace AdventOfCode2026.Tests.Human;

public class DayOneServiceTests
{
    private const int IdsToMultiply = 3;

    [Fact]
    public async Task Solve_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(1);

        var result = CreateService().Solve(input!);

        Assert.Equal("392977760", result);
    }

    [Fact]
    public async Task SolvePartTwo_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(1);

        var result = CreateService().SolvePartTwo(input!);

        Assert.Equal("93999312", result);
    }

    private static DayOneService CreateService()
    {
        return new DayOneService(Options.Create(new DayOneConfig { IdsToMultiply = IdsToMultiply }));
    }
}
