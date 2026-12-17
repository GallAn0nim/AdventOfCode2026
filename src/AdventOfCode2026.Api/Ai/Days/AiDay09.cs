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

    // For each side of a tile: where the neighbour is, which shapes reach out to it and which of its shapes reach back.
    private static readonly (int Down, int Right, string Reaching, string ReachingBack)[] Sides =
    [
        (-1, 0, "|LJ", "|F7"),
        (1, 0, "|F7", "|LJ"),
        (0, -1, "-7J", "-FL"),
        (0, 1, "-FL", "-7J")
    ];

    public int Day => 9;

    public string SolvePartOne(string input)
    {
        var board = DeduceShapes(input);
        var printTime = 0L;

        for (var row = 0; row < board.Length; row++)
            for (var column = 0; column < board[row].Length; column++)
                if (board[row][column] is [var shape] && PrintTimes.TryGetValue(shape, out var baseTime))
                    printTime += baseTime * (1 + row + 1000L * column);

        return printTime.ToString();
    }

    // Every tile holds the shapes it can still be. Only neighbouring tiles are compared: the puzzle's larger example
    // leaves tiles unknown that reasoning about the whole board would settle.
    private static string[][] DeduceShapes(string input)
    {
        var board = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Select(tile => tile == Damaged ? AllShapes : tile.ToString()).ToArray())
            .ToArray();
        bool changed;

        do
        {
            changed = false;

            for (var row = 0; row < board.Length; row++)
            {
                for (var column = 0; column < board[row].Length; column++)
                {
                    var possible = string.Concat(board[row][column].Where(shape => Fits(board, row, column, shape)));
                    if (possible.Length == board[row][column].Length) continue;

                    if (possible.Length == 0)
                        throw new InvalidOperationException($"No shape fits row {row + 1}, column {column + 1}.");

                    board[row][column] = possible;
                    changed = true;
                }
            }
        } while (changed);

        return board;
    }

    private static bool Fits(string[][] board, int row, int column, char shape)
    {
        foreach (var side in Sides)
        {
            var neighbour = board.ElementAtOrDefault(row + side.Down)?.ElementAtOrDefault(column + side.Right) ?? Obstruction;
            var reaches = side.Reaching.Contains(shape);

            if (!neighbour.Any(other => side.ReachingBack.Contains(other) == reaches)) return false;
        }

        return true;
    }
}
