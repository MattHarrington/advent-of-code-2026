using System.Numerics;

namespace AdventOfCode.Days.Day09;

public sealed record Solution(long Part1, string Board);

public static class Solver
{
    private const int Up = 1, Right = 2, Down = 4, Left = 8;
    private static readonly (int Dx, int Dy, int Direction, int Opposite)[] Neighbors =
    [
        (0, -1, Up, Down), (1, 0, Right, Left),
        (0, 1, Down, Up), (-1, 0, Left, Right)
    ];

    private static readonly Dictionary<char, (int Connections, int Time)> Tiles = new()
    {
        ['#'] = (0, 0),
        ['.'] = (Up | Right | Down | Left, 0),
        ['|'] = (Up | Down, 2),
        ['-'] = (Left | Right, 3),
        ['F'] = (Down | Right, 5),
        ['7'] = (Down | Left, 7),
        ['L'] = (Up | Right, 11),
        ['J'] = (Up | Left, 13)
    };

    private static readonly Dictionary<int, char> Shapes =
        Tiles.ToDictionary(tile => tile.Value.Connections, tile => tile.Key);

    public static Solution Solve(string input)
    {
        var rows = input.Trim('\r', '\n').ReplaceLineEndings("\n").Split('\n');
        int width = rows[0].Length;
        if (width == 0)
            throw new InvalidDataException("Enter a mainboard.");

        var board = new char[rows.Length][];
        var pending = new Queue<(int X, int Y)>();
        for (int y = 0; y < rows.Length; y++)
        {
            if (rows[y].Length != width)
                throw new InvalidDataException($"Row {y + 1} must have {width} tiles.");

            board[y] = rows[y].ToCharArray();
            for (int x = 0; x < width; x++)
            {
                if (!Tiles.ContainsKey(board[y][x]))
                    throw new InvalidDataException($"Invalid tile at row {y + 1}, column {x + 1}.");
                if (board[y][x] == '.')
                    pending.Enqueue((x, y));
            }
        }

        while (pending.TryDequeue(out var position))
        {
            var (x, y) = position;
            if (board[y][x] != '.')
                continue;

            int required = 0, possible = 0;
            foreach (var (dx, dy, direction, opposite) in Neighbors)
            {
                char neighbor = At(x + dx, y + dy);
                if ((Tiles[neighbor].Connections & opposite) == 0)
                    continue;

                possible |= direction;
                if (neighbor != '.')
                    required |= direction;
            }

            // Two incoming traces or only two available exits force the shape.
            int incoming = BitOperations.PopCount((uint)required);
            int exits = BitOperations.PopCount((uint)possible);
            if (incoming > 2 || exits < 2)
                throw new InvalidDataException($"Cannot connect two traces at row {y + 1}, column {x + 1}.");
            if (incoming < 2 && exits > 2)
                continue;

            int connections = incoming == 2 ? required : possible;
            board[y][x] = Shapes[connections];
            foreach (var (dx, dy, _, _) in Neighbors)
                if (At(x + dx, y + dy) == '.')
                    pending.Enqueue((x + dx, y + dy));
        }

        long time = 0;
        for (int y = 0; y < board.Length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var tile = Tiles[board[y][x]];
                if (tile.Time == 0)
                    continue;
                foreach (var (dx, dy, direction, opposite) in Neighbors)
                {
                    char neighbor = At(x + dx, y + dy);
                    if ((tile.Connections & direction) != 0 && (Tiles[neighbor].Connections & opposite) == 0)
                        throw new InvalidDataException($"Mismatched connection at row {y + 1}, column {x + 1}.");
                }
                time += tile.Time * (1L + y + 1000L * x);
            }
        }

        return new Solution(time, string.Join("\n", board.Select(row => new string(row))));

        char At(int x, int y) => x >= 0 && x < width && y >= 0 && y < board.Length ? board[y][x] : '#';
    }
}
