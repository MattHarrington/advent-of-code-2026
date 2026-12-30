using System.Numerics;

namespace AdventOfCode.Days.Day09;

public sealed record Solution(long Part1, string Board, long? Part2, string? CompletedBoard);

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
            }
        }

        string partial = Format(board);
        long time = PrintTime(board);
        if (!new Circuit(board).Complete())
            return new Solution(time, partial, null, null);

        return new Solution(time, partial, PrintTime(board), Format(board));

        char At(int x, int y) => x >= 0 && x < width && y >= 0 && y < board.Length ? board[y][x] : '#';
    }

    private static long PrintTime(char[][] board)
    {
        long total = 0;
        for (int y = 0; y < board.Length; y++)
            for (int x = 0; x < board[y].Length; x++)
                total += Tiles[board[y][x]].Time * (1L + y + 1000L * x);
        return total;
    }

    private static string Format(char[][] board) =>
        string.Join("\n", board.Select(row => new string(row)));

    private sealed class Circuit
    {
        // At each open end, Mate points to the other end of the same path.
        // An isolated trace starts as a path from itself to itself.
        private record struct Cell(int Connected, int Options, int Mate);

        private readonly char[][] board;
        private readonly int width;
        private readonly Cell[] cells;
        private readonly Queue<int> pending = new();
        private readonly Stack<(int Index, Cell Previous)> changes = new();
        private readonly Stack<(int Index, int Direction, int Checkpoint, int Remaining)> choices = new();
        private int remaining;

        public Circuit(char[][] board)
        {
            this.board = board;
            width = board[0].Length;
            cells = new Cell[width * board.Length];
            int balance = 0;
            for (int y = 0; y < board.Length; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (board[y][x] == '#')
                        continue;

                    int index = y * width + x;
                    int options = 0;
                    foreach (var (dx, dy, direction, opposite) in Neighbors)
                    {
                        if (x + dx < 0 || x + dx >= width || y + dy < 0 || y + dy >= board.Length)
                            continue;
                        if ((Tiles[board[y][x]].Connections & direction) != 0 &&
                            (Tiles[board[y + dy][x + dx]].Connections & opposite) != 0)
                            options |= direction;
                    }
                    cells[index] = new Cell(0, options, index);
                    pending.Enqueue(index);
                    remaining++;
                    balance += (x + y) % 2 == 0 ? 1 : -1;
                }
            }

            // A loop alternates between the two checkerboard colors.
            if (balance != 0)
                remaining = 0;
        }

        public bool Complete()
        {
            if (remaining == 0)
                return false;

            bool valid = Propagate();
            while (!valid || remaining > 0)
            {
                if (valid)
                {
                    int index = FindUnfinishedTrace();
                    int options = cells[index].Options;
                    int direction = options & -options;
                    choices.Push((index, direction, changes.Count, remaining));
                    valid = Decide(index, direction, connect: true) && Propagate();
                }
                else
                {
                    if (!choices.TryPop(out var choice))
                        return false;

                    pending.Clear();
                    while (changes.Count > choice.Checkpoint)
                    {
                        var (index, previous) = changes.Pop();
                        cells[index] = previous;
                    }
                    remaining = choice.Remaining;
                    Decide(choice.Index, choice.Direction, connect: false);
                    valid = Propagate();
                }
            }

            for (int i = 0; i < cells.Length; i++)
                board[i / width][i % width] = Shapes[cells[i].Connected];
            return true;
        }

        private int FindUnfinishedTrace()
        {
            int first = -1;
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i].Options == 0)
                    continue;
                if (cells[i].Connected != 0 && BitOperations.PopCount((uint)cells[i].Options) == 2)
                    return i;
                if (first == -1)
                    first = i;
            }
            return first;
        }

        private bool Propagate()
        {
            while (pending.TryDequeue(out int index))
            {
                var cell = cells[index];
                int needed = 2 - BitOperations.PopCount((uint)cell.Connected);
                int available = BitOperations.PopCount((uint)cell.Options);
                if (needed > available)
                    return false;
                if (needed != 0 && needed < available)
                    continue;

                foreach (var (_, _, direction, _) in Neighbors)
                {
                    if ((cells[index].Options & direction) != 0 && !Decide(index, direction, needed != 0))
                        return false;
                }
            }
            return true;
        }

        private bool Decide(int index, int direction, bool connect)
        {
            // Direction bits follow the order of Neighbors.
            var (dx, dy, _, opposite) = Neighbors[BitOperations.TrailingZeroCount((uint)direction)];
            int other = index + dy * width + dx;
            int start = cells[index].Mate;
            int end = cells[other].Mate;
            if (connect && remaining > 1 && start == other)
                return false;
            if (connect && BitOperations.PopCount((uint)cells[other].Connected) == 2)
                return false;

            Update(index, direction);
            Update(other, opposite);
            if (connect)
            {
                remaining--;
                Save(start);
                Save(end);
                cells[start].Mate = end;
                cells[end].Mate = start;

                // Joining two paths may leave their outer ends next to each other.
                // Block that edge until a single path covers every trace.
                if (remaining > 1)
                {
                    foreach (var (stepX, stepY, side, _) in Neighbors)
                        if ((cells[start].Options & side) != 0 && start + stepY * width + stepX == end)
                            Decide(start, side, connect: false);
                }
            }
            return true;

            void Update(int i, int side)
            {
                Save(i);
                cells[i].Options &= ~side;
                if (connect)
                    cells[i].Connected |= side;
                pending.Enqueue(i);
            }
        }

        private void Save(int index)
        {
            if (choices.Count > 0)
                changes.Push((index, cells[index]));
        }
    }
}
