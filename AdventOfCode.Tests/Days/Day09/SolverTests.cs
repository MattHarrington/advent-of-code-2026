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
        Assert.Equal(662985, solution.Part2);
        Assert.Equal("""
            F-7#F7
            L7|FJ|
            FJLJFJ
            L7F7L7
            FJ|L7|
            L-J#LJ
            """.ReplaceLineEndings("\n"), solution.CompletedBoard);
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
        Assert.Equal(2663193, solution.Part2);
        Assert.Equal("""
            F7F-7F7F-7
            |||FJ||L7|
            ||||FJL-J|
            |LJLJF---J
            L--7#L---7
            F--JF-7F7|
            |F7#L7||||
            |||F7|LJLJ
            |||||L---7
            LJLJL----J
            """.ReplaceLineEndings("\n"), solution.CompletedBoard);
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

    [Fact]
    public void ReconsidersAnExitThatWouldStrandOtherTraces()
    {
        var solution = Solver.Solve(".....\n.....\n.F...\n.....");
        Assert.Equal("F7F-7\n|LJFJ\n|F7L7\nLJL-J", solution.CompletedBoard);
    }

    [Fact]
    public void ACompleteLoopNeedsNoFurtherRepairs()
    {
        var solution = Solver.Solve("F-7\n|#|\nL-J");
        Assert.Equal(50104, solution.Part2);
        Assert.Equal(solution.Board, solution.CompletedBoard);
    }

    [Theory]
    [InlineData("F7F7\nLJLJ")]
    [InlineData(".....\n.....\n.....\n.....\n.....")]
    [InlineData("##")]
    public void PreservesPartOneWhenASingleCircuitIsImpossible(string input)
    {
        var solution = Solver.Solve(input);
        Assert.Null(solution.Part2);
        Assert.Null(solution.CompletedBoard);
    }

    [Theory]
    [InlineData("")]
    [InlineData("...\n..")]
    [InlineData("..X")]
    [InlineData("#.")]
    [InlineData("...\n...\n...")]
    [InlineData("FJ\nLJ")]
    public void RejectsInvalidBoards(string input) =>
        Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
}
