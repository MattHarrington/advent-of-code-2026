using System.Globalization;
using System.Numerics;

namespace AdventOfCode.Days.Day07;

public readonly record struct Coordinates(decimal X, decimal Y)
{
    public Coordinates Move(Coordinates offset) => new(X + offset.X, Y + offset.Y);
    public Coordinates Midpoint(Coordinates other) => new((X + other.X) / 2, (Y + other.Y) / 2);

    public override string ToString() => FormattableString.Invariant($"{X:G29},{Y:G29}");
}

public sealed record Solution(IReadOnlyDictionary<string, Coordinates> Locations, int InstructionCount,
    Coordinates? Part2, string? Part2Error = null, string? Part1Error = null)
{
    public Coordinates? Part1 => Locations.TryGetValue("SHOVEL", out var position) ? position : null;
}

public static class Solver
{
    private sealed record Instruction(int Line, string Name, Coordinates Offset, string? First = null, string? Second = null)
    {
        public IEnumerable<string> Names()
        {
            yield return Name;
            if (First != null) yield return First;
            if (Second != null) yield return Second;
        }
    }

    public static Solution Solve(string input)
    {
        var instructions = ReadInstructions(input);
        var mentionsX = instructions.Any(i => i.Name == "X" || i.First == "X" || i.Second == "X");
        var (part2, error) = mentionsX ? FindX(instructions) : (null, "No instruction mentions X.");
        try
        {
            var locations = FindShovel(instructions.ToLookup(i => i.Name));
            return new Solution(locations, instructions.Count, part2, error);
        }
        catch (InvalidDataException ex) when (mentionsX)
        {
            // Keep the result or diagnostic for X even when SHOVEL is missing.
            return new Solution(new Dictionary<string, Coordinates>(), instructions.Count, part2, error, ex.Message);
        }
    }

    private static OrderedDictionary<string, Coordinates> FindShovel(ILookup<string, Instruction> instructions)
    {
        var locations = new OrderedDictionary<string, Coordinates>();
        var path = new HashSet<string>();
        var pending = new Stack<string>();

        // Keep each location on the stack until both of its references are known.
        // Unrelated locations can have missing or conflicting definitions.
        Visit("SHOVEL");
        while (pending.TryPeek(out var name))
        {
            var definitions = instructions[name];
            if (definitions.FirstOrDefault() is not { } instruction)
                throw new InvalidDataException($"Missing instructions for {name}.");
            if (definitions.Skip(1).FirstOrDefault() is { } duplicate)
                throw new InvalidDataException($"Line {duplicate.Line} defines {name} more than once.");

            var (_, _, offset, first, second) = instruction;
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

        return locations;

        void Visit(string name)
        {
            if (!path.Add(name))
                throw new InvalidDataException($"The instructions form a cycle through {name}.");
            pending.Push(name);
        }
    }

    private static (Coordinates? Position, string? Error) FindX(IEnumerable<Instruction> instructions)
    {
        // A clue can be used in either direction. Keep every occurrence of a
        // location, but ignore unrelated groups that might contradict each other.
        var byName = instructions.SelectMany(i => i.Names(), (i, name) => (name, i))
            .ToLookup(pair => pair.name, pair => pair.i);
        var seen = new HashSet<string> { "X" };
        var pending = new Queue<string>(seen);
        var connected = new HashSet<Instruction>();
        while (pending.TryDequeue(out var name))
        {
            foreach (var clue in byName[name])
            {
                if (!connected.Add(clue))
                    continue;
                foreach (var other in clue.Names())
                    if (seen.Add(other))
                        pending.Enqueue(other);
            }
        }

        // Use the same elimination steps on both coordinates. With X ordered
        // last, a pivot for X means its row contains no other unknowns, even
        // when the remaining locations do not all have unique coordinates.
        var pivots = new Dictionary<string, Equation>();
        foreach (var clue in connected)
        {
            var row = new Equation(clue);
            while (row.Pivot is { } pivot && !pivots.TryAdd(pivot, row))
                row.Eliminate(pivot, pivots[pivot]);

            if (row.Contradiction)
                return (null, "The instructions connected to X contradict each other.");
        }

        if (!pivots.TryGetValue("X", out var result))
            return (null, "The instructions allow more than one position for X.");
        try
        {
            return (result.Position(), null);
        }
        catch (OverflowException)
        {
            return (null, "The coordinates of X exceed the supported decimal range.");
        }
    }

    private sealed class Equation
    {
        private readonly SortedDictionary<string, BigInteger> terms = new(StringComparer.Ordinal);
        private BigInteger x, y;

        public Equation(Instruction clue)
        {
            // At: A = position. From: A - B = offset. Between: 2A - B - C = 0.
            x = (BigInteger)clue.Offset.X;
            y = (BigInteger)clue.Offset.Y;
            Add(clue.Name, clue.Second == null ? 1 : 2);
            if (clue.First != null) Add(clue.First, -1);
            if (clue.Second != null) Add(clue.Second, -1);
        }

        public string? Pivot => terms.Count == 0 ? null : terms.Keys.FirstOrDefault(name => name != "X") ?? "X";
        public bool Contradiction => terms.Count == 0 && (!x.IsZero || !y.IsZero);

        private void Add(string name, BigInteger coefficient)
        {
            var total = terms.GetValueOrDefault(name) + coefficient;
            if (total.IsZero)
                terms.Remove(name);
            else
                terms[name] = total;
        }

        public void Eliminate(string name, Equation other)
        {
            // Scale to equal coefficients before subtracting, keeping all terms integral.
            var common = BigInteger.GreatestCommonDivisor(terms[name], other.terms[name]);
            var scale = other.terms[name] / common;
            var subtract = terms[name] / common;
            if (!scale.IsOne)
                foreach (var key in terms.Keys.ToArray())
                    terms[key] *= scale;
            foreach (var (key, coefficient) in other.terms)
                Add(key, -subtract * coefficient);
            x = scale * x - subtract * other.x;
            y = scale * y - subtract * other.y;
        }

        public Coordinates Position()
        {
            var divisor = terms["X"];
            return new Coordinates(Divide(x), Divide(y));

            decimal Divide(BigInteger value)
            {
                var common = BigInteger.GreatestCommonDivisor(value, divisor);
                return (decimal)(value / common) / (decimal)(divisor / common);
            }
        }
    }

    private static List<Instruction> ReadInstructions(string input)
    {
        var instructions = new List<Instruction>();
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
                [_, _, "at", var point] => new Instruction(lineNumber, name, ParsePair(point)),
                [_, _, var delta, "from", var source] when IsName(source) => new Instruction(lineNumber, name, ParsePair(delta), source),
                [_, _, "between", var a, "and", var b] when IsName(a) && IsName(b) => new Instruction(lineNumber, name, default, a, b),
                _ => throw new InvalidDataException($"Line {lineNumber} needs a position, an offset from a location or a midpoint.")
            };
            instructions.Add(instruction);
        }
        return instructions;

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
