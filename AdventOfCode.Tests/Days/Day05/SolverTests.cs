using System.Numerics;
using AdventOfCode.Days.Day05;

namespace AdventOfCode.Tests.Days.Day05;

public class SolverTests
{
    [Fact]
    public void FindsEveryDistinctDisplayInTheExample()
    {
        var solution = Solver.Solve("[9] [*9] [/2] [1->9] [oct] [bksp]");

        Assert.Equal(4268, solution.Part1);
        Assert.Equal(22, solution.Count);
        Assert.Equal([0], solution.ValuesByPress[0]);
        Assert.Equal([9], solution.ValuesByPress[1]);
        Assert.Equal([4, 11, 81, 99], solution.ValuesByPress[2]);
        Assert.Equal([1, 2, 5, 8, 13, 36, 40, 49, 89, 119, 121, 143, 729, 819, 891, 999],
            solution.ValuesByPress[3]);
        Assert.Equal(35_332_647, solution.Part2);
        Assert.Equal(8_040, solution.Part2Values.Count);
    }

    [Fact]
    public void FourDigitLimitAppliesToEveryPressOnlyInPartTwo()
    {
        var solution = Solver.Solve("[4096] [*2]");

        Assert.Contains((BigInteger)16384, solution.ValuesByPress[3]);
        Assert.Equal([0, 4096, 8192], solution.Part2Values.Order());
        Assert.Equal(12_288, solution.Part2);
    }

    [Fact]
    public void CannotBackspaceAnOversizedIntermediateValue()
    {
        var solution = Solver.Solve("[10000] [bksp]");

        Assert.Contains((BigInteger)1000, solution.ValuesByPress[2]);
        Assert.Equal(0, Assert.Single(solution.Part2Values));
    }

    [Fact]
    public void FollowsCyclesBeyondThreePressesWithoutCountingRepeats()
    {
        var solution = Solver.Solve("[0->1] [1->2] [2->3] [3->4] [4->5] [5->0]");

        Assert.Equal(6, solution.Part1);
        Assert.Equal(15, solution.Part2);
        Assert.Equal([0, 1, 2, 3, 4, 5], solution.Part2Values.Order());
    }

    [Fact]
    public void DigitButtonsCanReachTheEntireDisplayRange()
    {
        var solution = Solver.Solve("[0][1][2][3][4][5][6][7][8][9]");

        Assert.Equal(10_000, solution.Part2Values.Count);
        Assert.Contains(9999, solution.Part2Values);
        Assert.Equal(49_995_000, solution.Part2);
    }

    [Theory]
    [InlineData("[123] [*11]", 2, 1353)]
    [InlineData("[118] [/7]", 2, 16)]
    [InlineData("[118] [/7]", 3, 2)]
    [InlineData("[101] [1->8]", 2, 808)]
    [InlineData("[0->8]", 1, 8)]
    [InlineData("[123] [oct]", 2, 173)]
    [InlineData("[123] [oct]", 3, 255)]
    [InlineData("[26] [bksp]", 2, 2)]
    [InlineData("[1212] [12->3]", 2, 33)]
    [InlineData("[13] [1->0]", 2, 3)]
    public void AppliesTheButtonToTheCurrentDisplay(string input, int presses, int expected)
    {
        Assert.Contains((BigInteger)expected, Solver.Solve(input).ValuesByPress[presses]);
    }

    [Fact]
    public void CountsEachNumberOnceAndStopsAfterThreePresses()
    {
        var solution = Solver.Solve(" [1][1]\r\n [*1]\t[bksp] ");

        Assert.Equal(4, solution.Count);
        Assert.Equal(123, solution.Part1);
        Assert.Equal([111], solution.ValuesByPress[3]);
    }

    [Fact]
    public void ZeroIsReachableEvenIfEveryButtonLeavesItUnchanged()
    {
        var solution = Solver.Solve("[0] [*9] [/2] [oct] [bksp] [1->2]");

        Assert.Equal(1, solution.Count);
        Assert.Equal(0, solution.Part1);
        Assert.All(solution.ValuesByPress.Skip(1), values => Assert.Empty(values));
    }

    [Fact]
    public void KeepsAllDigitsBeyondTheRangeOfLong()
    {
        var solution = Solver.Solve("[1234567890]");

        Assert.Equal(BigInteger.Parse("123456789012345678901234567890"), Assert.Single(solution.ValuesByPress[3]));
        Assert.Equal(BigInteger.Parse("123456789024691357803703703670"), solution.Part1);
        Assert.Equal(0, solution.Part2);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n ")]
    [InlineData("[]")]
    [InlineData("[oct")]
    [InlineData("[3] 4")]
    [InlineData("[*]")]
    [InlineData("[/0]")]
    [InlineData("[5->]")]
    [InlineData("[1->2->3]")]
    [InlineData("[extra]")]
    public void RejectsMissingOrInvalidButtons(string input)
    {
        Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
    }
}
