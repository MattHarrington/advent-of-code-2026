using AdventOfCode.Days.Day06;

namespace AdventOfCode.Tests.Days.Day06;

public class SolverTests
{
    private const string Example = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

    [Fact]
    public void FindsTheCenterAndPlacesLightSevenInTheExample()
    {
        var solution = Solver.Solve(Example);

        Assert.Equal(6, solution.Part1);
        Assert.Equal(7, solution.Alignment.TargetId);
        Assert.Equal(new Coordinates(12, 22), solution.Part2);
        Assert.Null(solution.Part2Error);
        Assert.Equal(3, solution.Side);
        Assert.Equal([4L, 1, 3, 9, 6, 8, 2, 5, 7], solution.Grid.Cast<long>());
    }

    [Fact]
    public void IgnoresRepeatedWiresInEitherDirectionAndExtraWhitespace()
    {
        var solution = Solver.Solve("  8 - 7, 7, 6 \r\n\r\n" + Example + "\r\n 5-6\r\n");
        Assert.Equal(6, solution.Part1);
        Assert.Equal(new Coordinates(12, 22), solution.Part2);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(11)]
    [InlineData(101)]
    public void FindsTheCenterWithShuffledIdsAndWires(int side)
    {
        var ids = Enumerable.Range(0, side * side).Select(i => 10_000_000_000L + i * 17L).ToArray();
        new Random(side).Shuffle(ids);

        var solution = Solver.Solve(TestManual.FromGrid(ids, side));
        Assert.Equal(side, solution.Side);
        Assert.Equal(ids[ids.Length / 2], solution.Part1);
        Assert.Null(solution.Part2);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    [InlineData(3, 0)]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(0, 3)]
    public void LocatesLight2026FromEveryOrientation(int firstCorner, int secondCorner)
    {
        var solution = Solver.Solve(TestManual.Puzzle(firstCorner, secondCorner));

        Assert.Equal(2026, solution.Alignment.TargetId);
        Assert.Equal(new Coordinates(32, 42), solution.Part2);
        Assert.Equal(2026, solution.Grid[42 - 28, 32 - 26]);
        Assert.Equal(1, solution.Grid[30 - 28, 47 - 26]);
        Assert.Equal(2, solution.Grid[59 - 28, 29 - 26]);
        Assert.Equal(3, solution.Grid[35 - 28, 56 - 26]);
        Assert.Null(solution.Part2Error);
    }

    [Fact]
    public void RejectsAnOrientationThatOnlyMatchesTwoLightsButKeepsTheCenter()
    {
        var solution = Solver.Solve(TestManual.Puzzle(0, 1, moveThirdLight: true));

        Assert.Equal(10_544, solution.Part1);
        Assert.Null(solution.Part2);
        Assert.Contains("cannot all be placed", solution.Part2Error);
    }

    [Fact]
    public void AcceptsZeroAsAnIdEvenWhenItOnlyAppearsAsANeighbor()
    {
        var solution = Solver.Solve("1-2,4\n2-3,0\n3-6\n4-0,7\n6-0,9\n7-8\n8-0,9");
        Assert.Equal(0, solution.Part1);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \n")]
    [InlineData("1-2\n2-3")]
    [InlineData("1-2,3\n4-2,3")]
    [InlineData("1-2,3,4,5,6")]
    [InlineData("1-2,3,4,5\n6-1")]
    [InlineData("1-2,4\n2-3,5\n3-6\n4-5,7\n6-5,9\n7-8\n8-9")]
    [InlineData("1-2,4\n3-2,4\n5-6,7,8,9\n6-7,8,9\n7-8,9\n8-9")]
    [InlineData("1-2,4\n2-3,8\n3-6\n4-5,7\n5-6,7,8\n6-9\n8-9")]
    public void RejectsManualsWithoutACompleteOddSquare(string input)
    {
        Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("1-")]
    [InlineData("1-2,")]
    [InlineData("1-2-3")]
    [InlineData("1-1")]
    [InlineData("a-2")]
    [InlineData("2-b")]
    public void ReportsTheLineOfABadConnection(string line)
    {
        var error = Assert.Throws<InvalidDataException>(() => Solver.Solve($"1-2\r\n\r\n{line}"));
        Assert.Contains("Line 3", error.Message);
    }
}
