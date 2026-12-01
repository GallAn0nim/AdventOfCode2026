namespace AdventOfCode2026.Api.Challenges;

public class ChallengeStore
{
    public const int FirstDay = 1;
    public const int LastDay = 24;

    private const string InputFileName = "input.txt";
    private const string ResultFileName = "result.json";

    private static readonly string ChallengesDirectory = Path.Combine(AppContext.BaseDirectory, "Challenges");

    public Task<string?> ReadInputAsync(int dayNumber)
    {
        return ReadDayFileAsync(dayNumber, InputFileName);
    }

    public Task<string?> ReadResultAsync(int dayNumber)
    {
        return ReadDayFileAsync(dayNumber, ResultFileName);
    }

    private static async Task<string?> ReadDayFileAsync(int dayNumber, string fileName)
    {
        var path = Path.Combine(ChallengesDirectory, $"Day{dayNumber:00}", fileName);

        if (!File.Exists(path))
        {
            return null;
        }

        return await File.ReadAllTextAsync(path);
    }
}
