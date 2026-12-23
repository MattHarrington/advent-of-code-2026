var input = args.FirstOrDefault() ?? Path.Combine(AppContext.BaseDirectory, "day01_input");

var idsByFrequency = File.ReadLines(input)
    .Select(long.Parse)
    .CountBy(id => id)
    .OrderByDescending(pair => pair.Value)
    .Select(pair => pair.Key)
    .ToArray();

if (idsByFrequency.Length < 3)
    throw new InvalidDataException("Expected at least three distinct IDs.");

Console.WriteLine($"Part 1: {Product(idsByFrequency.Take(3))}");
Console.WriteLine($"Part 2: {Product(idsByFrequency.TakeLast(3))}");

static long Product(IEnumerable<long> ids) =>
    ids.Aggregate((product, id) => checked(product * id));
