using AdventOfCode.Days.Day02;

namespace AdventOfCode.Tests.Days.Day02;

public class SolverTests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void MatchesPartOneExamples(string program, long expected)
    {
        Assert.Equal(expected, Solver.Solve(program).Part1);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void MatchesPartTwoExamples(string program, long expected)
    {
        var solution = Solver.Solve(program);
        Assert.Equal(expected, solution.Part2);
        Assert.Equal(program.Order(), solution.LongestProgram.Order());
    }

    [Theory]
    [InlineData("r", 6, 6)]
    [InlineData("rrr", 18, 18)]
    [InlineData("o", 1, 1)]
    [InlineData("v", 5, 5)]
    [InlineData("vo", 7, 7)]
    [InlineData("obbvb", 16, 25)]
    public void MovesStrictlyForwardFromRed(string program, long distance, long maximum)
    {
        var solution = Solver.Solve(program);
        Assert.Equal(distance, solution.Part1);
        Assert.Equal(maximum, solution.Part2);
    }

    [Fact]
    public void ProcessesTheEntireProgramAcrossManyCycles()
    {
        var program = string.Concat(Enumerable.Repeat("roygbv", 10_000));
        var solution = Solver.Solve(program);
        Assert.Equal(60_005, solution.Part1);
        Assert.Equal(359_995, solution.Part2);
    }

    [Fact]
    public void AcceptsWhitespaceFromPastedInput()
    {
        var solution = Solver.Solve("  ob\r\nbv\tb\n");
        Assert.Equal("obbvb", solution.Program);
        Assert.Equal("vbbbo", solution.LongestProgram);
        Assert.Equal(16, solution.Part1);
        Assert.Equal(25, solution.Part2);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n")]
    public void RejectsEmptyPrograms(string program)
    {
        Assert.Throws<InvalidDataException>(() => Solver.Solve(program));
    }

    [Fact]
    public void ReportsTheOriginalPositionOfAnInvalidCharacter()
    {
        var error = Assert.Throws<InvalidDataException>(() => Solver.Solve("rv\n?o"));
        Assert.Contains("character 4", error.Message);
    }
}
