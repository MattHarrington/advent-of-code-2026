using System.Numerics;

namespace AdventOfCode.Days.Day10;

public sealed record Solution(BigInteger Part1, IReadOnlyList<long> Minimums);
public sealed record BroadcastSolution(BigInteger Part2, IReadOnlyList<int> Minimums);

public static class Solver
{
    public static Solution Solve(string input)
    {
        var minimums = new List<long>();
        var product = BigInteger.One;
        foreach (var region in ReadRegions(input))
        {
            var moves = MinimumMoves(region);
            minimums.Add(moves);
            product *= moves;
        }
        return new Solution(product, minimums);
    }

    public static BroadcastSolution SolveBroadcast(string input)
    {
        var minimums = new List<int>();
        var product = BigInteger.One;
        foreach (var region in ReadRegions(input))
        {
            var instructions = BroadcastSearch.FindMinimum(region.Rows, region.Robots, region.Shelters);
            if (instructions == null)
                throw new InvalidDataException($"Region {region.Number} has no broadcast sequence that shelters every robot.");

            minimums.Add(instructions.Value);
            product *= instructions.Value;
        }
        return new BroadcastSolution(product, minimums);
    }

    private sealed record Region(int Number, IReadOnlyList<string> Rows, int[] Robots, int[] Shelters);

    private static IEnumerable<Region> ReadRegions(string input)
    {
        var rows = new List<string>();
        var number = 0;
        using var reader = new StringReader(input);
        while (true)
        {
            var line = reader.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                rows.Add(line);
            }
            else if (rows.Count > 0)
            {
                yield return ParseRegion(rows, ++number);
                rows = new List<string>();
            }
            if (line == null)
                break;
        }

        if (number == 0)
            throw new InvalidDataException("Enter at least one region.");
    }

    private static Region ParseRegion(List<string> rows, int region)
    {
        var width = rows[0].Length;
        var robots = new List<int>();
        var shelters = new List<int>();
        for (var y = 0; y < rows.Count; y++)
        {
            if (rows[y].Length != width)
                throw new InvalidDataException($"Region {region} must be rectangular.");

            for (var x = 0; x < width; x++)
            {
                var tile = y * width + x;
                switch (rows[y][x])
                {
                    case '@': robots.Add(tile); break;
                    case 'S': shelters.Add(tile); break;
                    case '#' or '.': break;
                    default: throw new InvalidDataException($"Invalid tile in region {region}, row {y + 1}, column {x + 1}.");
                }
            }
        }

        if (robots.Count == 0)
            throw new InvalidDataException($"Region {region} needs a robot.");
        if (robots.Count > shelters.Count)
            throw new InvalidDataException($"Region {region} has too few shelters.");

        return new Region(region, rows, robots.ToArray(), shelters.ToArray());
    }

    private static long MinimumMoves(Region region)
    {
        var (number, rows, robots, shelters) = region;
        var width = rows[0].Length;
        // Optimal routes have no directed cycle (remove it to save moves).
        // Follow remaining moves from an occupied tile to the first empty tile,
        // then move its predecessor there. Robots are interchangeable.
        var costs = new int[robots.Length, shelters.Length];
        var distance = new int[width * rows.Count];
        var queue = new Queue<int>();
        for (var robot = 0; robot < robots.Length; robot++)
        {
            Array.Fill(distance, -1);
            distance[robots[robot]] = 0;
            queue.Enqueue(robots[robot]);
            while (queue.TryDequeue(out var tile))
            {
                var x = tile % width;
                var y = tile / width;
                if (x > 0) Visit(tile - 1);
                if (x + 1 < width) Visit(tile + 1);
                if (y > 0) Visit(tile - width);
                if (y + 1 < rows.Count) Visit(tile + width);

                void Visit(int next)
                {
                    if (distance[next] >= 0 || rows[next / width][next % width] == '#')
                        return;
                    distance[next] = distance[tile] + 1;
                    queue.Enqueue(next);
                }
            }

            for (var shelter = 0; shelter < shelters.Length; shelter++)
                costs[robot, shelter] = distance[shelters[shelter]];
        }

        return Assign(costs, number);
    }

    private static long Assign(int[,] costs, int region)
    {
        var robots = costs.GetLength(0);
        var shelters = costs.GetLength(1);
        var owner = new int[shelters];
        Array.Fill(owner, -1);
        var assigned = new int[robots];
        var previous = new int[shelters];
        var best = new long[shelters];
        var queued = new bool[robots];
        var queue = new Queue<int>();
        long total = 0;

        // Add one robot at a time. Reassigning a shelter refunds its old
        // distance, so revisit displaced robots whenever their cost improves.
        for (var start = 0; start < robots; start++)
        {
            Array.Fill(best, long.MaxValue);
            queue.Enqueue(start);
            while (queue.TryDequeue(out var robot))
            {
                queued[robot] = false;
                var change = robot == start ? 0 : best[assigned[robot]] - costs[robot, assigned[robot]];
                for (var s = 0; s < shelters; s++)
                {
                    var distance = costs[robot, s];
                    if (distance < 0 || change + distance >= best[s])
                        continue;

                    best[s] = change + distance;
                    previous[s] = robot;
                    if (owner[s] >= 0 && !queued[owner[s]])
                    {
                        queue.Enqueue(owner[s]);
                        queued[owner[s]] = true;
                    }
                }
            }

            var free = -1;
            for (var s = 0; s < shelters; s++)
            {
                if (owner[s] < 0 && best[s] < long.MaxValue && (free < 0 || best[s] < best[free]))
                    free = s;
            }
            if (free < 0)
                throw new InvalidDataException($"Region {region} has no way to shelter every robot.");

            total += best[free];
            while (true)
            {
                var robot = previous[free];
                owner[free] = robot;
                var old = assigned[robot];
                assigned[robot] = free;
                if (robot == start)
                    break;
                free = old;
            }
        }
        return total;
    }
}
