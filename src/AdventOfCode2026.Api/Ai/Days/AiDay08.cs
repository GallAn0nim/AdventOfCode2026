namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay08 : IAiPuzzle
{
    private const int ShortestSeed = 2;

    public int Day => 8;

    public string SolvePartOne(string input)
    {
        var parameters = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(": "))
            .ToDictionary(pair => pair[0], pair => pair[1]);
        var seed = parameters["Seed"];
        var start = long.Parse(parameters["Password start"]);
        var length = int.Parse(parameters["Password length"]);

        if (seed.Length < ShortestSeed)
            throw new FormatException($"Step 2 needs a seed of at least {ShortestSeed} letters.");

        return ReadPassword(seed, start, length);
    }

    private static string ReadPassword(string seed, long start, int length) =>
        string.Concat(Enumerable.Range(0, length).Select(offset => LetterAt(seed, start + offset)));

    // Step N appends N letters: the ones at positions N to 2N-1, last one first. So any letter past the seed
    // is a copy whose source position follows from its own, and the long string never has to be built.
    // shortcut: double precision finds the right step up to about 10^15 letters, use an integer square root beyond that.
    private static char LetterAt(string seed, long position)
    {
        while (position > seed.Length)
        {
            var appended = position - seed.Length;
            var step = (long)Math.Ceiling((Math.Sqrt(8d * appended + 1) - 1) / 2);
            var placeInStep = appended - step * (step - 1) / 2;
            position = 2 * step - placeInStep;
        }

        return seed[(int)position - 1];
    }
}
