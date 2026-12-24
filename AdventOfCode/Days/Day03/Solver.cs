using System.Numerics;

namespace AdventOfCode.Days.Day03;

public sealed record Solution(IReadOnlyList<(int Side, long Count)> SquaresBySide, long RotatedSquares)
{
    public long Part1 { get; } = SquaresBySide.Sum(group => group.Count);
    public long Part2 => Part1 + RotatedSquares;
}

public static class Solver
{
    public static Solution Solve(string input)
    {
        var rows = input.Trim('\r', '\n').ReplaceLineEndings("\n").Split('\n');
        var width = rows[0].Length;
        if (width == 0)
            throw new InvalidDataException("Enter a forest map.");

        var trees = new ulong[rows.Length][];
        for (var y = 0; y < rows.Length; y++)
        {
            if (rows[y].Length != width)
                throw new InvalidDataException($"Row {y + 1} has length {rows[y].Length}. All rows must have length {width}.");

            trees[y] = TreeMasks(rows[y], y + 1);
        }

        var squares = new List<(int Side, long Count)>();
        long rotated = 0;
        for (var span = 1; span < Math.Min(width, trees.Length); span++)
        {
            var aligned = CountSquares(trees, span, offset: 0);
            if (aligned > 0)
                squares.Add((span, aligned));

            // Every square has a unique grid-aligned bounding box. Move each
            // corner clockwise along its edge, stopping before the corners repeat.
            for (var offset = 1; offset < span; offset++)
                rotated += CountSquares(trees, span, offset);
        }

        return new Solution(squares, rotated);
    }

    private static long CountSquares(ulong[][] trees, int span, int offset)
    {
        long count = 0;
        for (var y = 0; y + span < trees.Length; y++)
        {
            var top = trees[y];
            var right = trees[y + offset];
            var bottom = trees[y + span];
            var left = trees[y + span - offset];

            // Bit i tests the box starting at column x + i in all four masks.
            for (var x = 0; x + span < top.Length; x += 64)
            {
                var matches = top[x + offset] & right[x + span] & bottom[x + span - offset] & left[x];
                count += BitOperations.PopCount(matches);
            }
        }
        return count;
    }

    private static ulong[] TreeMasks(string row, int rowNumber)
    {
        var invalid = row.AsSpan().IndexOfAnyExcept('#', '.');
        if (invalid >= 0)
            throw new InvalidDataException($"Invalid character at row {rowNumber}, column {invalid + 1}. Use only # and .");

        // Store the next 64 cells at each column, with zeros past the right edge.
        var masks = new ulong[row.Length];
        ulong mask = 0;
        for (var x = row.Length - 1; x >= 0; x--)
        {
            mask = (mask << 1) | (row[x] == '#' ? 1UL : 0UL);
            masks[x] = mask;
        }
        return masks;
    }
}
