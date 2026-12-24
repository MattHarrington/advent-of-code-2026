using AdventOfCode.Days.Day03;

namespace AdventOfCode.Tests.Days.Day03;

public class SolverTests
{
    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", 1)]
    [InlineData(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [InlineData(".....\n.....\n.##..\n.##..\n.....", 1)]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    [InlineData("#..#\n.##.\n.##.\n#..#", 2)]
    [InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [InlineData("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [InlineData(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [InlineData("#####\n#####\n#####\n#####\n#####", 30)]
    public void MatchesPuzzleExamples(string map, long expected)
    {
        Assert.Equal(expected, Solver.Solve(map).Part1);
    }

    [Theory]
    [InlineData("....\n....")]
    [InlineData("####")]
    [InlineData("#\n#\n#")]
    [InlineData("##\n#.")]
    [InlineData("#.#\n#.#")]
    [InlineData(".#.\n#.#\n.#.")]
    public void RequiresFourCornersOfAGridAlignedSquare(string map)
    {
        var solution = Solver.Solve(map);
        Assert.Equal(0, solution.Part1);
        Assert.Empty(solution.SquaresBySide);
    }

    [Fact]
    public void GroupsOverlappingSquaresBySideOnARectangularMap()
    {
        var solution = Solver.Solve("####\r\n####\r\n####\r\n");

        Assert.Equal(8, solution.Part1);
        Assert.Equal([(1, 6L), (2, 2L)], solution.SquaresBySide);
    }

    [Fact]
    public void CountsAcrossWordBoundariesAndAtTheLastColumn()
    {
        var row = new string('#', 72);
        var solution = Solver.Solve(string.Join('\n', Enumerable.Repeat(row, 66)));

        Assert.Equal(65, solution.SquaresBySide.Count);
        foreach (var (side, count) in solution.SquaresBySide)
            Assert.Equal((72 - side) * (66 - side), count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("\r\n")]
    [InlineData("##\n#")]
    [InlineData(".\n..")]
    [InlineData("##\n\n##")]
    public void RejectsMissingOrUnevenRows(string map)
    {
        Assert.Throws<InvalidDataException>(() => Solver.Solve(map));
    }

    [Fact]
    public void ReportsTheLocationOfInvalidTerrain()
    {
        var error = Assert.Throws<InvalidDataException>(() => Solver.Solve("#..\n.#?"));
        Assert.Contains("row 2, column 3", error.Message);
    }
}
