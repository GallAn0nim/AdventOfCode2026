namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay09 : IAiPuzzle
{
    private const char Damaged = '.';
    private const string Obstruction = "#";
    private const string AllShapes = "|-F7LJ";

    private static readonly Dictionary<char, int> PrintTimes = new()
    {
        ['|'] = 2, ['-'] = 3, ['F'] = 5, ['7'] = 7, ['L'] = 11, ['J'] = 13
    };

    private static readonly Side Below = new(1, 0, "|F7", "|LJ");
    private static readonly Side ToTheRight = new(0, 1, "-FL", "-7J");
    private static readonly Side[] Sides = [new(-1, 0, "|LJ", "|F7"), Below, new(0, -1, "-7J", "-FL"), ToTheRight];

    public int Day => 9;

    // Only neighbouring tiles are compared: the puzzle's larger example leaves tiles unknown
    // that reasoning about the whole board would settle.
    public string SolvePartOne(string input)
    {
        var board = ReadBoard(input);

        if (!DeduceShapes(board, AllTiles(board)))
            throw new InvalidOperationException("The board has a tile that no shape fits.");

        return SumPrintTimes(board);
    }

    public string SolvePartTwo(string input)
    {
        var board = ReadBoard(input);
        var repaired = CloseSingleLoop(board, AllTiles(board))
            ?? throw new InvalidOperationException("The traces cannot form a single loop.");

        return SumPrintTimes(repaired);
    }

    // Every tile holds the shapes it can still be.
    private static string[][] ReadBoard(string input) =>
        [.. input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Select(tile => tile == Damaged ? AllShapes : tile.ToString()).ToArray())];

    private static IEnumerable<Tile> AllTiles(string[][] board) =>
        board.SelectMany((shapes, row) => shapes.Select((_, column) => new Tile(row, column)));

    private static string SumPrintTimes(string[][] board) =>
        AllTiles(board)
            .Where(tile => board[tile.Row][tile.Column].Length == 1)
            .Sum(tile => PrintTimes.GetValueOrDefault(board[tile.Row][tile.Column][0]) * (1 + tile.Row + 1000L * tile.Column))
            .ToString();

    // Rechecks the given tiles and, whenever one loses a shape, its neighbours. False means a tile ran out of shapes.
    private static bool DeduceShapes(string[][] board, IEnumerable<Tile> tiles)
    {
        var queue = new Queue<Tile>(tiles);

        while (queue.TryDequeue(out var tile))
        {
            var shapes = board[tile.Row][tile.Column];
            var fitting = string.Concat(shapes.Where(shape => Fits(board, tile, shape)));

            if (fitting.Length == 0) return false;
            if (fitting.Length == shapes.Length) continue;

            board[tile.Row][tile.Column] = fitting;

            foreach (var side in Sides)
                if (IsOnBoard(board, tile.Next(side))) queue.Enqueue(tile.Next(side));
        }

        return true;
    }

    private static bool Fits(string[][] board, Tile tile, char shape)
    {
        foreach (var side in Sides)
        {
            var next = tile.Next(side);
            var neighbour = IsOnBoard(board, next) ? board[next.Row][next.Column] : Obstruction;
            var reaches = side.Reaching.Contains(shape);

            if (!neighbour.Any(other => side.ReachingBack.Contains(other) == reaches)) return false;
        }

        return true;
    }

    private static bool IsOnBoard(string[][] board, Tile tile) =>
        tile.Row >= 0 && tile.Row < board.Length && tile.Column >= 0 && tile.Column < board[tile.Row].Length;

    // Alternates both deductions until they run dry, then tries the shapes of an open tile one by one.
    private static string[][]? CloseSingleLoop(string[][] board, IEnumerable<Tile> tiles)
    {
        for (var changed = tiles.ToList(); changed.Count > 0;)
        {
            if (!DeduceShapes(board, changed)) return null;
            if (!AvoidSmallLoops(board, out changed)) return null;
        }

        var openTiles = AllTiles(board).Where(tile => board[tile.Row][tile.Column].Length > 1).ToList();
        if (openTiles.Count == 0) return board;

        var guess = openTiles.MinBy(tile => board[tile.Row][tile.Column].Length);

        foreach (var shape in board[guess.Row][guess.Column])
        {
            string[][] attempt = [.. board.Select(shapes => shapes.ToArray())];
            attempt[guess.Row][guess.Column] = shape.ToString();
            var neighbours = Sides.Select(guess.Next).Where(tile => IsOnBoard(board, tile));

            if (CloseSingleLoop(attempt, neighbours) is { } repaired) return repaired;
        }

        return null;
    }

    // Joins tiles that certainly connect into chains. Two ends of one chain must not meet before the chain holds
    // every trace, so undecided connections within a chain are ruled out. False means a small loop is already closed.
    private static bool AvoidSmallLoops(string[][] board, out List<Tile> changed)
    {
        changed = [];
        var traces = AllTiles(board).Where(tile => board[tile.Row][tile.Column] != Obstruction).ToList();
        var parents = traces.ToDictionary(tile => tile);
        var sizes = traces.ToDictionary(tile => tile, _ => 1);
        var undecided = new List<(Tile Tile, Side Side)>();

        foreach (var tile in traces)
        {
            foreach (var side in new[] { Below, ToTheRight })
            {
                var shapes = board[tile.Row][tile.Column];
                var reaching = shapes.Count(shape => side.Reaching.Contains(shape));
                if (reaching == 0) continue;

                if (reaching < shapes.Length)
                {
                    undecided.Add((tile, side));
                    continue;
                }

                var chain = FindChain(tile);
                var nextChain = FindChain(tile.Next(side));

                if (chain != nextChain)
                {
                    parents[chain] = nextChain;
                    sizes[nextChain] += sizes[chain];
                }
                else if (sizes[chain] < traces.Count)
                {
                    return false;
                }
            }
        }

        foreach (var (tile, side) in undecided)
        {
            var chain = FindChain(tile);
            if (chain != FindChain(tile.Next(side)) || sizes[chain] == traces.Count) continue;

            board[tile.Row][tile.Column] = string.Concat(board[tile.Row][tile.Column].Where(shape => !side.Reaching.Contains(shape)));
            changed.AddRange([tile, .. Sides.Select(tile.Next).Where(next => IsOnBoard(board, next))]);
        }

        return true;

        Tile FindChain(Tile tile)
        {
            while (parents[tile] != tile)
                tile = parents[tile] = parents[parents[tile]];

            return tile;
        }
    }

    private readonly record struct Tile(int Row, int Column)
    {
        public Tile Next(Side side) => new(Row + side.Down, Column + side.Right);
    }

    // Where the neighbour is, which shapes reach out to it and which of its shapes reach back.
    private sealed record Side(int Down, int Right, string Reaching, string ReachingBack);
}
