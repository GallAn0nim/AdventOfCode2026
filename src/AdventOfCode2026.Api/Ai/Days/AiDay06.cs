namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay06 : IAiPuzzle
{
    private const int GridCorners = 4;
    private const int CornerWires = 2;

    public int Day => 6;

    // Only the middle of a square grid is equally far from all four corners, so the grid never has to be laid out.
    public string SolvePartOne(string input)
    {
        var wires = ReadWires(input);
        var corners = wires.Keys.Where(light => wires[light].Count == CornerWires).ToList();

        if (corners.Count != GridCorners)
            throw new FormatException($"Expected {GridCorners} corner lights, found {corners.Count}.");

        var distancesByCorner = corners.Select(corner => MeasureDistances(wires, corner)).ToList();

        return wires.Keys
            .Single(light => distancesByCorner.Select(distances => distances[light]).Distinct().Count() == 1)
            .ToString();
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
