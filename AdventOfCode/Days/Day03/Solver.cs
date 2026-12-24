using System.Numerics;

namespace AdventOfCode.Days.Day03;

public sealed record Solution(IReadOnlyList<(int Side, long Count)> SquaresBySide)
{
    public long Part1 { get; } = SquaresBySide.Sum(group => group.Count);
}

public static class Solver
{
    public static Solution Solve(string input)
    {
        var rows = input.Trim('\r', '\n').ReplaceLineEndings("\n").Split('\n');
        var width = rows[0].Length;
        if (width == 0)
            throw new InvalidDataException("Enter a forest map.");

        var trees = new BigInteger[rows.Length];
        for (var y = 0; y < rows.Length; y++)
        {
            if (rows[y].Length != width)
                throw new InvalidDataException($"Row {y + 1} has length {rows[y].Length}. All rows must have length {width}.");

            trees[y] = TreeMask(rows[y], y + 1);
        }

        var squares = new List<(int Side, long Count)>();
        for (var side = 1; side < Math.Min(width, trees.Length); side++)
        {
            long count = 0;
            for (var top = 0; top + side < trees.Length; top++)
            {
                // Each set bit marks a column with trees in both rows. A second
                // such column exactly 'side' places to the right completes a square.
                var shared = trees[top] & trees[top + side];
                count += (long)BigInteger.PopCount(shared & (shared >> side));
            }

            if (count > 0)
                squares.Add((side, count));
        }

        return new Solution(squares);
    }

    private static BigInteger TreeMask(string row, int rowNumber)
    {
        var bits = new byte[(row.Length + 7) / 8];
        for (var x = 0; x < row.Length; x++)
        {
            if (row[x] == '#')
                bits[x / 8] |= (byte)(1 << (x % 8));
            else if (row[x] != '.')
                throw new InvalidDataException($"Invalid character at row {rowNumber}, column {x + 1}. Use only # and .");
        }

        return new BigInteger(bits, isUnsigned: true);
    }
}
