namespace AdventOfCode2026.Api.Ai.Days;

public sealed class AiDay03 : IAiPuzzle
{
    public int Day => 3;

    public string SolvePartOne(string input)
    {
        var grid = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var squares = 0L;

        for (var row = 0; row < grid.Length; row++)
        {
            for (var left = 0; left < grid[row].Length; left++)
            {
                if (grid[row][left] != '#') continue;

                for (var right = left + 1; right < grid[row].Length; right++)
                {
                    var bottom = row + right - left;
                    if (bottom >= grid.Length) break;

                    if (grid[row][right] == '#' && grid[bottom][left] == '#' && grid[bottom][right] == '#')
                        squares++;
                }
            }
        }

        return squares.ToString();
    }

    // Each square has exactly one edge vector (across, down) with across > 0 and down >= 0,
    // so walking that edge from its start corner counts every square once.
    public string SolvePartTwo(string input)
    {
        var grid = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        bool IsTree(int row, int column) =>
            row >= 0 && row < grid.Length && column >= 0 && column < grid[row].Length && grid[row][column] == '#';

        var trees = new List<(int Row, int Column)>();
        for (var row = 0; row < grid.Length; row++)
            for (var column = 0; column < grid[row].Length; column++)
                if (grid[row][column] == '#') trees.Add((row, column));

        var squares = 0L;

        foreach (var start in trees)
        {
            foreach (var next in trees)
            {
                var across = next.Column - start.Column;
                var down = next.Row - start.Row;
                if (across <= 0 || down < 0) continue;

                if (IsTree(next.Row + across, next.Column - down) && IsTree(start.Row + across, start.Column - down))
                    squares++;
            }
        }

        return squares.ToString();
    }
}
