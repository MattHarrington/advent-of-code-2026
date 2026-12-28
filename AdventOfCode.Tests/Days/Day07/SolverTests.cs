using AdventOfCode.Days.Day07;

namespace AdventOfCode.Tests.Days.Day07;

public class SolverTests
{
    [Fact]
    public void ResolvesOnlyTheLocationsNeededForTheShovel()
    {
        const string input = """
            SHOVEL is between LEFT and RIGHT
            LOST is +0,-0 from MISSING
            LEFT is -11,+7 from CAMP
            RIGHT is +3,-9 from CAMP
            EAST is between WEST and CAMP
            CAMP is at 10,20
            WEST is -1,+0 from EAST
            """;

        var result = Solver.Solve(input);

        Assert.Equal(new Coordinates(6, 19), result.Part1);
        Assert.Equal(7, result.InstructionCount);
        Assert.Equal(["CAMP", "LEFT", "RIGHT", "SHOVEL"], result.Locations.Keys);
        Assert.Equal(new Coordinates(-1, 27), result.Locations["LEFT"]);
        Assert.Equal(new Coordinates(13, 11), result.Locations["RIGHT"]);
    }

    [Fact]
    public void CountsEveryInstructionButIgnoresRepeatedDefinitionsOutsideTheShovelPath()
    {
        const string input = """
            SPARE is between CAMP and NORTH
            SHOVEL is +2,-1 from CAMP

            SPARE is between CAMP and SOUTH
            CAMP is at 10,20
            SPARE is at 0,0
            """;

        var result = Solver.Solve(input);

        Assert.Equal(new Coordinates(12, 19), result.Part1);
        Assert.Equal(5, result.InstructionCount);
        Assert.Equal(["CAMP", "SHOVEL"], result.Locations.Keys);
    }

    [Fact]
    public void PreservesFractionalMidpointsUntilTheFinalAnswer()
    {
        const string input = """
            A is at -1,0
            B is at 0,3
            C is between A and B
            D is +3,-1 from C
            SHOVEL is between C and D
            """;

        var result = Solver.Solve(input);

        Assert.Equal("-0.5,1.5", result.Locations["C"].ToString());
        Assert.Equal("1,1", result.Part1.ToString());
    }

    [Theory]
    [InlineData("SHOVEL is at -10,20", "-10,20")]
    [InlineData("  BASE\tis at 42,-30 \r\n\r\n SHOVEL   is +0,-0 from BASE\r\n", "42,-30")]
    [InlineData("SHOVEL is between A and A\nA is at 9223372036854775807,2", "9223372036854775807,2")]
    [InlineData("A is at 1,0\nSHOVEL is between A and B\nB is at 0,-1", "0.5,-0.5")]
    public void ReturnsTheCoordinatesAsASinglePair(string input, string expected) =>
        Assert.Equal(expected, Solver.Solve(input).Part1.ToString());

    [Fact]
    public void LongChainsDoNotRequireRecursiveCalls()
    {
        var input = new System.Text.StringBuilder("SHOVEL is +1,+0 from AAA\n");
        var previous = "AAA";
        for (var i = 1; i < 10_000; i++)
        {
            var next = $"{(char)('A' + i / 676)}{(char)('A' + i / 26 % 26)}{(char)('A' + i % 26)}";
            input.AppendLine($"{previous} is +1,+0 from {next}");
            previous = next;
        }
        input.AppendLine($"{previous} is at 0,0");

        Assert.Equal(new Coordinates(10_000, 0), Solver.Solve(input.ToString()).Part1);
    }

    [Theory]
    [InlineData("X is at 45,-9", "45,-9")]
    [InlineData("BASE is at 12,8\nBASE is +7,-3 from X", "5,11")]
    [InlineData("X is between A and B\nA is at 7,2\nB is at 0,1", "3.5,1.5")]
    [InlineData("A is between X and B\nB is at 20,4\nA is at 5,6", "-10,8")]
    [InlineData("B is at 20,4\nA is between B and X\nA is at 5,6", "-10,8")]
    [InlineData("A is between X and X\nA is at 1,2", "1,2")]
    [InlineData("X is between X and Z\nZ is at -1,2", "-1,2")]
    [InlineData("X is at 3,2\nX is at 3,2\nZ is at 3,2\nZ is at 1,0", "3,2")]
    public void FindsXOnEitherSideOfAnInstruction(string input, string expected)
    {
        var result = Solver.Solve("SHOVEL is at 0,0\n" + input);

        Assert.Equal(expected, result.Part2.ToString());
        Assert.Null(result.Part2Error);
    }

