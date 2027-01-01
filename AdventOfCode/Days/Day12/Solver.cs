using System.Numerics;

namespace AdventOfCode.Days.Day12;

public static class Solver
{
    private const int RecursiveExpansions = 8;
    private const char EntranceRoom = 'T';

    private enum Side { Left, Right, Top, Bottom }

    private sealed record Room(string[] Template, string[] Floor);

    public static BigInteger SolvePart1(string input)
    {
        var rooms = Parse(input);
        var blocks = rooms.ToDictionary(room => room.Key, room => BuildFloor(room.Value.Floor));
        var width = new BigInteger(rooms[EntranceRoom].Floor.Length);

        // The initial deployment of T contributes one template layer in addition
        // to the eight expansions. At the last layer, only T is needed.
        for (var expansion = 0; expansion < RecursiveExpansions; expansion++)
        {
            var children = blocks;
            blocks = rooms.ToDictionary(
                room => room.Key, room => Join(room.Value.Template, children, width));
            width *= rooms[EntranceRoom].Template.Length;
        }

        var workshop = Join(rooms[EntranceRoom].Template, blocks, width);
        return workshop.ShortestCrossing();
    }

    private static Graph BuildFloor(string[] floor)
    {
        var size = floor.Length;
        var graph = new Graph();
        var cells = new int[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var col = 0; col < size; col++)
            {
                if (floor[row][col] != '.')
                    continue;

                var vertex = graph.AddVertex();
                cells[row, col] = vertex;
                if (col == 0)
                    graph.Openings(Side.Left).Add(row, vertex);
                else if (floor[row][col - 1] == '.')
                    graph.Connect(vertex, cells[row, col - 1], BigInteger.One);
                if (row == 0)
                    graph.Openings(Side.Top).Add(col, vertex);
                else if (floor[row - 1][col] == '.')
                    graph.Connect(vertex, cells[row - 1, col], BigInteger.One);
                if (col == size - 1)
                    graph.Openings(Side.Right).Add(row, vertex);
                if (row == size - 1)
                    graph.Openings(Side.Bottom).Add(col, vertex);
            }
        }

