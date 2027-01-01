using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode.Days.Day11;

public static partial class Solver
{
    private const int ItemNumber = 2026;

    public static BigInteger Solve(string input) => Run(Parse(input));

    public static (BigInteger Part1, BigInteger Part2) SolveBoth(string input)
    {
        var program = Parse(input);
        return (Run(program), CountLocations(program));
    }

    private static BigInteger Run(List<Operation> program)
    {
        BigInteger accumulator = ItemNumber;
        foreach (var operation in program)
        {
            var runs = operation.Comparison switch
            {
                '<' => accumulator < operation.Threshold,
                '>' => accumulator > operation.Threshold,
                _ => true
            };
            if (runs)
                accumulator = operation.IsAddition ? accumulator + operation.Operand : operation.Operand - accumulator;
        }

        return accumulator;
    }

    private static BigInteger CountLocations(List<Operation> program)
    {
        // Initially each accumulator value represents exactly one location ID.
        var multiplicities = new Multiplicities(BigInteger.One);
        foreach (var operation in program)
        {
            var next = new Multiplicities(BigInteger.Zero);
            foreach (var interval in multiplicities.Intervals())
            {
                switch (operation.Comparison)
                {
                    case '<':
                        RouteAt(operation.Threshold, runLeft: true, interval);
                        break;
                    case '>':
                        RouteAt(operation.Threshold + 1, runLeft: false, interval);
                        break;
                    default:
                        next.Add(interval.Apply(operation));
                        break;
                }
            }
            multiplicities = next;

            void RouteAt(BigInteger cut, bool runLeft, Interval interval)
            {
                if (interval.Start is null || interval.Start < cut)
                {
                    var left = interval.End is null || interval.End > cut
                        ? interval with { End = cut }
                        : interval;
                    next.Add(runLeft ? left.Apply(operation) : left);
                }
                if (interval.End is null || interval.End > cut)
                {
                    var right = interval.Start is null || interval.Start < cut
                        ? interval with { Start = cut }
                        : interval;
                    next.Add(runLeft ? right : right.Apply(operation));
                }
            }
        }

        return multiplicities.At(ItemNumber);
    }

    // Store only the points where the number of locations represented by a value changes.
    private sealed class Multiplicities(BigInteger initialCount)
    {
        private readonly SortedDictionary<BigInteger, BigInteger> changes = [];
        private BigInteger initialCount = initialCount;

        public IEnumerable<Interval> Intervals()
        {
            BigInteger? start = null;
            var count = initialCount;
            foreach (var (end, change) in changes)
            {
                if (!count.IsZero)
                    yield return new Interval(start, end, count);
                start = end;
                count += change;
            }
            if (!count.IsZero)
                yield return new Interval(start, null, count);
        }

        public void Add(Interval interval)
        {
            if (interval.Start is { } start)
                AddChange(start, interval.Count);
            else
                initialCount += interval.Count;
            if (interval.End is { } end)
                AddChange(end, -interval.Count);
        }

        public BigInteger At(BigInteger value)
        {
            var count = initialCount;
            foreach (var (boundary, change) in changes)
            {
                if (boundary > value)
                    break;
                count += change;
            }
            return count;
        }

        private void AddChange(BigInteger boundary, BigInteger change)
        {
            var total = changes.GetValueOrDefault(boundary) + change;
            if (total.IsZero)
                changes.Remove(boundary);
            else
                changes[boundary] = total;
        }
    }

    // Half-open integer interval; a null endpoint is unbounded.
    private readonly record struct Interval(BigInteger? Start, BigInteger? End, BigInteger Count)
    {
        public Interval Apply(Operation operation) => operation.IsAddition
            ? new Interval(Start + operation.Operand, End + operation.Operand, Count)
            // Reflection swaps the endpoints; the +1 preserves the exclusive upper bound.
            : new Interval(operation.Operand - End + 1, operation.Operand - Start + 1, Count);
    }

    private readonly record struct Operation(bool IsAddition, BigInteger Operand, char Comparison, BigInteger Threshold);

    private static List<Operation> Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new InvalidDataException("Enter at least one instruction.");

        var program = new List<Operation>();
        using var reader = new StringReader(input);
        for (var lineNumber = 1; reader.ReadLine() is { } line; lineNumber++)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var instruction = Instruction().Match(line);
            if (!instruction.Success)
                throw new InvalidDataException($"Line {lineNumber}: Invalid instruction.");

            var comparison = instruction.Groups["comparison"];
            var addition = instruction.Groups["add"];
            program.Add(new Operation(
                addition.Success,
                ReadNumber(addition.Success ? addition : instruction.Groups["subtract"]),
                comparison.Success ? comparison.ValueSpan[0] : '\0',
                comparison.Success ? ReadNumber(instruction.Groups["threshold"]) : BigInteger.Zero));
        }

        return program;
    }

    private static BigInteger ReadNumber(Group group) =>
        BigInteger.Parse(group.ValueSpan, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

    [GeneratedRegex(@"\A\s*acc\s*=\s*(?:acc\s*\+\s*(?<add>[+-]?[0-9]+)|(?<subtract>[+-]?[0-9]+)\s*-\s*acc)(?:\s+if\s+acc\s*(?<comparison>[<>])\s*(?<threshold>[+-]?[0-9]+))?\s*\z")]
    private static partial Regex Instruction();
}
