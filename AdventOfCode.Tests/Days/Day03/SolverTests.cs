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
    public void MatchesPartOneExamples(string map, long expected)
    {
        Assert.Equal(expected, Solver.Solve(map).Part1);
    }

    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", 1)]
    [InlineData(".#...\n....#\n.....\n#....\n...#.", 1)]
    [InlineData("..#..\n.....\n#...#\n.....\n..#..", 1)]
    [InlineData("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 1)]
    [InlineData("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)]
    [InlineData("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", 6)]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 5)]
    [InlineData("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)]
    public void MatchesPartTwoExamples(string map, long expected)
    {
        Assert.Equal(expected, Solver.Solve(map).Part2);
    }

    [Theory]
    [InlineData("....\n....")]
    [InlineData("####")]
    [InlineData("#\n#\n#")]
    [InlineData("##\n#.")]
    [InlineData("#.#\n#.#")]
    public void RejectsIncompleteSquaresAndNonSquareRectangles(string map)
    {
        var solution = Solver.Solve(map);
        Assert.Equal(0, solution.Part1);
        Assert.Equal(0, solution.Part2);
        Assert.Empty(solution.SquaresBySide);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(63)]
    [InlineData(64)]
    [InlineData(65)]
    public void CountsADiamondOnceAtTheRightEdge(int padding)
    {
        var ground = new string('.', padding);
        var solution = Solver.Solve($"{ground}.#.\n{ground}#.#\n{ground}.#.");

        Assert.Empty(solution.SquaresBySide);
        Assert.Equal(0, solution.Part1);
        Assert.Equal(1, solution.RotatedSquares);
        Assert.Equal(1, solution.Part2);
    }

    [Fact]
    public void GroupsOverlappingSquaresBySideOnARectangularMap()
    {
        var solution = Solver.Solve("####\r\n####\r\n####\r\n");

        Assert.Equal(8, solution.Part1);
        Assert.Equal(10, solution.Part2);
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

        // A full box of span s contains s orientations touching all four edges.
        Assert.Equal(Enumerable.Range(1, 65).Sum(s => (long)s * (72 - s) * (66 - s)), solution.Part2);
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
