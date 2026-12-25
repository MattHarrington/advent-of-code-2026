namespace AdventOfCode.Days.Day04;

public sealed record Solution(IReadOnlyList<(string Barcode, string Instructions)> Barcodes, string CombinedInstructions)
{
    public long Part1 { get; } = Barcodes.Sum(row => (long)row.Instructions.Length);
    public long Part2 => CombinedInstructions.Length;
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

        // Keep the original unknowns. A color chosen for one line can conflict
        // with a known color when the printer runs across line breaks.
        var combinedInstructions = barcodes.Count == 1
            ? barcodes[0].Instructions
            : ShortestInstructions(string.Concat(barcodes.Select(row => row.Barcode)));
        return new Solution(barcodes, combinedInstructions);
    }

    private static string ShortestInstructions(ReadOnlySpan<char> barcode)
    {
        // Any pattern can keep printing past the last known color.
        barcode = barcode.TrimEnd('?');
        if (barcode.IsEmpty)
            return "r";

        // The full length always works, even if the printer never repeats.
        var instructions = new char[barcode.Length];
        var length = 1;
        while (!TryFill(barcode, instructions.AsSpan(0, length)))
            length++;

        return new string(instructions, 0, length);
    }

    private static bool TryFill(ReadOnlySpan<char> barcode, Span<char> instructions)
    {
        // Check the last color against its previous repeat before scanning a long prefix.
        var previous = barcode.Length - 1 - instructions.Length;
        if (previous >= 0 && barcode[previous] != '?' && barcode[previous] != barcode[^1])
            return false;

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
