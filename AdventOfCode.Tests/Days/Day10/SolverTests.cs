using AdventOfCode.Days.Day10;

namespace AdventOfCode.Tests.Days.Day10;

public class SolverTests
{
    [Theory]
    [InlineData("@#S\n...", 4)]
    [InlineData("@@SS", 4)]
    [InlineData("S..@.S@", 4)] // The first robot must give up its nearest shelter.
    [InlineData("@S#@..S", 4)]
    [InlineData("S@...S", 1)]
    public void FindsMinimumMoves(string map, long moves)
    {
        Assert.Equal(moves, Assert.Single(Solver.Solve(map).Minimums));
    }

    [Fact]
    public void MultipliesBeyondLongRange()
    {
        var input = string.Join("\n\n", Enumerable.Repeat("@.S", 64));
        Assert.Equal("18446744073709551616", Solver.Solve(input).Part1.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("@?S")]
    [InlineData("@.\nS")]
    [InlineData("S")]
    [InlineData("@@S")]
    [InlineData("@@S#S")]
    public void RejectsInvalidOrImpossibleRegions(string input)
    {
        Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
    }
}