    [Fact]
    public void CombinesEquationsEvenWhenNoKnownPointCanBePropagated()
    {
        string[] lines =
        [
            "M is between X and END",
            "M is -3,+7 from X",
            "END is at 4,30",
            "SHOVEL is at 10,20"
        ];

        foreach (var order in new[] { lines, lines.Reverse().ToArray() })
        {
            var result = Solver.Solve(string.Join('\n', order));
            Assert.Equal(new Coordinates(10, 20), result.Part1);
            Assert.Equal(new Coordinates(10, 16), result.Part2);
        }
    }

    [Fact]
    public void RepeatedDoublingCannotOverflowTheAnswerCard()
    {
        var input = new System.Text.StringBuilder("SHOVEL is at 0,0\nA is at 1,0\n");
        var name = "A";
        for (var i = 0; i < 100; i++)
        {
            var next = name + "A";
            input.AppendLine($"{name} is between SHOVEL and {next}");
            name = next;
        }
        input.AppendLine($"X is +0,+0 from {name}");

        var result = Solver.Solve(input.ToString());

        Assert.Equal(new Coordinates(0, 0), result.Part1);
        Assert.Null(result.Part2);
        Assert.Contains("decimal range", result.Part2Error);
    }

    [Fact]
    public void FreeLocationsCanCancelOutOfTheAnswer()
    {
        const string input = """
            X is between LEFT and RIGHT
            CENTER is between LEFT and RIGHT
            CENTER is at 42,-7
            """;

        var result = Solver.Solve(input);

        Assert.Equal(new Coordinates(42, -7), result.Part2);
        Assert.Null(result.Part1);
        Assert.Contains("SHOVEL", result.Part1Error);
    }

    [Theory]
    [InlineData("EXTRA is at 1,2", "mentions X")]
    [InlineData("X is +3,+4 from A\nA is -3,-4 from X", "more than one")]
    [InlineData("A is between X and B\nA is at 2,3", "more than one")]
    [InlineData("X is at 2,3\nX is at 2,4", "contradict")]
    [InlineData("X is at 1,2\nB is +1,+0 from X\nB is at 1,2", "contradict")]
    public void PreservesTheShovelWhenXCannotBeDetermined(string input, string message)
    {
        var result = Solver.Solve("SHOVEL is at 10,20\n" + input);

        Assert.Equal(new Coordinates(10, 20), result.Part1);
        Assert.Null(result.Part2);
        Assert.Contains(message, result.Part2Error);
    }

    [Theory]
    [InlineData("", "SHOVEL")]
    [InlineData("Y is at 0,1", "SHOVEL")]
    [InlineData("SHOVEL is between A and B\nA is at 0,0", "B")]
    [InlineData("SHOVEL is -1,+1 from SHOVEL", "cycle")]
    [InlineData("SHOVEL is between A and B\nA is at 1,2\nB is +0,+1 from SHOVEL", "cycle")]
    [InlineData("SHOVEL is at 1,2\nSHOVEL is at 3,4", "Line 2")]
    [InlineData("A is at 0,0\nSHOVEL is +1,+2 from A\n\nA is at 2,2\nA is at 3,3", "Line 4 defines A")]
    [InlineData("\nshovel is at 10,12", "Line 2")]
    [InlineData("SHOVEL is at 1,2,3", "Line 1")]
    [InlineData("SHOVEL is --4,+2 from A", "Line 1")]
    [InlineData("SHOVEL is between A or B", "Line 1")]
    [InlineData("SHOVEL is between A and b", "Line 1")]
    public void ReportsInvalidInstructions(string input, string message) =>
        Assert.Contains(message, Assert.Throws<InvalidDataException>(() => Solver.Solve(input)).Message);
}
