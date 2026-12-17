namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay11 : IAiPuzzle
{
    private const long ItemNumber = 2026;

    public int Day => 11;

    public string SolvePartOne(string input) =>
        ReadInstructions(input)
            .Aggregate(ItemNumber, (accumulator, instruction) => instruction.Run(accumulator))
            .ToString();

    // Runs every location at once, as segments of accumulator values shared by the same number of locations.
    // Each instruction moves the accumulator's distance from zero by at most its number, which limits where to look.
    public string SolvePartTwo(string input)
    {
        var instructions = ReadInstructions(input);
        var furthest = ItemNumber + instructions.Sum(instruction => Math.Abs(instruction.Number));
        List<Segment> segments = [new(-furthest, furthest, 1)];

        foreach (var instruction in instructions)
            segments = Merge(segments.SelectMany(instruction.Run));

        return segments
            .Where(segment => segment.First <= ItemNumber && ItemNumber <= segment.Last)
            .Sum(segment => segment.Locations)
            .ToString();
    }

    public static long Run(long accumulator, string instruction) => Parse(instruction).Run(accumulator);

    private static List<Instruction> ReadInstructions(string input) =>
        [.. input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Parse)];

    private static Instruction Parse(string line) =>
        line.Split(' ') switch
        {
            [.. var operation, "if", "acc", "<", var limit] => Parse(operation) with { Highest = long.Parse(limit) - 1 },
            [.. var operation, "if", "acc", ">", var limit] => Parse(operation) with { Lowest = long.Parse(limit) + 1 },
            var operation => Parse(operation)
        };

    private static Instruction Parse(string[] operation) =>
        operation switch
        {
            ["acc", "=", "acc", "+", var number] => new Instruction(long.Parse(number), 1),
            ["acc", "=", var number, "-", "acc"] => new Instruction(long.Parse(number), -1),
            _ => throw new FormatException($"Unknown instruction '{string.Join(' ', operation)}'.")
        };

    // Segments may overlap after an instruction. Adding up where each one starts and stops gives separate segments again.
    private static List<Segment> Merge(IEnumerable<Segment> segments)
    {
        var changes = new SortedDictionary<long, long>();

        foreach (var segment in segments)
        {
            changes[segment.First] = changes.GetValueOrDefault(segment.First) + segment.Locations;
            changes[segment.Last + 1] = changes.GetValueOrDefault(segment.Last + 1) - segment.Locations;
        }

        var merged = new List<Segment>();
        var first = 0L;
        var locations = 0L;

        foreach (var (value, change) in changes)
        {
            if (change == 0) continue;
            if (locations > 0) merged.Add(new Segment(first, value - 1, locations));

            first = value;
            locations += change;
        }

        return merged;
    }

    private readonly record struct Segment(long First, long Last, long Locations);

    // Sets the accumulator to Number + Sign * accumulator, but only for accumulators from Lowest to Highest.
    private sealed record Instruction(long Number, int Sign)
    {
        public long Lowest { get; init; } = long.MinValue;

        public long Highest { get; init; } = long.MaxValue;

        public long Run(long accumulator) =>
            accumulator >= Lowest && accumulator <= Highest ? Number + Sign * accumulator : accumulator;

        public IEnumerable<Segment> Run(Segment segment)
        {
            if (segment.First < Lowest)
                yield return segment with { Last = Math.Min(segment.Last, Lowest - 1) };

            if (segment.Last > Highest)
                yield return segment with { First = Math.Max(segment.First, Highest + 1) };

            var first = Math.Max(segment.First, Lowest);
            var last = Math.Min(segment.Last, Highest);
            if (first > last) yield break;

            var (start, end) = (Run(first), Run(last));
            yield return segment with { First = Math.Min(start, end), Last = Math.Max(start, end) };
        }
    }
}
