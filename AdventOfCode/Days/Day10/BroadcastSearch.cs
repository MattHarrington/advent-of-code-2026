namespace AdventOfCode.Days.Day10;

internal static class BroadcastSearch
{
    // Sorted positions identify a state: the robots are interchangeable.
    private static readonly IEqualityComparer<int[]> ByPositions = EqualityComparer<int[]>.Create(
        (left, right) => left.AsSpan().SequenceEqual(right),
        positions =>
        {
            var hash = new HashCode();
            foreach (var tile in positions)
                hash.Add(tile);
            return hash.ToHashCode();
        });

    public static int? FindMinimum(IReadOnlyList<string> rows, int[] robots, int[] shelters)
    {
        var neighbors = BuildNeighbors(rows);
        var distance = DistancesToShelters(neighbors, shelters);
        if (robots.Any(tile => distance[tile] < 0))
            return null;

        var frontier = new PriorityQueue<(int[] Positions, int Steps), (long Estimate, int Remaining)>();
        var best = new Dictionary<int[], int>(ByPositions) { [robots] = 0 };
        var initial = Remaining(robots);
        frontier.Enqueue((robots, 0), (initial, initial));

        var next = new int[robots.Length];
        var occupied = new bool[distance.Length];
        while (frontier.TryDequeue(out var state, out var priority))
        {
            if (state.Steps != best[state.Positions])
                continue;
            if (priority.Remaining == 0)
                return state.Steps;

            var steps = state.Steps + 1;
            for (var direction = 0; direction < neighbors.GetLength(1); direction++)
            {
                // Process the leading robots first so followers can enter tiles they
                // vacate on this instruction. A blocked leader still occupies its tile.
                for (var i = 0; i < next.Length; i++)
                {
                    var index = direction < 2 ? i : next.Length - 1 - i;
                    var tile = state.Positions[index];
                    var target = neighbors[tile, direction];
                    var destination = target >= 0 && !occupied[target] ? target : tile;
                    next[i] = destination;
                    occupied[destination] = true;
                }

                foreach (var tile in next)
                    occupied[tile] = false;
                Array.Sort(next);
                if (best.TryGetValue(next, out var previous) && previous <= steps)
                    continue;

                var positions = (int[])next.Clone();
                best[positions] = steps;
                var remaining = Remaining(positions);
                frontier.Enqueue((positions, steps), ((long)steps + remaining, remaining));
            }
        }
        return null;

        // Ignoring other robots can only shorten a route. Even in broadcast
        // mode, the robot farthest from any shelter needs at least this long.
        int Remaining(int[] positions)
        {
            var farthest = 0;
            foreach (var tile in positions)
                farthest = Math.Max(farthest, distance[tile]);
            return farthest;
        }
    }

    private static int[,] BuildNeighbors(IReadOnlyList<string> rows)
    {
        var width = rows[0].Length;
        var neighbors = new int[width * rows.Count, 4];
        int Tile(int x, int y) =>
            x >= 0 && x < width && y >= 0 && y < rows.Count && rows[y][x] != '#'
                ? y * width + x
                : -1;

        for (var y = 0; y < rows.Count; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var tile = y * width + x;
                neighbors[tile, 0] = Tile(x, y - 1);
                neighbors[tile, 1] = Tile(x - 1, y);
                neighbors[tile, 2] = Tile(x, y + 1);
                neighbors[tile, 3] = Tile(x + 1, y);
            }
        }
        return neighbors;
    }

    private static int[] DistancesToShelters(int[,] neighbors, int[] shelters)
    {
        var distance = new int[neighbors.GetLength(0)];
        Array.Fill(distance, -1);
        var queue = new Queue<int>(shelters);
        foreach (var shelter in shelters)
            distance[shelter] = 0;

        while (queue.TryDequeue(out var tile))
        {
            for (var direction = 0; direction < neighbors.GetLength(1); direction++)
            {
                var next = neighbors[tile, direction];
                if (next < 0 || distance[next] >= 0)
                    continue;

                distance[next] = distance[tile] + 1;
                queue.Enqueue(next);
            }
        }
        return distance;
    }
}
