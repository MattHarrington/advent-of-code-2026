using AdventOfCode.Days.Day09;

namespace AdventOfCode.Tests.Days.Day09;

public class SolverTests
{
    [Fact]
    public void RepairsPropagateUntilOnlyAmbiguousTilesRemain()
    {
        var solution = Solver.Solve("""
            ...#..
            ......
            F...F.
            L..7..
            ......
            ...#..
            """);

        Assert.Equal(290521, solution.Part1);
        Assert.Equal("""
            F-7#F7
            L.....
            F..JF.
            L..7..
            F.....
            L-J#LJ
            """.ReplaceLineEndings("\n"), solution.Board);
    }

    [Fact]
    public void LargerExampleUsesBothIncomingAndBlockedConnections()
    {
        var solution = Solver.Solve("""
            ..........
            .|.F..|...
            ..|....-..
            ...L.F-..J
            L...#...-.
            .....-...|
            ..7#L..|..
            |.........
            ..||..-.-.
            ..........
            """);

        Assert.Equal(1853455, solution.Part1);
        Assert.Equal("""
            F7F-.....7
            |||F..|L..
            ..||FJL-..
            ...LJF-..J
            L..7#L..-7
            F..JF-.F7|
            |F7#L..|||
            |||F...JLJ
            ||||..---7
            LJLJL----J
            """.ReplaceLineEndings("\n"), solution.Board);
    }

    [Theory]
    [InlineData("F-7\r\n|#|\r\nL-J\r\n", 50104)]
    [InlineData("...\n.#.\n...", 50104)]
    [InlineData("##", 0)]
    public void CountsOriginalAndRepairedTraces(string input, long expected) =>
        Assert.Equal(expected, Solver.Solve(input).Part1);

    [Theory]
    [InlineData("")]
    [InlineData("...\n..")]
    [InlineData("..X")]
    [InlineData("#.")]
    [InlineData("FJ\nLJ")]
    public void RejectsInvalidBoards(string input) =>
        Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
}
