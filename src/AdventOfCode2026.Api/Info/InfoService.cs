using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Api.Info;

public class InfoService(ChallengeStore challenges)
{
    private const string AboutAdventText = """
        Advent of Code is an Advent calendar of small programming puzzles for a variety of skill levels that can be solved in any programming language you like. People use them as interview prep, company training, university coursework, practice problems, a speed contest, or to challenge each other.

        You don't need a computer science background to participate - just a little programming knowledge and some problem solving skills will get you pretty far. Nor do you need a fancy computer; every problem has a solution that completes in at most 15 seconds on ten-year-old hardware. Author of this event is Eric Wastl. https://adventofcode.com/2026
        """;

    private const string MyApproachText = """
        In the era of AI it's easy to just ask it to solve a puzzle and say it's done, but I want to do it properly, as the author intended, without AI. On the other hand, lately I do a lot with AI, so I decided to split it. I will solve the challenges on my own and let AI solve them too, so we can compare how I approached each one, how AI approached it, and what the difference in code is. Later maybe I will add benchmarks and have a little race with AI.
        """;

    public string AboutAdvent()
    {
        return AboutAdventText;
    }

    public string MyApproach()
    {
        return MyApproachText;
    }

    public async Task<ChallengeResult?> ReadChallengeResultAsync(int dayNumber)
    {
        var result = await challenges.ReadResultAsync(dayNumber);

        if (result is null)
        {
            return null;
        }

        return ChallengeResult.FromJson(result);
    }
}
