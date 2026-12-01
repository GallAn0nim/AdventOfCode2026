using System.Text.Json;
using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Info;

namespace AdventOfCode2026.Tests.Info;

public class ChallengeResultTests
{
    [Fact]
    public void FromJson_CompleteResult_ReadsAllFields()
    {
        const string json = """
            {
              "partOne": "Passed",
              "partTwo": "Failed",
              "myApproach": "Approach",
              "whatILearnt": "Lesson"
            }
            """;

        var result = ChallengeResult.FromJson(json);

        Assert.Equal(new ChallengeResult(PartStatus.Passed, PartStatus.Failed, "Approach", "Lesson"), result);
    }

    [Fact]
    public void FromJson_MissingPartStatus_Throws()
    {
        const string json = """
            {
              "partOne": "Passed",
              "myApproach": "Approach",
              "whatILearnt": "Lesson"
            }
            """;

        Assert.Throws<JsonException>(() => ChallengeResult.FromJson(json));
    }

    [Fact]
    public void FromJson_NullText_Throws()
    {
        const string json = """
            {
              "partOne": "Passed",
              "partTwo": "Passed",
              "myApproach": null,
              "whatILearnt": "Lesson"
            }
            """;

        Assert.Throws<JsonException>(() => ChallengeResult.FromJson(json));
    }

    [Fact]
    public async Task ReadChallengeResultAsync_DayOne_ReturnsBothPartsPassed()
    {
        var service = new InfoService(new ChallengeStore());

        var result = await service.ReadChallengeResultAsync(1);

        Assert.NotNull(result);
        Assert.Equal(PartStatus.Passed, result.PartOne);
        Assert.Equal(PartStatus.Passed, result.PartTwo);
    }
}
