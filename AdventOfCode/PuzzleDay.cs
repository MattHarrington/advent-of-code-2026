namespace AdventOfCode;

public sealed record PuzzleDay(int Number, string? Title = null, bool Solved = false)
{
    public string Label => $"Day {Number:D2}";
    public string Url => $"/day/{Number:D2}";

    public static IReadOnlyList<PuzzleDay> All { get; } =
    [
        new(1, "Dusty Shed", Solved: true),
        new(2, "Fulminating Farmland", Solved: true),
        new(3, "Foggy Forest", Solved: true),
        new(4, "Perilous Pier", Solved: true),
        new(5, "Rhythmic Factory", Solved: true),
        new(6, "Obscured Airfield", Solved: true),
        new(7, "Lava Flows", Solved: true),
        new(8, "Word Pass", Solved: true),
        new(9, "Peaceful Parlor", Solved: true),
        new(10, "Icy Expanse", Solved: true),
        new(11, "Sprawling Warehouse", Solved: true),
        new(12, "Unfathomable Workshop", Solved: true)
    ];

    public static PuzzleDay Get(int number) => All[number - 1];
}
