namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay07 : IAiPuzzle
{
    private const string Target = "SHOVEL";

    public int Day => 7;

    // Locations can be described more than once or refer to names nobody describes,
    // so every round fills in whatever the known locations allow until the target turns up.
    public string SolvePartOne(string input)
    {
        var instructions = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(' '))
            .ToList();
        var known = new Dictionary<string, (int X, int Y)>();

        while (!known.ContainsKey(Target))
        {
            var knownBefore = known.Count;

            foreach (var instruction in instructions)
            {
                if (Locate(instruction, known) is { } location)
                    known.TryAdd(instruction[0], location);
            }

            if (known.Count == knownBefore)
                throw new InvalidOperationException($"The instructions do not lead to {Target}.");
        }

        var (x, y) = known[Target];
        return $"{x},{y}";
    }

    private static (int X, int Y)? Locate(string[] instruction, Dictionary<string, (int X, int Y)> known)
    {
        switch (instruction)
        {
            case [_, "is", "at", var coordinates]:
                return ParsePair(coordinates);

            case [_, "is", var offset, "from", var start]:
                if (!known.TryGetValue(start, out var origin)) return null;

                var (right, up) = ParsePair(offset);
                return (origin.X + right, origin.Y + up);

            case [_, "is", "between", var first, "and", var second]:
                if (!known.TryGetValue(first, out var a) || !known.TryGetValue(second, out var b)) return null;

                return (Halve(a.X + b.X), Halve(a.Y + b.Y));

            default:
                throw new FormatException($"Unknown instruction '{string.Join(' ', instruction)}'.");
        }
    }

    private static (int X, int Y) ParsePair(string pair)
    {
        var numbers = pair.Split(',');
        return (int.Parse(numbers[0]), int.Parse(numbers[1]));
    }

    private static int Halve(int sum) =>
        sum % 2 == 0 ? sum / 2 : throw new InvalidOperationException("A location falls between whole coordinates.");
}
