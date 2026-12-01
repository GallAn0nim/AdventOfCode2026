using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Human.Services;
using AdventOfCode2026.Api.Shared;
using Microsoft.AspNetCore.Mvc;

namespace AdventOfCode2026.Api.Human;

[ApiController]
[Route("api/humanAdvent")]
public class HumanAdventController(ChallengeStore challenges, PuzzleBenchmark benchmark) : ControllerBase
{
    [HttpGet("dayOne")]
    public async Task<ActionResult<HumanSolution>> DayOne([FromServices] DayOneService dayOneService)
    {
        return await Benchmark(1, dayOneService.Solve, dayOneService.SolvePartTwo);
    }

    [HttpGet("dayTwo")]
    public async Task<ActionResult<HumanSolution>> DayTwo([FromServices] DayTwoService dayTwoService)
    {
        return await Benchmark(2, dayTwoService.Solve, dayTwoService.SolvePartTwo);
    }

    [HttpGet("dayThree")]
    public async Task<ActionResult<HumanSolution>> DayThree([FromServices] DayThreeService dayThreeService)
    {
        return await Benchmark(3, dayThreeService.Solve, dayThreeService.SolvePartTwo);
    }

    [HttpGet("dayFour")]
    public async Task<ActionResult<HumanSolution>> DayFour([FromServices] DayFourService dayFourService)
    {
        return await Benchmark(4, dayFourService.Solve, dayFourService.SolvePartTwo);
    }

    [HttpGet("dayFive")]
    public async Task<ActionResult<HumanSolution>> DayFive([FromServices] DayFiveService dayFiveService)
    {
        return await Benchmark(5, dayFiveService.Solve, dayFiveService.SolvePartTwo);
    }

    [HttpGet("daySix")]
    public async Task<ActionResult<HumanSolution>> DaySix([FromServices] DaySixService daySixService)
    {
        return await Benchmark(6, daySixService.Solve, daySixService.SolvePartTwo);
    }

    [HttpGet("daySeven")]
    public async Task<ActionResult<HumanSolution>> DaySeven([FromServices] DaySevenService daySevenService)
    {
        return await Benchmark(7, daySevenService.Solve, daySevenService.SolvePartTwo);
    }

    [HttpGet("dayEight")]
    public async Task<ActionResult<HumanSolution>> DayEight([FromServices] DayEightService dayEightService)
    {
        return await Benchmark(8, dayEightService.Solve, dayEightService.SolvePartTwo);
    }

    [HttpGet("dayNine")]
    public async Task<ActionResult<HumanSolution>> DayNine([FromServices] DayNineService dayNineService)
    {
        return await Benchmark(9, dayNineService.Solve, dayNineService.SolvePartTwo);
    }

    [HttpGet("dayTen")]
    public async Task<ActionResult<HumanSolution>> DayTen([FromServices] DayTenService dayTenService)
    {
        return await Benchmark(10, dayTenService.Solve, dayTenService.SolvePartTwo);
    }

    [HttpGet("dayEleven")]
    public async Task<ActionResult<HumanSolution>> DayEleven([FromServices] DayElevenService dayElevenService)
    {
        return await Benchmark(11, dayElevenService.Solve, dayElevenService.SolvePartTwo);
    }

    [HttpGet("dayTwelve")]
    public async Task<ActionResult<HumanSolution>> DayTwelve([FromServices] DayTwelveService dayTwelveService)
    {
        return await Benchmark(12, dayTwelveService.Solve, dayTwelveService.SolvePartTwo);
    }

    [HttpGet("dayThirteen")]
    public async Task<ActionResult<HumanSolution>> DayThirteen([FromServices] DayThirteenService dayThirteenService)
    {
        return await Benchmark(13, dayThirteenService.Solve, dayThirteenService.SolvePartTwo);
    }

    [HttpGet("dayFourteen")]
    public async Task<ActionResult<HumanSolution>> DayFourteen([FromServices] DayFourteenService dayFourteenService)
    {
        return await Benchmark(14, dayFourteenService.Solve, dayFourteenService.SolvePartTwo);
    }

    [HttpGet("dayFifteen")]
    public async Task<ActionResult<HumanSolution>> DayFifteen([FromServices] DayFifteenService dayFifteenService)
    {
        return await Benchmark(15, dayFifteenService.Solve, dayFifteenService.SolvePartTwo);
    }

    [HttpGet("daySixteen")]
    public async Task<ActionResult<HumanSolution>> DaySixteen([FromServices] DaySixteenService daySixteenService)
    {
        return await Benchmark(16, daySixteenService.Solve, daySixteenService.SolvePartTwo);
    }

    [HttpGet("daySeventeen")]
    public async Task<ActionResult<HumanSolution>> DaySeventeen([FromServices] DaySeventeenService daySeventeenService)
    {
        return await Benchmark(17, daySeventeenService.Solve, daySeventeenService.SolvePartTwo);
    }

    [HttpGet("dayEighteen")]
    public async Task<ActionResult<HumanSolution>> DayEighteen([FromServices] DayEighteenService dayEighteenService)
    {
        return await Benchmark(18, dayEighteenService.Solve, dayEighteenService.SolvePartTwo);
    }

    [HttpGet("dayNineteen")]
    public async Task<ActionResult<HumanSolution>> DayNineteen([FromServices] DayNineteenService dayNineteenService)
    {
        return await Benchmark(19, dayNineteenService.Solve, dayNineteenService.SolvePartTwo);
    }

    [HttpGet("dayTwenty")]
    public async Task<ActionResult<HumanSolution>> DayTwenty([FromServices] DayTwentyService dayTwentyService)
    {
        return await Benchmark(20, dayTwentyService.Solve, dayTwentyService.SolvePartTwo);
    }

    [HttpGet("dayTwentyOne")]
    public async Task<ActionResult<HumanSolution>> DayTwentyOne([FromServices] DayTwentyOneService dayTwentyOneService)
    {
        return await Benchmark(21, dayTwentyOneService.Solve, dayTwentyOneService.SolvePartTwo);
    }

    [HttpGet("dayTwentyTwo")]
    public async Task<ActionResult<HumanSolution>> DayTwentyTwo([FromServices] DayTwentyTwoService dayTwentyTwoService)
    {
        return await Benchmark(22, dayTwentyTwoService.Solve, dayTwentyTwoService.SolvePartTwo);
    }

    [HttpGet("dayTwentyThree")]
    public async Task<ActionResult<HumanSolution>> DayTwentyThree([FromServices] DayTwentyThreeService dayTwentyThreeService)
    {
        return await Benchmark(23, dayTwentyThreeService.Solve, dayTwentyThreeService.SolvePartTwo);
    }

    [HttpGet("dayTwentyFour")]
    public async Task<ActionResult<HumanSolution>> DayTwentyFour([FromServices] DayTwentyFourService dayTwentyFourService)
    {
        return await Benchmark(24, dayTwentyFourService.Solve, dayTwentyFourService.SolvePartTwo);
    }

    private async Task<ActionResult<HumanSolution>> Benchmark(int day, Func<string, string> solvePartOne, Func<string, string> solvePartTwo)
    {
        var input = await challenges.ReadInputAsync(day);

        if (input is null)
        {
            return Problem(detail: $"Input for day {day} is missing.", statusCode: StatusCodes.Status404NotFound);
        }

        var partOne = benchmark.Measure(() => solvePartOne(input));
        var partTwo = benchmark.MeasureIfSolved(() => solvePartTwo(input));

        return Ok(new HumanSolution(day, partOne, partTwo));
    }
}
