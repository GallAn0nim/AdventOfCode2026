using AdventOfCode2026.Api.Ai.Days;
using AdventOfCode2026.Api.Challenges;

namespace AdventOfCode2026.Tests.Ai;

public class AiDay12Tests
{
    private const string Example = """
        Room "T":

        92tt9
        2929t
        TTt2T
        ttt29
        99t9t

        ##.##
        ##..#
        ..#..
        #...#
        ##.##


        Room "t":

        t9tt9
        9t2tt
        t9t9t
        tt22t
        9tt29

        ##.##
        ##..#
        ..#..
        #..##
        ##.##


        Room "9":

        92229
        ttt9t
        t2ttt
        t9t29
        9tt9t

        ##.##
        ###.#
        ..#..
        #.###
        ##.##


        Room "2":

        92299
        222t2
        222t2
        9t222
        29229

        ##.##
        #..##
        ..#..
        ##..#
        ##.##
        """;

    private static readonly AiDay12 Puzzle = new();

    [Fact]
    public void PartOne_Example_ReturnsFewestSteps()
    {
        Assert.Equal("19472200", Puzzle.SolvePartOne(Example));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void CountSteps_Example_MatchesWalkingTheDrawnMap(int expansions)
    {
        Assert.Equal(WalkDrawnMap(Example, expansions), AiDay12.CountSteps(Example, expansions));
    }

    [Fact]
    public void CountSteps_SeveralDoorsPerSide_MatchesWalkingTheDrawnMap()
    {
        const string openRooms = """
            Room "T":

            TaT
            aTT
            TTa

            #.#
            ...
            #.#


            Room "a":

            aTa
            TaT
            aTT

            #.#
            .##
            #.#
            """;

        Assert.Equal(WalkDrawnMap(openRooms, 2), AiDay12.CountSteps(openRooms, 2));
    }

    [Fact]
    public void CountSteps_BlockedWorkshop_Throws()
    {
        const string blocked = "Room \"T\":\n\nTTT\nTTT\nTTT\n\n#.#\n.#.\n#.#\n";

        Assert.Throws<InvalidOperationException>(() => AiDay12.CountSteps(blocked, 0));
    }

    [Fact]
    public async Task PartOne_PuzzleInput_ReturnsKnownAnswer()
    {
        var input = await new ChallengeStore().ReadInputAsync(12);

        Assert.Equal("908905322234438", Puzzle.SolvePartOne(input!));
    }

    private static long WalkDrawnMap(string input, int expansions)
    {
        var blocks = input.ReplaceLineEndings("\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Chunk(3)
            .ToList();
        var recursive = blocks.ToDictionary(room => room[0][6], room => room[1].Split('\n'));
        var mundane = blocks.ToDictionary(room => room[0][6], room => room[2].Split('\n'));

        var map = recursive['T'];
        for (var expansion = 0; expansion < expansions; expansion++) map = Replace(map, recursive);
        map = Replace(map, mundane);

        var starts = Enumerable.Range(0, map.Length).Where(row => map[row][0] == '.').Select(row => (Row: row, Column: 0)).ToList();
        var seen = starts.ToHashSet();
        var queue = new Queue<((int Row, int Column) Tile, long Steps)>(starts.Select(start => (start, 0L)));

        while (queue.TryDequeue(out var current))
        {
            var ((row, column), steps) = current;
            if (column == map.Length - 1) return steps;

            foreach (var next in new (int Row, int Column)[] { (row - 1, column), (row + 1, column), (row, column - 1), (row, column + 1) })
            {
                if (next.Row < 0 || next.Row == map.Length || next.Column < 0 || map[next.Row][next.Column] != '.') continue;
                if (seen.Add(next)) queue.Enqueue((next, steps + 1));
            }
        }

        throw new InvalidOperationException("The drawn map has no way through.");
    }

    private static string[] Replace(string[] map, Dictionary<char, string[]> diagrams) =>
        [.. from line in map
            from row in Enumerable.Range(0, diagrams['T'].Length)
            select string.Concat(line.Select(name => diagrams[name][row]))];
}
