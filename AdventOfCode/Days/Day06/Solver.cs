using System.Globalization;

namespace AdventOfCode.Days.Day06;

public readonly record struct Coordinates(int X, int Y)
{
    public override string ToString() => FormattableString.Invariant($"{X},{Y}");
}

public sealed record Alignment(int TargetId, Coordinates Light1, Coordinates Light2, Coordinates Light3);

public sealed record Solution(long[,] Grid, Alignment Alignment, Coordinates? Part2, string? Part2Error = null)
{
    public int Side => Grid.GetLength(0);
    public long Part1 => Grid[Side / 2, Side / 2];
}

public static class Solver
{
    private const string InvalidGrid = "The wires must form a complete square grid with one center light.";
    private static readonly Alignment Example = new(7, new(11, 20), new(10, 22), new(12, 20));
    private static readonly Alignment Puzzle = new(2026, new(47, 30), new(29, 59), new(56, 35));

    public static Solution Solve(string input)
    {
        var wires = ReadManual(input);
        var side = (int)Math.Sqrt(wires.Count);
        if (side * side != wires.Count || side % 2 == 0)
            throw new InvalidDataException("The number of lights must be an odd square, such as 9 or 25.");

        // Only corners have two neighbors. Pick a consistent orientation regardless
        // of input order. Either of the two closest corners can be the other end.
        var corners = wires.Keys.Where(id => wires[id].Count == 2).Order().ToArray();
        if (corners.Length != 4)
            throw new InvalidDataException(InvalidGrid);

        var fromRight = Distances(wires, corners[0]);
        var adjacent = corners.Where(id => fromRight[id] == side - 1).ToArray();
        if (adjacent.Length != 2)
            throw new InvalidDataException(InvalidGrid);
        var fromLeft = Distances(wires, adjacent[0]);

        Coordinates Position(long id)
        {
            // From the top corners, distances are row + column and
            // row + (side - 1 - column). Adding them cancels the column.
            var twiceRow = fromLeft[id] + fromRight[id] - (side - 1);
            var row = twiceRow / 2;
            var column = fromLeft[id] - row;
            if (twiceRow % 2 != 0 || row < 0 || row >= side || column < 0 || column >= side)
                throw new InvalidDataException(InvalidGrid);
            return new Coordinates(column, row);
        }

        var alignment = side == 3 && wires.Keys.All(id => id is >= 1 and <= 9) ? Example : Puzzle;
        var hasLights = wires.ContainsKey(1) && wires.ContainsKey(2) && wires.ContainsKey(3)
            && wires.ContainsKey(alignment.TargetId);
        var orientation = hasLights ? FindOrientation(Position(1), Position(2), Position(3), alignment) : null;

        // Orient the displayed grid around its center, which never moves.
        // A custom manual without the reference lights can still solve Part 1.
        var grid = new long[side, side];
        var occupied = new bool[side, side];
        var center = new Coordinates(side / 2, side / 2);
        foreach (var id in wires.Keys)
        {
            var point = Position(id);
            var (column, row) = orientation?.Place(point, center, center) ?? point;
            if (occupied[row, column])
                throw new InvalidDataException(InvalidGrid);
            occupied[row, column] = true;
            grid[row, column] = id;
        }

        // Across a wire each distance changes by at most one. With distinct
        // integer coordinates that forces a single horizontal or vertical step.
        // Count both ends of every wire to check that none are missing.
        if (wires.Values.Sum(neighbors => (long)neighbors.Count) != 4L * side * (side - 1))
            throw new InvalidDataException(InvalidGrid);

        if (!hasLights)
            return new Solution(grid, alignment, null, $"Part 2 needs lights 1, 2, 3 and {alignment.TargetId}.");
        if (orientation == null)
            return new Solution(grid, alignment, null, "Lights 1, 2 and 3 cannot all be placed at their required coordinates.");

        var target = orientation.Place(Position(alignment.TargetId), Position(1), alignment.Light1);
        return new Solution(grid, alignment, target);
    }

    private sealed record Orientation(bool Swap, int XSign, int YSign)
    {
        public Coordinates Place(Coordinates point, Coordinates origin, Coordinates destination)
        {
            var dx = point.X - origin.X;
            var dy = point.Y - origin.Y;
            if (Swap)
                (dx, dy) = (dy, dx);
            return new Coordinates(destination.X + XSign * dx, destination.Y + YSign * dy);
        }
    }

    private static Orientation? FindOrientation(Coordinates one, Coordinates two, Coordinates three, Alignment alignment)
    {
        // Use light 1 as the origin. Either grid axis can point along x, and
        // each axis can run in either direction, giving eight orientations.
        foreach (var swap in new[] { false, true })
        foreach (var xSign in new[] { 1, -1 })
        foreach (var ySign in new[] { 1, -1 })
        {
            var orientation = new Orientation(swap, xSign, ySign);
            if (orientation.Place(two, one, alignment.Light1) == alignment.Light2 &&
                orientation.Place(three, one, alignment.Light1) == alignment.Light3)
                return orientation;
        }

        return null;
    }

    private static Dictionary<long, int> Distances(Dictionary<long, List<long>> wires, long start)
    {
        var distances = new Dictionary<long, int>(wires.Count) { [start] = 0 };
        var queue = new Queue<long>();
        queue.Enqueue(start);
        while (queue.TryDequeue(out var id))
        {
            var next = distances[id] + 1;
            foreach (var neighbor in wires[id])
            {
                if (distances.TryAdd(neighbor, next))
                    queue.Enqueue(neighbor);
            }
        }

        if (distances.Count != wires.Count)
            throw new InvalidDataException("All lights must be connected to the same grid.");
        return distances;
    }

    private static Dictionary<long, List<long>> ReadManual(string input)
    {
        var wires = new Dictionary<long, List<long>>();
        using var reader = new StringReader(input);
        var lineNumber = 0;
        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;
            if (line.Split('-') is not [var source, var targets])
                throw new InvalidDataException($"Line {lineNumber} needs a light ID, a dash and its neighbors, like 5-7,6,2.");

            var id = ReadId(source);
            var neighbors = Neighbors(id);
            foreach (var target in targets.Split(','))
            {
                var other = ReadId(target);
                if (id == other)
                    throw new InvalidDataException($"Line {lineNumber} connects light {id} to itself.");
                if (neighbors.Contains(other))
                    continue;

                var reverse = Neighbors(other);
                if (neighbors.Count == 4 || reverse.Count == 4)
                    throw new InvalidDataException($"Line {lineNumber} gives a light more than four neighbors.");
                neighbors.Add(other);
                reverse.Add(id);
            }
        }

        if (wires.Count == 0)
            throw new InvalidDataException("Enter the wire connections from your instruction manual.");
        return wires;

        long ReadId(string text)
        {
            if (!long.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var id))
                throw new InvalidDataException($"Line {lineNumber} has an invalid light ID. Use nonnegative integers.");
            return id;
        }

        List<long> Neighbors(long id)
        {
            if (!wires.TryGetValue(id, out var neighbors))
                wires[id] = neighbors = new List<long>(4);
            return neighbors;
        }
    }
}
