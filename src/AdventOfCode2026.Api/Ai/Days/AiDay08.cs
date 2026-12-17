namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay08 : IAiPuzzle
{
    private const int ShortestSeed = 2;
    private const long PartTwoStartOffset = 100_000_000_000_000;

    public int Day => 8;

    public string SolvePartOne(string input) => ReadPassword(input);

    public string SolvePartTwo(string input) => ReadPassword(input, PartTwoStartOffset);

    private static string ReadPassword(string input, long startOffset = 0)
    {
        var parameters = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(": "))
            .ToDictionary(pair => pair[0], pair => pair[1]);
        var seed = parameters["Seed"];
        var start = long.Parse(parameters["Password start"]) + startOffset;
        var length = int.Parse(parameters["Password length"]);

        if (seed.Length < ShortestSeed)
            throw new FormatException($"Step 2 needs a seed of at least {ShortestSeed} letters.");

        return string.Concat(Enumerable.Range(0, length).Select(index => LetterAt(seed, start + index)));
    }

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
