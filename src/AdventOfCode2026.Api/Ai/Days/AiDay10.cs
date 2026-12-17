namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay10 : IAiPuzzle
{
    private const char Crystal = '#';
    private const char Robot = '@';
    private const char Shelter = 'S';
    private const int Unreachable = int.MaxValue;

    private static readonly (int Down, int Right)[] Moves = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    public int Day => 10;

    public string SolvePartOne(string input) =>
        MultiplyRegions(input, areas => areas.Sum(area => area.ShelterDistance));

    public string SolvePartTwo(string input) => MultiplyRegions(input, CountBroadcasts);

    private static string MultiplyRegions(string input, Func<List<Area>, int> countInstructions) =>
        input.ReplaceLineEndings("\n").Trim()
            .Split("\n\n")
            .Select(region => countInstructions(FindAreas(region.Split('\n'))))
            .Aggregate(1L, (product, instructions) => product * instructions)
            .ToString();

    private static List<Area> FindAreas(string[] map) =>
        [.. from row in Enumerable.Range(0, map.Length)
            from column in Enumerable.Range(0, map[row].Length)
            where map[row][column] == Robot
            select Explore(map, (row, column))];

    // Every robot is walled off with a shelter of its own, so robots never compete or get in each other's way.
    // Cells are numbered in the order they are reached, which makes the robot's own cell number 0.
    private static Area Explore(string[] map, (int Row, int Column) robot)
    {
        var cells = new List<(int Row, int Column)> { robot };
        var numbers = new Dictionary<(int Row, int Column), int> { [robot] = 0 };
        var distances = new List<int> { 0 };
        var next = new List<int[]>();

        for (var cell = 0; cell < cells.Count; cell++)
        {
            next.Add([.. Moves.Select(move => Move(cell, move.Down, move.Right))]);
        }

        var robots = cells.Count(cell => map[cell.Row][cell.Column] == Robot);
        var shelters = cells.Where(cell => map[cell.Row][cell.Column] == Shelter).ToList();

        if (robots != 1 || shelters.Count != 1)
            throw new InvalidOperationException("Every robot needs an area with exactly one shelter to itself.");

        var shelter = numbers[shelters[0]];
        return new Area([.. next], shelter, distances[shelter]);

        int Move(int cell, int down, int right)
        {
            var target = (Row: cells[cell].Row + down, Column: cells[cell].Column + right);
            if (map[target.Row][target.Column] == Crystal) return cell;

            if (numbers.TryAdd(target, cells.Count))
            {
                cells.Add(target);
                distances.Add(distances[cell] + 1);
            }

            return numbers[target];
        }
    }

    // A* over the cells of all robots together, kept as a string with one character per robot.
    // Sheltering the whole group takes at least as long as sheltering its slowest pair, which keeps the search small.
    private static int CountBroadcasts(List<Area> areas)
    {
        var pairs = (
            from second in Enumerable.Range(0, areas.Count)
            from first in Enumerable.Range(0, second)
            select (First: first, Second: second, Distances: MeasurePair(areas[first], areas[second]))).ToList();

        var start = new string('\0', areas.Count);
        var goal = string.Concat(areas.Select(area => (char)area.Shelter));
        var instructions = new Dictionary<string, int> { [start] = 0 };
        var queue = new PriorityQueue<string, (int Total, int Remaining)>([(start, (0, 0))]);
        var settled = new HashSet<string>();

        while (queue.TryDequeue(out var cells, out _))
        {
            if (cells == goal) return instructions[cells];
            if (!settled.Add(cells)) continue;

            for (var direction = 0; direction < Moves.Length; direction++)
            {
                var next = string.Concat(areas.Select((area, robot) => (char)area.Next[cells[robot]][direction]));
                var total = instructions[cells] + 1;
                if (instructions.TryGetValue(next, out var known) && known <= total) continue;

                var remaining = pairs.Select(pair => pair.Distances[next[pair.First], next[pair.Second]]).DefaultIfEmpty().Max();
                if (remaining == Unreachable) continue;

                instructions[next] = total;
                queue.Enqueue(next, (total + remaining, remaining));
            }
        }

        throw new InvalidOperationException("The robots can never all be in their shelters at the same time.");
    }

    // Walks backwards from both shelters to get the instructions two robots need from every pair of cells.
    private static int[,] MeasurePair(Area first, Area second)
    {
        var (firstSources, secondSources) = (FindSources(first), FindSources(second));
        var distances = new int[first.Next.Length, second.Next.Length];
        for (var i = 0; i < first.Next.Length; i++)
            for (var j = 0; j < second.Next.Length; j++)
                distances[i, j] = Unreachable;

        distances[first.Shelter, second.Shelter] = 0;
        var queue = new Queue<(int First, int Second)>([(first.Shelter, second.Shelter)]);

        while (queue.TryDequeue(out var cells))
        {
            for (var direction = 0; direction < Moves.Length; direction++)
            {
                foreach (var i in firstSources[direction][cells.First])
                {
                    foreach (var j in secondSources[direction][cells.Second])
                    {
                        if (distances[i, j] != Unreachable) continue;

                        distances[i, j] = distances[cells.First, cells.Second] + 1;
                        queue.Enqueue((i, j));
                    }
                }
            }
        }

        return distances;
    }

    // For every direction and cell: the cells from which that direction leads there.
    private static int[][][] FindSources(Area area) =>
        [.. Enumerable.Range(0, Moves.Length).Select(direction =>
        {
            var cells = Enumerable.Range(0, area.Next.Length).ToList();
            var sources = cells.ToLookup(cell => area.Next[cell][direction]);
            return cells.Select(cell => sources[cell].ToArray()).ToArray();
        })];

    // Next holds, for every cell, the cell each direction leads to: the same cell when a crystal is in the way.
    private sealed record Area(int[][] Next, int Shelter, int ShelterDistance);
}
