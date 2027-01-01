using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode.Days.Day11;

public static partial class Solver
{
    public static BigInteger Solve(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new InvalidDataException("Enter at least one instruction.");

        BigInteger accumulator = 2026;
        using var reader = new StringReader(input);
        for (var lineNumber = 1; reader.ReadLine() is { } line; lineNumber++)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var instruction = Instruction().Match(line);
            if (!instruction.Success)
                throw new InvalidDataException($"Line {lineNumber}: Invalid instruction.");

            var comparison = instruction.Groups["comparison"];
            if (comparison.Success)
            {
                var threshold = ReadNumber(instruction.Groups["threshold"]);
                var shouldRun = comparison.ValueSpan[0] == '<'
                    ? accumulator < threshold
                    : accumulator > threshold;
                if (!shouldRun)
                    continue;
            }

            var addition = instruction.Groups["add"];
            accumulator = addition.Success
                ? accumulator + ReadNumber(addition)
                : ReadNumber(instruction.Groups["subtract"]) - accumulator;
        }

        return accumulator;
    }

    private static BigInteger ReadNumber(Group group) =>
        BigInteger.Parse(group.ValueSpan, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

    [GeneratedRegex(@"\A\s*acc\s*=\s*(?:acc\s*\+\s*(?<add>[+-]?[0-9]+)|(?<subtract>[+-]?[0-9]+)\s*-\s*acc)(?:\s+if\s+acc\s*(?<comparison>[<>])\s*(?<threshold>[+-]?[0-9]+))?\s*\z")]
    private static partial Regex Instruction();
}
