namespace AdventOfCode.Days.Day01;

public record Answer(KeyValuePair<long, int>[] Factors)
{
    public long Product { get; } = Factors.Aggregate(1L, (product, id) => checked(product * id.Key));
}

public record Solution(Answer Part1, Answer Part2, int UniqueIds);

public static class Solver
{
    public static Solution Solve(string input)
    {
        // Stable ordering keeps ties in order of first appearance, including at the cutoff.
        var ranked = ReadIds(input)
            .CountBy(id => id)
            .OrderByDescending(pair => pair.Value)
            .ToArray();

        if (ranked.Length < 3)
            throw new InvalidDataException("Enter at least three distinct IDs.");

        return new Solution(new Answer(ranked[..3]), new Answer(ranked[^3..]), ranked.Length);
    }

    private static IEnumerable<long> ReadIds(string input)
    {
        using var reader = new StringReader(input);
        var lineNumber = 0;
        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            if (!long.TryParse(line, out var id))
                throw new InvalidDataException($"Line {lineNumber} must contain one 64-bit integer.");

            yield return id;
        }
    }
}
