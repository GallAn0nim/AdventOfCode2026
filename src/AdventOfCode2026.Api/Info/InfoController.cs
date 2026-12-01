using System.ComponentModel.DataAnnotations;
using AdventOfCode2026.Api.Challenges;
using Microsoft.AspNetCore.Mvc;

namespace AdventOfCode2026.Api.Info;

[ApiController]
[Route("api/info")]
public class InfoController(InfoService infoService) : ControllerBase
{
    [HttpGet("aboutAdvent")]
    public ActionResult<string> AboutAdvent()
    {
        return Ok(infoService.AboutAdvent());
    }

    [HttpGet("myApproach")]
    public ActionResult<string> MyApproach()
    {
        return Ok(infoService.MyApproach());
    }

    [HttpGet("challenge/{dayNumber:int}/summary")]
    public async Task<ActionResult<ChallengeResult>> ChallengeResult([Range(ChallengeStore.FirstDay, ChallengeStore.LastDay)] int dayNumber)
    {
        var result = await infoService.ReadChallengeResultAsync(dayNumber);

        if (result is null)
        {
            return Problem(detail: $"Result for day {dayNumber} is not available yet.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(result);
    }
}
