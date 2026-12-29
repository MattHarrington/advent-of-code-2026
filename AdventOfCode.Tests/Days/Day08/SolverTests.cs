using AdventOfCode.Days.Day08;

namespace AdventOfCode.Tests.Days.Day08;

public class SolverTests
{
    [Fact]
    public void FindsBothExamplePasswordsFromTheOriginalStart()
    {
        var result = Solver.Solve("""
            Seed: abcde
            Password start: 60
            Password length: 8
            """);

        Assert.Equal("dceacbed", result.Part1);
        Assert.Equal([60L, 10, 4], result.FirstLetterPath);
        Assert.Equal("edebcaac", result.Part2);
        Assert.Equal([100_000_000_000_060L, 26_534_397, 12_148, 259, 45, 14, 5], result.Part2FirstLetterPath);
    }

    [Fact]
    public void ChecksTheLastShiftedLetterForOverflow()
    {
        const long start = long.MaxValue - 100_000_000_000_000 - 1;
        var input = $"Seed: abcde\nPassword start: {start}\nPassword length: ";

        Assert.Equal("ac", Solver.Solve(input + "2").Part2);
        var result = Solver.Solve(input + "3");
        Assert.Null(result.Part2);
        Assert.Contains("range", result.Part2Error);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("abcde")]
    [InlineData("WordPass")]
    public void MatchesDirectExtensionAcrossStepBoundaries(string seed)
    {
        var extended = seed;
        for (var step = 1; step <= 100; step++)
            extended += new string(extended.Substring(step - 1, step).Reverse().ToArray());

        var result = Solver.Solve($"Seed: {seed}\nPassword start: 1\nPassword length: {extended.Length}");

        Assert.Equal(extended, result.Part1);
    }

    [Fact]
    public void FindsBothSidesOfAStepBoundaryBeyondDoublePrecision()
    {
        const long step = 4_000_000_000;
        const long end = 5 + (step / 2) * (step + 1);
        var last = Solver.Solve($"Seed: abcde\nPassword start: {end}\nPassword length: 1");
        var next = Solver.Solve($"Seed: abcde\nPassword start: {end + 1}\nPassword length: 1");

        // The last letter of step n comes from n, the first of step n+1 from 2n+1.
        Assert.Equal(step, last.FirstLetterPath[1]);
        Assert.Equal(2 * step + 1, next.FirstLetterPath[1]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Seed: abc\nPassword start: 1")]
    [InlineData("Seed: abc\nPassword start: 1\nPassword length: 3\nExtra")]
    [InlineData("Seed: a1\nPassword start: 1\nPassword length: 3")]
    [InlineData("Seed: a\nPassword start: 1\nPassword length: 3")]
    [InlineData("Seed: abc\nPassword start: 0\nPassword length: 1")]
    [InlineData("Seed: abc\nPassword start: 1\nPassword length: -1")]
    [InlineData("Seed: abc\nPassword start: 9223372036854775807\nPassword length: 2")]
    public void RejectsInvalidInputs(string input)
    {
        Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
    }
}
