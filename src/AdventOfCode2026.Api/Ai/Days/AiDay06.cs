namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay06 : IAiPuzzle
{
    private const int GridCorners = 4;
    private const int CornerWires = 2;
    private const int LightToLocate = 2026;

    private static readonly Dictionary<int, (int X, int Y)> KnownLights = new()
    {
        [1] = (47, 30),
        [2] = (29, 59),
        [3] = (56, 35)
    };

    private static readonly Func<int, int, (int X, int Y)>[] Orientations =
    [
        (x, y) => (x, y), (x, y) => (-x, y), (x, y) => (x, -y), (x, y) => (-x, -y),
        (x, y) => (y, x), (x, y) => (-y, x), (x, y) => (y, -x), (x, y) => (-y, -x)
    ];

    public int Day => 6;

    // Only the middle of a square grid is equally far from all four corners, so the grid never has to be laid out.
    public string SolvePartOne(string input)
    {
        var distancesByCorner = MeasureFromCorners(input);

        return distancesByCorner[0].Keys
            .Single(light => distancesByCorner.Select(distances => distances[light]).Distinct().Count() == 1)
            .ToString();
    }

    public string SolvePartTwo(string input) => Locate(input, KnownLights, LightToLocate);

    public static string Locate(string input, IReadOnlyDictionary<int, (int X, int Y)> knownLights, int light)
    {
        var distancesByCorner = MeasureFromCorners(input);
        var origin = distancesByCorner[0];
        var originCorner = origin.Single(entry => entry.Value == 0).Key;
        var adjacent = distancesByCorner[1..].MinBy(distances => distances[originCorner])!;
        var side = adjacent[originCorner];
        var (pivot, pivotTarget) = knownLights.First();

        return Orientations
            .Where(orient => knownLights.All(known => Place(orient, known.Key) == known.Value))
            .Select(orient => Place(orient, light))
            .Distinct()
            .Select(position => $"{position.X},{position.Y}")
            .Single();

        (int X, int Y) Place(Func<int, int, (int X, int Y)> orient, int id)
        {
            var offset = orient(Across(id) - Across(pivot), Down(id) - Down(pivot));
            return (pivotTarget.X + offset.X, pivotTarget.Y + offset.Y);
        }

        // Along the edge between two adjacent corners one distance grows as the other shrinks; going down grows both.
        int Across(int id) => (origin[id] - adjacent[id] + side) / 2;

        int Down(int id) => origin[id] - Across(id);
    }

    private static List<Dictionary<int, int>> MeasureFromCorners(string input)
    {
        var wires = ReadWires(input);
        var corners = wires.Keys.Where(light => wires[light].Count == CornerWires).ToList();

        var side = (int)Math.Sqrt(wires.Count);
        var wireEnds = wires.Values.Sum(neighbours => neighbours.Count);

        if (corners.Count != GridCorners || side * side != wires.Count || wireEnds != 4 * side * (side - 1))
            throw new FormatException("The manual does not describe a complete square grid.");

        return [.. corners.Select(corner => MeasureDistances(wires, corner))];
    }

    private static Dictionary<int, HashSet<int>> ReadWires(string input)
    {
        var wires = new Dictionary<int, HashSet<int>>();

        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var lights = line.Split('-', ',').Select(int.Parse).ToArray();

            foreach (var neighbour in lights[1..])
            {
                Connect(lights[0], neighbour);
                Connect(neighbour, lights[0]);
            }
        }

        return wires;

        void Connect(int from, int to)
        {
            if (!wires.TryGetValue(from, out var neighbours))
                wires[from] = neighbours = [];

            neighbours.Add(to);
        }
    }

    private static Dictionary<int, int> MeasureDistances(Dictionary<int, HashSet<int>> wires, int start)
    {
        var distances = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>([start]);

        while (queue.TryDequeue(out var light))
        {
            foreach (var neighbour in wires[light])
            {
                if (distances.TryAdd(neighbour, distances[light] + 1))
                    queue.Enqueue(neighbour);
            }
        }

        return distances;
    }
}
