using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode.Days.Day05;

public sealed record Solution(IReadOnlyList<IReadOnlyList<BigInteger>> ValuesByPress, IReadOnlySet<int> Part2Values)
{
    public int Count { get; } = ValuesByPress.Sum(group => group.Count);
    public BigInteger Part1 { get; } = ValuesByPress.SelectMany(group => group)
        .Aggregate(BigInteger.Zero, (sum, value) => sum + value);
    public int Part2 { get; } = Part2Values.Sum();
}

public static class Solver
{
    public const int DisplayValueCount = 10_000;
    private static readonly Regex Button = new(@"\G\[(oct|bksp|[*/]?[0-9]+|[0-9]+->[0-9]+)\]");

    public static Solution Solve(string input)
    {
        var buttons = ReadButtons(input);
        return new Solution(WithinThreePresses(buttons), WithFourDigitLimit(buttons));
    }

    private static List<IReadOnlyList<BigInteger>> WithinThreePresses(List<Func<BigInteger, BigInteger>> buttons)
    {
        var seen = new HashSet<BigInteger> { 0 };
        List<IReadOnlyList<BigInteger>> groups = [[0]];

        // The first visit to a value leaves the most presses available. Reaching
        // it again cannot lead to any new displays within the three-press limit.
        for (var presses = 1; presses <= 3; presses++)
        {
            var next = new List<BigInteger>();
            foreach (var value in groups[^1])
            {
                foreach (var press in buttons)
                {
                    var result = press(value);
                    if (seen.Add(result))
                        next.Add(result);
                }
            }

            next.Sort();
            groups.Add(next);
        }

        return groups;
    }

    private static HashSet<int> WithFourDigitLimit(List<Func<BigInteger, BigInteger>> buttons)
    {
        var seen = new HashSet<int> { 0 };
        var pending = new Queue<int>(seen);
        while (pending.TryDequeue(out var value))
        {
            foreach (var press in buttons)
            {
                var result = press(value);
                // An oversized result leaves the display on the value already being explored.
                if (result >= DisplayValueCount)
                    continue;

                var next = (int)result;
                if (seen.Add(next))
                    pending.Enqueue(next);
            }
        }
        return seen;
    }

    private static List<Func<BigInteger, BigInteger>> ReadButtons(string input)
    {
        var buttons = new List<Func<BigInteger, BigInteger>>();
        for (var i = 0; i < input.Length;)
        {
            if (char.IsWhiteSpace(input[i]))
            {
                i++;
                continue;
            }

            var match = Button.Match(input, i);
            if (!match.Success)
                throw new InvalidDataException($"Invalid button at character {i + 1}. Use [9], [*9], [/2], [1->9], [oct] or [bksp].");

            buttons.Add(ParseButton(match.Groups[1].Value));
            i += match.Length;
        }

        if (buttons.Count == 0)
            throw new InvalidDataException("Enter at least one microwave button.");
        return buttons;
    }

    private static Func<BigInteger, BigInteger> ParseButton(string label)
    {
        if (label == "bksp")
            return value => value / 10;
        if (label == "oct")
            return OctalDigits;
        if (label.Split("->") is [var from, var to])
            return value => BigInteger.Parse(value.ToString().Replace(from, to));

        if (label[0] == '*')
        {
            var factor = BigInteger.Parse(label[1..]);
            return value => value * factor;
        }
        if (label[0] == '/')
        {
            var divisor = BigInteger.Parse(label[1..]);
            if (divisor.IsZero)
                throw new InvalidDataException("A button cannot divide by zero.");
            return value => value / divisor;
        }

        var digits = BigInteger.Parse(label);
        var scale = BigInteger.Pow(10, label.Length);
        return value => value * scale + digits;
    }

    private static BigInteger OctalDigits(BigInteger value)
    {
        // Read the base-eight digits back as a decimal display.
        BigInteger display = 0;
        for (BigInteger place = 1; value > 0; place *= 10)
        {
            value = BigInteger.DivRem(value, 8, out var digit);
            display += digit * place;
        }
        return display;
    }
}
