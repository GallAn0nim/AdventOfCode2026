using System.ComponentModel.DataAnnotations;
using AdventOfCode2026.Api.Challenges;
using Microsoft.AspNetCore.Mvc;

namespace AdventOfCode2026.Api.Ai;

[ApiController]
[Route("api/aiAdvent")]
public sealed class AiAdventController(AiPuzzleRunner runner) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<int> SolvedDays() => runner.SolvedDays;

    [HttpGet("{day:int}")]
    public async Task<ActionResult<AiSolution>> Solve([Range(ChallengeStore.FirstDay, ChallengeStore.LastDay)] int day) =>
        await runner.RunAsync(day) is { } solution
            ? solution
            : Problem(detail: $"AI has not solved day {day} yet, or its input is missing.", statusCode: StatusCodes.Status404NotFound);
}
