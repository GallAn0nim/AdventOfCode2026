using System.Numerics;

namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay07 : IAiPuzzle
{
    private const string Shovel = "SHOVEL";
    private const string Barrel = "X";

    // Location names are capital letters, so these keys cannot clash with one inside an equation.
    private const string XConstant = "x";
    private const string YConstant = "y";

    public int Day => 7;

    // Locations can be described more than once or refer to names nobody describes,
    // so every round fills in whatever the known locations allow until the target turns up.
    public string SolvePartOne(string input)
    {
        var instructions = ReadInstructions(input);
        var known = new Dictionary<string, (int X, int Y)>();

        while (!known.ContainsKey(Shovel))
        {
            var knownBefore = known.Count;

            foreach (var instruction in instructions)
            {
                if (Locate(instruction, known) is { } location)
                    known.TryAdd(instruction[0], location);
            }

            if (known.Count == knownBefore)
                throw new InvalidOperationException($"The instructions do not lead to {Shovel}.");
        }

        var (x, y) = known[Shovel];
        return $"{x},{y}";
    }

    // The barrel is only pinned down by several instructions at once, so each one becomes a linear equation
    // (terms adding up to zero). Every equation sheds the names eliminated before it and then eliminates one more,
    // never the barrel, until an equation about the barrel alone is left.
    public string SolvePartTwo(string input)
    {
        var eliminated = new List<(string Name, Dictionary<string, BigInteger> Equation)>();

        foreach (var instruction in ReadInstructions(input))
        {
            var equation = eliminated.Aggregate(ToEquation(instruction), (current, step) => Eliminate(current, step.Name, step.Equation));
            var names = equation.Keys.Except([XConstant, YConstant]).ToList();

            if (names is [Barrel])
                return $"{SolveFor(equation, XConstant)},{SolveFor(equation, YConstant)}";

            if (names.Find(name => name != Barrel) is { } next)
                eliminated.Add((next, equation));
        }

        throw new InvalidOperationException($"The instructions do not lead to {Barrel}.");
    }

    private static List<string[]> ReadInstructions(string input) =>
        [.. input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(' '))];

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

    private static Dictionary<string, BigInteger> ToEquation(string[] instruction)
    {
        switch (instruction)
        {
            case [var name, "is", "at", var coordinates]:
                var (x, y) = ParsePair(coordinates);
                return Combine([(name, 1), (XConstant, -x), (YConstant, -y)]);

            case [var name, "is", var offset, "from", var start]:
                var (right, up) = ParsePair(offset);
                return Combine([(name, 1), (start, -1), (XConstant, -right), (YConstant, -up)]);

            case [var name, "is", "between", var first, "and", var second]:
                return Combine([(name, 2), (first, -1), (second, -1)]);

            default:
                throw new FormatException($"Unknown instruction '{string.Join(' ', instruction)}'.");
        }
    }

    private static Dictionary<string, BigInteger> Eliminate(
        Dictionary<string, BigInteger> equation, string name, Dictionary<string, BigInteger> source)
    {
        if (!equation.TryGetValue(name, out var factor)) return equation;

        var sourceFactor = source[name];
        return Combine(equation.Select(term => (term.Key, term.Value * sourceFactor))
            .Concat(source.Select(term => (term.Key, -term.Value * factor))));
    }

    // Dividing by the common divisor keeps the whole-number factors from growing with every elimination.
    private static Dictionary<string, BigInteger> Combine(IEnumerable<(string Name, BigInteger Factor)> terms)
    {
        var sums = new Dictionary<string, BigInteger>();

        foreach (var (name, factor) in terms)
            sums[name] = sums.GetValueOrDefault(name) + factor;

        var divisor = sums.Values.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor);

        return sums.Where(term => !term.Value.IsZero).ToDictionary(term => term.Key, term => term.Value / divisor);
    }

    private static BigInteger SolveFor(Dictionary<string, BigInteger> equation, string constant)
    {
        var coordinate = BigInteger.DivRem(-equation.GetValueOrDefault(constant), equation[Barrel], out var remainder);

        return remainder.IsZero
            ? coordinate
            : throw new InvalidOperationException($"{Barrel} falls between whole coordinates.");
    }

    private static (int X, int Y) ParsePair(string pair)
    {
        var numbers = pair.Split(',');
        return (int.Parse(numbers[0]), int.Parse(numbers[1]));
    }

    private static int Halve(int sum) =>
        sum % 2 == 0 ? sum / 2 : throw new InvalidOperationException("A location falls between whole coordinates.");
}
