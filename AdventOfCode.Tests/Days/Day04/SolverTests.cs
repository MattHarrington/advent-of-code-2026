using AdventOfCode.Days.Day04;

namespace AdventOfCode.Tests.Days.Day04;

public class SolverTests
{
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void ShortestPatternReprintsAllKnownColors(string barcode, int expected)
    {
        var solution = Solver.Solve(barcode);
        var instructions = Assert.Single(solution.Barcodes).Instructions;

        Assert.Equal(expected, solution.Part1);
        Assert.Equal(solution.Part1, solution.Part2);
        Assert.Equal(expected, instructions.Length);
        AssertReprints(barcode, instructions);
    }

    private static void AssertReprints(string barcode, string instructions)
    {
        Assert.All(instructions, color => Assert.Contains(color, "roygbv"));
        for (var i = 0; i < barcode.Length; i++)
        {
            if (barcode[i] != '?')
                Assert.Equal(barcode[i], instructions[i % instructions.Length]);
        }
    }

    [Fact]
    public void SumsTheSixExampleBarcodes()
    {
        var solution = Solver.Solve("rgbrgbrgbr\r\n?rv\r\no??v???y\r\n??bg?v??\r\n??b?????\r\n???\r\n");
        Assert.Equal(16, solution.Part1);
        Assert.Equal(29, solution.Part2);
    }

    [Fact]
    public void ReprintsThePartTwoExampleWithOnePattern()
    {
        const string input = """
            rro??
            ?g
            ?g???
            ??r?????
            ??g?
            ??
            yy?v?o
            ???v
            b?g??
            ?y??v?or
            ????r?o
            ??
            ?????
            ?r??v?r
            """;
        const string barcode = "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r";
        var solution = Solver.Solve(input);

        Assert.Equal(31, solution.Part1);
        Assert.Equal(16, solution.Part2);
        AssertReprints(barcode, solution.CombinedInstructions);
    }

    [Theory]
    [InlineData("?\r\n?\r\nb\r\n", 3, 1)]
    [InlineData("r\n??\n?b", 3, 3)]
    [InlineData("rgb\rgr", 5, 4)]
    [InlineData("r\noyg\n\nbvroy", 9, 6)]
    [InlineData("???\n???", 2, 1)]
    public void JoinsOriginalLinesWithoutChoosingColorsInAdvance(string input, int separate, int joined)
    {
        var solution = Solver.Solve(input);
        Assert.Equal(separate, solution.Part1);
        Assert.Equal(joined, solution.Part2);
        AssertReprints(input.ReplaceLineEndings(""), solution.CombinedInstructions);
    }

    [Fact]
    public void HandlesALongDocumentEndingWithAPartialRepeat()
    {
        var input = string.Concat(Enumerable.Repeat("r?o\nvb?g\n", 20_000)) + "r?o";
        var solution = Solver.Solve(input);
        Assert.Equal(7, solution.Part2);
        AssertReprints("r?ovb?gr?o", solution.CombinedInstructions);
    }

    [Fact]
    public void LastKnownColorCanRuleOutEveryShorterPattern()
    {
        var solution = Solver.Solve(new string('r', 100_000) + "\nb???");
        Assert.Equal(2, solution.Part1);
        Assert.Equal(100_001, solution.Part2);
        Assert.EndsWith("b", solution.CombinedInstructions);
    }

    [Fact]
    public void UnknownsCannotHideAConflictAcrossSeveralRepeats()
    {
        // Lengths one and two both assign the first and last colors to the same instruction.
        Assert.Equal(3, Solver.Solve("r???b").Part1);
    }

    [Fact]
    public void ChargesForEachBarcodeEvenWhenThePrinterRepeatsTheSamePattern()
    {
        var solution = Solver.Solve("roygbv\n\nroygbv\nroygbvr");
        Assert.Equal(18, solution.Part1);
        Assert.All(solution.Barcodes, row => Assert.Equal("roygbv", row.Instructions));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n\t")]
    public void RejectsMissingBarcodes(string input)
    {
        Assert.Throws<InvalidDataException>(() => Solver.Solve(input));
    }

    [Fact]
    public void ReportsTheInvalidColorInTheOriginalInput()
    {
        var error = Assert.Throws<InvalidDataException>(() => Solver.Solve("rg\r\n\r\n?xv"));
        Assert.Contains("line 3, column 2", error.Message);
    }
}