        return graph.Reduce();
    }

    private static Graph Join(string[] template, Dictionary<char, Graph> blocks, BigInteger width)
    {
        var size = template.Length;
        var graph = new Graph();
        var offsets = new int[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var col = 0; col < size; col++)
            {
                var child = blocks[template[row][col]];
                var offset = graph.Append(child);
                offsets[row, col] = offset;

                if (col == 0)
                    Expose(Side.Left, row);
                else
                    Stitch(Side.Left, Side.Right, row, col - 1);
                if (row == 0)
                    Expose(Side.Top, col);
                else
                    Stitch(Side.Top, Side.Bottom, row - 1, col);
                if (col == size - 1)
                    Expose(Side.Right, row);
                if (row == size - 1)
                    Expose(Side.Bottom, col);

                void Expose(Side side, int index)
                {
                    foreach (var (position, vertex) in child.Openings(side))
                        graph.Openings(side).Add(index * width + position, offset + vertex);
                }

                void Stitch(Side side, Side opposite, int neighborRow, int neighborCol)
                {
                    var neighbor = blocks[template[neighborRow][neighborCol]];
                    var neighborOffset = offsets[neighborRow, neighborCol];
                    foreach (var (position, vertex) in child.Openings(side))
                    {
                        if (neighbor.Openings(opposite).TryGetValue(position, out var other))
                            graph.Connect(offset + vertex, neighborOffset + other, BigInteger.One);
                    }
                }
            }
        }

        return graph.Reduce();
    }

    private static Dictionary<char, Room> Parse(string input)
    {
        var lines = input.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var rooms = new Dictionary<char, Room>();
        var index = 0;
        int? templateSize = null;
        int? floorSize = null;

        while (index < lines.Length)
        {
            var header = lines[index++];
            if (header.Length != 9 || !header.StartsWith("Room \"", StringComparison.Ordinal) ||
                !header.EndsWith("\":", StringComparison.Ordinal))
                throw new InvalidDataException("Expected a room heading in the form `Room \"T\":`.");

            var name = header[6];
            var template = ReadSquare(name, "recursive", ref templateSize);
            var floor = ReadSquare(name, "mundane", ref floorSize);
            if (floor.Any(row => row.Any(cell => cell is not ('.' or '#'))))
                throw new InvalidDataException($"Room \"{name}\"'s mundane diagram must contain only '.' and '#'.");
            if (!rooms.TryAdd(name, new(template, floor)))
                throw new InvalidDataException($"Room \"{name}\" is defined more than once.");
        }

        if (!rooms.ContainsKey(EntranceRoom))
            throw new InvalidDataException("The schematic must define room \"T\".");

        foreach (var (name, room) in rooms)
        {
            foreach (var reference in room.Template.SelectMany(row => row))
            {
                if (!rooms.ContainsKey(reference))
                    throw new InvalidDataException($"Room \"{name}\" refers to undefined room \"{reference}\".");
            }
        }

        return rooms;

        string[] ReadSquare(char name, string mode, ref int? expectedSize)
        {
            var size = expectedSize ?? (index < lines.Length ? lines[index].Length : 0);
            if (size == 0 || size > lines.Length - index)
                throw new InvalidDataException($"Room \"{name}\" is missing a complete {mode} diagram.");

            var diagram = lines[index..(index + size)];
            if (diagram.Any(row => row.Length != size))
                throw new InvalidDataException($"Room \"{name}\"'s {mode} diagram must be square and match the other rooms.");

            index += size;
            expectedSize = size;
            return diagram;
        }
    }

    private sealed class Graph
    {
        private readonly List<Dictionary<int, BigInteger>> edges = [];
        private readonly Dictionary<BigInteger, int>[] openings = [new(), new(), new(), new()];

        public Dictionary<BigInteger, int> Openings(Side side) => openings[(int)side];

        public int AddVertex()
        {
            edges.Add([]);
            return edges.Count - 1;
        }

        public void Connect(int first, int second, BigInteger distance)
        {
            if (edges[first].TryGetValue(second, out var existing) && existing <= distance)
                return;
            edges[first][second] = distance;
            edges[second][first] = distance;
        }

        public int Append(Graph child)
        {
            var offset = edges.Count;
            foreach (var neighbors in child.edges)
                edges.Add(neighbors.ToDictionary(edge => offset + edge.Key, edge => edge.Value));
            return offset;
        }

        public Graph Reduce()
        {
            var boundaryCount = new int[edges.Count];
            foreach (var side in openings)
            {
                foreach (var vertex in side.Values)
                    boundaryCount[vertex]++;
            }

            // A component needs at least two boundary contacts to be useful.
            // A corner can have two contacts at the very same cell.
            var removed = RemoveDeadComponents(boundaryCount);
            var pending = new Queue<int>(Enumerable.Range(0, edges.Count));
            while (pending.TryDequeue(out var vertex))
            {
                var neighbors = edges[vertex];
                if (removed[vertex] || boundaryCount[vertex] != 0 || neighbors.Count > 3)
                    continue;

                // Replace an interior junction with direct weighted routes.
                // With up to three neighbors this never increases the edge count.
                foreach (var (first, firstDistance) in neighbors)
                {
                    edges[first].Remove(vertex);
                    foreach (var (second, secondDistance) in neighbors)
                    {
                        if (first < second)
                            Connect(first, second, firstDistance + secondDistance);
                    }
                    pending.Enqueue(first);
                }
                removed[vertex] = true;
            }

            var result = new Graph();
            var ids = new int[edges.Count];
            for (var vertex = 0; vertex < edges.Count; vertex++)
            {
                if (!removed[vertex])
                    ids[vertex] = result.AddVertex();
            }

            for (var vertex = 0; vertex < edges.Count; vertex++)
            {
                if (removed[vertex])
                    continue;
                foreach (var (neighbor, distance) in edges[vertex])
                {
                    if (vertex < neighbor)
                        result.Connect(ids[vertex], ids[neighbor], distance);
                }
            }

            for (var side = 0; side < openings.Length; side++)
            {
                foreach (var (position, vertex) in openings[side])
                {
                    if (!removed[vertex])
                        result.openings[side].Add(position, ids[vertex]);
                }
            }
            return result;
        }

        private bool[] RemoveDeadComponents(int[] boundaryCount)
        {
            var seen = new bool[edges.Count];
            var removed = new bool[edges.Count];
            var component = new List<int>();

            for (var start = 0; start < edges.Count; start++)
            {
                if (seen[start])
                    continue;

                component.Clear();
                component.Add(start);
                seen[start] = true;
                var contacts = 0;
                for (var index = 0; index < component.Count; index++)
                {
                    var vertex = component[index];
                    contacts += boundaryCount[vertex];
                    foreach (var neighbor in edges[vertex].Keys)
                    {
                        if (seen[neighbor])
                            continue;
                        seen[neighbor] = true;
                        component.Add(neighbor);
                    }
                }

                if (contacts >= 2)
                    continue;
                foreach (var vertex in component)
                    removed[vertex] = true;
            }

            return removed;
        }

        public BigInteger ShortestCrossing()
        {
            var ends = Openings(Side.Right).Values.ToHashSet();
            var distances = new BigInteger?[edges.Count];
            var queue = new PriorityQueue<int, BigInteger>();
            foreach (var start in Openings(Side.Left).Values)
            {
                distances[start] = BigInteger.Zero;
                queue.Enqueue(start, BigInteger.Zero);
            }

            while (queue.TryDequeue(out var vertex, out var distance))
            {
                if (distance != distances[vertex])
                    continue;
                if (ends.Contains(vertex))
                    return distance;

                foreach (var (neighbor, cost) in edges[vertex])
                {
                    var next = distance + cost;
                    if (distances[neighbor] is { } known && known <= next)
                        continue;
                    distances[neighbor] = next;
                    queue.Enqueue(neighbor, next);
                }
            }

            throw new InvalidDataException("There is no route from the left edge to the right edge of the workshop.");
        }
    }
}
