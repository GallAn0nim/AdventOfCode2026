using System.Text.Json;

namespace AdventOfCode2026.Api.Info;

public record ChallengeResult(PartStatus PartOne, PartStatus PartTwo, string MyApproach, string WhatILearnt)
{
    private static readonly JsonSerializerOptions StrictOptions = new(JsonSerializerOptions.Web)
    {
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
    };

    public static ChallengeResult FromJson(string json)
    {
        return JsonSerializer.Deserialize<ChallengeResult>(json, StrictOptions)
            ?? throw new JsonException("Challenge result file is empty.");
    }
}
