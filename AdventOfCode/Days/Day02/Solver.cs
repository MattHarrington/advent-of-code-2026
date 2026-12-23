using System.Text;

namespace AdventOfCode.Days.Day02;

public sealed record Solution(long Part1, long Part2, string Program, string LongestProgram);

public static class Solver
{
    public const string Waypoints = "roygbv";

    public static Solution Solve(string input)
    {
        var counts = new int[Waypoints.Length];
        var program = new StringBuilder(input.Length);
        for (var i = 0; i < input.Length; i++)
        {
            if (char.IsWhiteSpace(input[i]))
                continue;

            var color = Waypoints.IndexOf(input[i]);
            if (color < 0)
                throw new InvalidDataException($"Invalid instruction at character {i + 1}. Use only r, o, y, g, b or v.");

            counts[color]++;
            program.Append(input[i]);
        }

        if (program.Length == 0)
            throw new InvalidDataException("Enter at least one waypoint.");

        // Each move costs at most six steps. To reach a given color we must
        // lose at least its backward offset from red. Visiting colors in
        // increasing order of that offset pays only the largest such loss.
        var longest = new StringBuilder(program.Length);
        foreach (var color in "rvbgyo")
            longest.Append(color, counts[Waypoints.IndexOf(color)]);

        var original = program.ToString();
        var reordered = longest.ToString();
        return new Solution(Distance(original), Distance(reordered), original, reordered);
    }

    private static long Distance(string program)
    {
        long total = 0;
        var current = 'r';
        foreach (var next in program)
        {
            total += Steps(current, next);
            current = next;
        }
        return total;
    }

    internal static int Steps(char current, char next)
    {
        var difference = Waypoints.IndexOf(next) - Waypoints.IndexOf(current);
        return difference > 0 ? difference : difference + Waypoints.Length;
    }
}
