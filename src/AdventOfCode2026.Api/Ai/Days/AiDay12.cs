namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay12 : IAiPuzzle
{
    private const char Workshop = 'T';
    private const char Wall = '#';
    private const char Empty = '.';
    private const int Expansions = 8;

    public int Day => 12;

    public string SolvePartOne(string input) => CountSteps(input, Expansions).ToString();

    // The full map is far too large to draw, but a room only matters through the distances between its doors.
    // Those are measured for every room type in mundane mode, then for rooms filled with such rooms, and so on.
    public static long CountSteps(string input, int expansions)
    {
        var rooms = ReadRooms(input);
        var tiles = new Dictionary<char, Layout> { [Wall] = new([]), [Empty] = OpenTile() };
        var layouts = rooms.ToDictionary(room => room.Name, room => Deploy(room.Mundane, tiles, 1));
        var size = rooms[0].Mundane.Length;

        for (var deployment = 0; deployment <= expansions; deployment++)
        {
            var (parts, partSize) = (layouts, size);
            layouts = rooms.ToDictionary(room => room.Name, room => Deploy(room.Recursive, parts, partSize));
            size *= rooms[0].Recursive.Length;
        }

        var crossings =
            from start in layouts[Workshop].Distances
            where start.Key.Side == Side.Left
            from end in start.Value
            where end.Key.Side == Side.Right
            select (long?)end.Value;

        return crossings.Min() ?? throw new InvalidOperationException("The receiving department cannot be reached.");
    }

    private static List<Room> ReadRooms(string input) =>
        [.. input.ReplaceLineEndings("\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Chunk(3)
            .Select(blocks => new Room(blocks[0]["Room \"".Length], blocks[1].Split('\n'), blocks[2].Split('\n')))];

    private static Layout OpenTile()
    {
        var doors = Enum.GetValues<Side>().Select(side => new Door(side, 0)).ToList();
        return new(doors.ToDictionary(door => door, door => doors.Where(other => other != door).ToDictionary(other => other, _ => 0L)));
    }

    // Doors that lead to no other door are dropped. That loses no path, and it keeps the number of doors
    // from growing fivefold with every expansion.
    private static Layout Deploy(string[] diagram, Dictionary<char, Layout> parts, int partSize)
    {
        var outerDoors = new Dictionary<Position, Door>();

        for (var row = 0; row < diagram.Length; row++)
        {
            for (var column = 0; column < diagram.Length; column++)
            {
                foreach (var door in parts[diagram[row][column]].Distances.Keys)
                {
                    var position = new Position(row, column, door);
                    if (IsInside(diagram, Opposite(position))) continue;

                    var index = door.Side is Side.Top or Side.Bottom ? column : row;
                    outerDoors[position] = door with { Offset = index * partSize + door.Offset };
                }
            }
        }

        var distances = new Dictionary<Door, Dictionary<Door, long>>();
        foreach (var (position, door) in outerDoors)
        {
            var reachable = Measure(diagram, parts, position)
                .Where(reached => reached.Key != position && outerDoors.ContainsKey(reached.Key))
                .ToDictionary(reached => outerDoors[reached.Key], reached => reached.Value);

            if (reachable.Count > 0) distances[door] = reachable;
        }

        return new(distances);
    }

    private static Dictionary<Position, long> Measure(string[] diagram, Dictionary<char, Layout> parts, Position start)
    {
        var distances = new Dictionary<Position, long>();
        var queue = new PriorityQueue<Position, long>([(start, 0)]);

        while (queue.TryDequeue(out var position, out var distance))
        {
            if (!distances.TryAdd(position, distance)) continue;

            foreach (var (door, steps) in LayoutAt(position).Distances[position.Door])
                queue.Enqueue(position with { Door = door }, distance + steps);

            var opposite = Opposite(position);
            if (IsInside(diagram, opposite) && LayoutAt(opposite).Distances.ContainsKey(opposite.Door))
                queue.Enqueue(opposite, distance + 1);
        }

        return distances;

        Layout LayoutAt(Position position) => parts[diagram[position.Row][position.Column]];
    }

    private static Position Opposite(Position position)
    {
        var (row, column, door) = position;
        return door.Side switch
        {
            Side.Top => new(row - 1, column, door with { Side = Side.Bottom }),
            Side.Bottom => new(row + 1, column, door with { Side = Side.Top }),
            Side.Left => new(row, column - 1, door with { Side = Side.Right }),
            _ => new(row, column + 1, door with { Side = Side.Left })
        };
    }

    private static bool IsInside(string[] diagram, Position position) =>
        position.Row >= 0 && position.Row < diagram.Length && position.Column >= 0 && position.Column < diagram.Length;

    private enum Side { Top, Bottom, Left, Right }

    // Offset counts tiles from the top or left end of the side.
    private readonly record struct Door(Side Side, int Offset);

    private readonly record struct Position(int Row, int Column, Door Door);

    private sealed record Layout(Dictionary<Door, Dictionary<Door, long>> Distances);

    private sealed record Room(char Name, string[] Recursive, string[] Mundane);
}
