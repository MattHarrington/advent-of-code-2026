namespace AdventOfCode.Tests.Days.Day06;

internal static class TestManual
{
    public static string Puzzle(int firstCorner, int secondCorner, bool moveThirdLight = false)
    {
        // Draw a grid directly in world coordinates with its top left at (26, 28).
        const int side = 33;
        var ids = Enumerable.Range(0, side * side).Select(i => 10_000L + i).ToArray();
        int Index(int x, int y) => (y - 28) * side + (x - 26);
        ids[Index(47, 30)] = 1;
        ids[Index(29, 59)] = 2;
        ids[Index(moveThirdLight ? 55 : 56, 35)] = 3;
        ids[Index(32, 42)] = 2026;

        // Label different pairs of corners first so the solver unfolds the
        // same airfield in different directions without moving any landmarks.
        int[] corners = [0, side - 1, ids.Length - 1, ids.Length - side];
        ids[corners[firstCorner]] = 4;
        ids[corners[secondCorner]] = 5;
        return FromGrid(ids, side);
    }

    public static string FromGrid(long[] ids, int side)
    {
        var random = new Random(side);
        var wires = new List<string>();
        for (var i = 0; i < ids.Length; i++)
        {
            if (i % side != 0)
                wires.Add(Wire(ids[i - 1], ids[i]));
            if (i >= side)
                wires.Add(Wire(ids[i - side], ids[i]));
        }

        var lines = wires.ToArray();
        random.Shuffle(lines);
        return string.Join('\n', lines);

        string Wire(long a, long b) => random.Next(2) == 0 ? $"{a}-{b}" : $"{b}-{a}";
    }
}
