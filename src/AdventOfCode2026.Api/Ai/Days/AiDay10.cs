namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay10 : IAiPuzzle
{
    private const char Crystal = '#';
    private const char Robot = '@';
    private const char Shelter = 'S';

    private static readonly (int Down, int Right)[] Moves = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    public int Day => 10;

    public string SolvePartOne(string input) =>
        input.ReplaceLineEndings("\n").Trim()
            .Split("\n\n")
            .Select(region => CountInstructions(region.Split('\n')))
            .Aggregate(1L, (product, instructions) => product * instructions)
            .ToString();

    private static long CountInstructions(string[] map) =>
        FindRobots(map).Sum(robot => DistanceToShelter(map, robot));

    private static IEnumerable<(int Row, int Column)> FindRobots(string[] map) =>
        from row in Enumerable.Range(0, map.Length)
        from column in Enumerable.Range(0, map[row].Length)
        where map[row][column] == Robot
        select (row, column);

    // Every robot is walled off with a shelter of its own, so robots never compete or get in each other's way.
    private static int DistanceToShelter(string[] map, (int Row, int Column) robot)
    {
        var distances = new Dictionary<(int Row, int Column), int> { [robot] = 0 };
        var queue = new Queue<(int Row, int Column)>([robot]);

        while (queue.TryDequeue(out var position))
        {
            foreach (var (down, right) in Moves)
            {
                var next = (Row: position.Row + down, Column: position.Column + right);

                if (map[next.Row][next.Column] != Crystal && distances.TryAdd(next, distances[position] + 1))
                    queue.Enqueue(next);
            }
        }

        var robots = distances.Keys.Count(position => map[position.Row][position.Column] == Robot);
        var shelters = distances.Keys.Where(position => map[position.Row][position.Column] == Shelter).ToList();

        return robots == 1 && shelters is [var shelter]
            ? distances[shelter]
            : throw new InvalidOperationException("Every robot needs an area with exactly one shelter to itself.");
    }
}
