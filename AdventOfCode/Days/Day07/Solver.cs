using System.Globalization;

namespace AdventOfCode.Days.Day07;

public readonly record struct Coordinates(decimal X, decimal Y)
{
    public Coordinates Move(Coordinates offset) => new(X + offset.X, Y + offset.Y);
    public Coordinates Midpoint(Coordinates other) => new((X + other.X) / 2, (Y + other.Y) / 2);

    public override string ToString() => FormattableString.Invariant($"{X:G29},{Y:G29}");
}

public sealed record Solution(IReadOnlyDictionary<string, Coordinates> Locations, int InstructionCount)
{
    public Coordinates Part1 => Locations["SHOVEL"];
}

public static class Solver
{
    private sealed record Instruction(Coordinates Offset, string? First = null, string? Second = null)
    {
        public int? DuplicateLine { get; set; }
    }

    public static Solution Solve(string input)
    {
        var (instructions, instructionCount) = ReadInstructions(input);
        var locations = new OrderedDictionary<string, Coordinates>();
        var path = new HashSet<string>();
        var pending = new Stack<string>();

        // Keep each location on the stack until both of its references are known.
        // Unrelated locations can have missing or conflicting definitions.
        Visit("SHOVEL");
        while (pending.TryPeek(out var name))
        {
            if (!instructions.TryGetValue(name, out var instruction))
                throw new InvalidDataException($"Missing instructions for {name}.");
            if (instruction.DuplicateLine is int line)
                throw new InvalidDataException($"Line {line} defines {name} more than once.");

            var (offset, first, second) = instruction;
            if (first != null && !locations.ContainsKey(first))
                Visit(first);
            else if (second != null && !locations.ContainsKey(second))
                Visit(second);
            else
            {
                locations.Add(name, (first, second) switch
                {
                    (null, _) => offset,
                    (_, null) => locations[first].Move(offset),
                    _ => locations[first].Midpoint(locations[second])
                });
                pending.Pop();
                path.Remove(name);
            }
        }

        return new Solution(locations, instructionCount);

        void Visit(string name)
        {
            if (!path.Add(name))
                throw new InvalidDataException($"The instructions form a cycle through {name}.");
            pending.Push(name);
        }
    }

    private static (Dictionary<string, Instruction> Instructions, int Count) ReadInstructions(string input)
    {
        var instructions = new Dictionary<string, Instruction>();
        var count = 0;
        using var reader = new StringReader(input);
        var lineNumber = 0;
        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                continue;
            if (words is not [var name, "is", ..] || !IsName(name))
                throw new InvalidDataException($"Line {lineNumber} must start with an uppercase location name followed by 'is'.");

            var instruction = words switch
            {
                [_, _, "at", var point] => new Instruction(ParsePair(point)),
                [_, _, var delta, "from", var source] when IsName(source) => new Instruction(ParsePair(delta), source),
                [_, _, "between", var a, "and", var b] when IsName(a) && IsName(b) => new Instruction(default, a, b),
                _ => throw new InvalidDataException($"Line {lineNumber} needs a position, an offset from a location or a midpoint.")
            };
            count++;
            if (!instructions.TryAdd(name, instruction))
                instructions[name].DuplicateLine ??= lineNumber;
        }
        return (instructions, count);

        static bool IsName(string value) => value.All(c => c is >= 'A' and <= 'Z');

        Coordinates ParsePair(string text)
        {
            if (text.Split(',') is [var x, var y] &&
                long.TryParse(x, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var dx) &&
                long.TryParse(y, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var dy))
                return new Coordinates(dx, dy);
            throw new InvalidDataException($"Line {lineNumber} needs two integers separated by a comma.");
        }
    }
}
