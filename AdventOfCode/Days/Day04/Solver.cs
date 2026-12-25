namespace AdventOfCode.Days.Day04;

public sealed record Solution(IReadOnlyList<(string Barcode, string Instructions)> Barcodes)
{
    public long Part1 { get; } = Barcodes.Sum(row => (long)row.Instructions.Length);
}

public static class Solver
{
    public static Solution Solve(string input)
    {
        var barcodes = new List<(string Barcode, string Instructions)>();
        using var reader = new StringReader(input);
        var lineNumber = 0;
        while (reader.ReadLine() is { } barcode)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(barcode))
                continue;

            var invalid = barcode.AsSpan().IndexOfAnyExcept("roygbv?");
            if (invalid >= 0)
                throw new InvalidDataException($"Invalid color at line {lineNumber}, column {invalid + 1}. Use only r, o, y, g, b, v or ?.");

            barcodes.Add((barcode, ShortestInstructions(barcode)));
        }

        if (barcodes.Count == 0)
            throw new InvalidDataException("Enter at least one barcode.");

        return new Solution(barcodes);
    }

    private static string ShortestInstructions(string barcode)
    {
        // The full length always works, even if the printer never repeats.
        var instructions = new char[barcode.Length];
        var length = 1;
        while (!TryFill(barcode, instructions.AsSpan(0, length)))
            length++;

        return new string(instructions, 0, length);
    }

    private static bool TryFill(string barcode, Span<char> instructions)
    {
        // One instruction supplies every position a whole number of repeats apart.
        for (var slot = 0; slot < instructions.Length; slot++)
        {
            var color = barcode[slot];
            for (var i = slot + instructions.Length; i < barcode.Length; i += instructions.Length)
            {
                if (barcode[i] == '?')
                    continue;
                if (color != '?' && color != barcode[i])
                    return false;

                color = barcode[i];
            }

            instructions[slot] = color == '?' ? 'r' : color;
        }
        return true;
    }
}
