using AdventOfCode.Days.Day11;

namespace AdventOfCode.Tests.Days.Day11;

public class SolverTests
{
    [Theory]
    [InlineData("acc = acc + -3\nacc = 93 - acc", -1930)]
    [InlineData("acc = acc + 10 if acc < 2027\r\nacc = 5000 - acc if acc > 2035", 2964)]
    [InlineData("acc = acc + 1 if acc < 2026\nacc = 0 - acc if acc > 2026", 2026)]
    [InlineData("acc = -1 - acc\nacc = acc + 3 if acc < -2", -2024)]
    public void RunsInstructionsAgainstTheCurrentAccumulator(string program, int expected)
    {
        Assert.Equal(expected, Solver.Solve(program));
    }

    [Fact]
    public void HandlesValuesBeyondLongRange()
    {
        Assert.Equal("9223372036854775808", Solver.Solve("acc = acc + 9223372036854773782").ToString());
    }

    [Theory]
    [InlineData("acc = acc - 1")]
    [InlineData("acc = acc + 1 if acc <= 2026")]
    [InlineData("acc = acc + 1 if acc > 2026 extra")]
    public void ReportsTheMalformedInstructionLine(string instruction)
    {
        var error = Assert.Throws<InvalidDataException>(() => Solver.Solve($"acc = acc + 1\n\n{instruction}"));
        Assert.Contains("Line 3", error.Message);
    }
}
