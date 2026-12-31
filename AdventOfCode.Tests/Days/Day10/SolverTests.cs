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
        Assert.Equal("18446744073709551616", Solver.SolveBroadcast(input).Part2.ToString());
    }

    [Theory]
    [InlineData("@@SS", 2)] // The following robot can move into a tile vacated on the same instruction.
    [InlineData("@\n@\nS\nS", 2)]
    [InlineData("@S#@..S", 3)] // A robot can wait in its shelter when the broadcast is blocked.
    [InlineData("S@...S", 1)] // Extra shelters do not have to be filled.
    public void FindsMinimumBroadcastInstructions(string map, int instructions)
    {
        Assert.Equal(instructions, Assert.Single(Solver.SolveBroadcast(map).Minimums));
    }

    [Theory]
    [InlineData("@S#S@")] // The two corridors need opposing moves.
    [InlineData("S@@S")] // A broadcast cannot pull the two robots apart.
    public void RejectsImpossibleBroadcasts(string map)
    {
        Assert.Equal(2, Solver.Solve(map).Part1);
        Assert.Contains("Region 1", Assert.Throws<InvalidDataException>(() => Solver.SolveBroadcast(map)).Message);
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
        Assert.Throws<InvalidDataException>(() => Solver.SolveBroadcast(input));
    }
}
