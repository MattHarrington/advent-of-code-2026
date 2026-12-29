namespace AdventOfCode.Days.Day08;

public sealed record Solution(string Part1, IReadOnlyList<long> FirstLetterPath,
    string? Part2, IReadOnlyList<long> Part2FirstLetterPath, string? Part2Error = null);

public static class Solver
{
    private const long Part2Offset = 100_000_000_000_000;

    public static Solution Solve(string input)
    {
        var lines = input.Split(['\r', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length != 3)
            throw new InvalidDataException("Enter Seed, Password start and Password length on separate lines.");

        var seed = ReadField(lines[0], "Seed");
        if (seed.Length == 0 || !seed.All(char.IsLetter))
            throw new InvalidDataException("The seed must contain only letters.");
        if (!long.TryParse(ReadField(lines[1], "Password start"), out var start) || start < 1)
            throw new InvalidDataException("Password start must be a positive whole number.");
        if (!int.TryParse(ReadField(lines[2], "Password length"), out var length) || length < 1)
            throw new InvalidDataException("Password length must be a positive whole number.");
        if (start - 1 > long.MaxValue - length)
            throw new InvalidDataException("The last password position exceeds the supported range.");
        var last = start - 1 + length;
        if (seed.Length == 1 && last > 2)
            throw new InvalidDataException("A one-letter seed has no third letter to copy at step 2.");

        var (part1, firstLetterPath) = ReadPassword(seed, start, length);
        if (seed.Length == 1)
            return new Solution(part1, firstLetterPath, null, [], "Part 2 needs a seed with at least two letters.");
        if (last > long.MaxValue - Part2Offset)
            return new Solution(part1, firstLetterPath, null, [], "The last Part 2 password position exceeds the supported range.");

        var (part2, part2FirstLetterPath) = ReadPassword(seed, start + Part2Offset, length);
        return new Solution(part1, firstLetterPath, part2, part2FirstLetterPath);
    }

    private static (string Password, long[] FirstLetterPath) ReadPassword(string seed, long start, int length)
    {
        var firstLetterPath = TraceToSeed(start, seed.Length).ToArray();
        var password = new char[length];
        password[0] = seed[(int)firstLetterPath[^1] - 1];
        for (var i = 1; i < length; i++)
        {
            var seedPosition = TraceToSeed(start + i, seed.Length).Last();
            password[i] = seed[(int)seedPosition - 1];
        }

        return (new string(password), firstLetterPath);
    }

    private static string ReadField(string line, string label)
    {
        if (!line.StartsWith(label + ":", StringComparison.Ordinal))
            throw new InvalidDataException($"Expected a line starting with {label}:");
        return line[(label.Length + 1)..].Trim();
    }

    private static IEnumerable<long> TraceToSeed(long position, int seedLength)
    {
        yield return position;
        while (position > seedLength)
        {
            // Step n appends positions 2n-1 down to n. Count back from the
            // end of that step to find the original position of this letter.
            var offset = position - seedLength;
            var step = FindStep(offset);
            var fromEnd = (long)(Appended(step) - offset);
            position = step + fromEnd;
            yield return position;
        }
    }

    // The first step whose cumulative length reaches this one-based offset.
    private static long FindStep(long offset)
    {
        long low = 1;
        var high = offset;
        while (low < high)
        {
            var middle = low + (high - low) / 2;
            if (Appended(middle) < offset)
                low = middle + 1;
            else
                high = middle;
        }
        return low;
    }

    private static Int128 Appended(long step) => (Int128)step * (step + 1) / 2;
}
