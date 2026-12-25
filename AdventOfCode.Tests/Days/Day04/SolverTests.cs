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
        Assert.Equal(expected, instructions.Length);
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
