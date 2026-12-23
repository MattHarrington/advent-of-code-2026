using AdventOfCode.Days.Day01;

namespace AdventOfCode.Tests.Days.Day01;

public class SolverTests
{
    [Fact]
    public void RanksByFrequencyAndMultipliesIds()
    {
        var result = Solver.Solve("3\n3\n5\n2\n7\n2\n3\n5\n11\n13\n");

        Assert.Equal(6, result.UniqueIds);
        Assert.Equal(30, result.Part1.Product);
        Assert.Equal(1001, result.Part2.Product);
        Assert.Equal([3, 2, 2], result.Part1.Factors.Select(pair => pair.Value));
    }

    [Fact]
    public void TiesKeepFirstAppearanceOrderAtBothCutoffs()
    {
        var result = Solver.Solve("5\n2\n3\n7");

        Assert.Equal([5L, 2L, 3L], result.Part1.Factors.Select(pair => pair.Key));
        Assert.Equal([2L, 3L, 7L], result.Part2.Factors.Select(pair => pair.Key));
    }

    [Fact]
    public void ThreeDistinctIdsAreUsedForBothParts()
    {
        var result = Solver.Solve("-1\r\n9\r\n2\r\n");
        Assert.Equal(-18, result.Part1.Product);
        Assert.Equal(-18, result.Part2.Product);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1\n2\n2")]
    public void RequiresThreeDistinctIds(string input)
    {
        var error = Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
        Assert.Contains("three distinct IDs", error.Message);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("9223372036854775808")]
    public void ReportsLineNumberForInvalidIds(string invalid)
    {
        var error = Assert.Throws<InvalidDataException>(() => Solver.Solve($"3\n{invalid}\n9"));
        Assert.Contains("Line 2", error.Message);
    }

    [Fact]
    public void RejectsProductsOutsideTheLongRange()
    {
        Assert.Throws<OverflowException>(() => Solver.Solve("9223372036854775807\n2\n3"));
    }
}
