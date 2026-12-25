# Advent of Code 2026

One .NET 10 Blazor WebAssembly app hosts all 12 days. The calendar at `/` links to [Day 01](AdventOfCode/Days/Day01), [Day 02](AdventOfCode/Days/Day02), [Day 03](AdventOfCode/Days/Day03), [Day 04 (Part 1)](AdventOfCode/Days/Day04), and placeholders for Days 05–12.

## Run locally

With the .NET 10 SDK or later installed, run this command from the repository root.

```sh
dotnet run --project AdventOfCode
```

Open the [calendar](http://localhost:5144/). In VS Code, the **Advent of Code 2026 (Blazor WebAssembly)** launch configuration builds and starts the app.

[Day 01 · ID Frequencies](http://localhost:5144/day/01) opens with a ten-line example. Select **Clear**, paste one integer per line, and select **Run solver**. You can also use **Open file** to load a text file up to 5 MB. **Reset** restores the example.

[Day 02 · Fulminating Farmland](http://localhost:5144/day/02) starts with `obbvb` from the [official puzzle](https://adventofcode.com/2026/day/2). Select **Clear**, paste a program using `r`, `o`, `y`, `g`, `b`, and `v`, then select **Run solver**. The first answer follows the original program. The second gives the maximum distance after rearrangement. Each preview shows the first five moves at most. The example picker also includes the [Part 2 examples](https://forum.elixirforum.com/t/advent-of-code-2026-day-2/77612).

[Day 03 · Foggy Forest](http://localhost:5144/day/03) starts with the nine-tree example. Choose any of the 16 examples or paste a rectangular map of trees (`#`) and ground (`.`) and select **Run solver**. Part 1 counts grid-aligned squares by side length. Part 2 includes squares at every rotation. The nine trees form five grid-aligned squares and one diamond, giving six squares in total.

[Day 04 · Perilous Pier](http://localhost:5144/day/04) opens with the six barcodes from the [Part 1 example](https://adventofcode.com/2026/day/4), which need 16 instructions in total. Select **Clear**, paste one barcode per line, and select **Run solver**. Use `?` for an unknown color. The preview shows a shortest repeating pattern for each of the first six barcodes. The total includes every barcode.

Pasted input and selected files stay in your browser.

## Run tests

The [xUnit test project](AdventOfCode.Tests) mirrors the application’s day folders. Run all tests or filter by day from the repository root.

```sh
dotnet test
dotnet test --filter FullyQualifiedName~Days.Day03
```

Days 01–04 include solver tests and bUnit component tests covering sample answers, editing, and validation. Each placeholder has tests for its route and navigation.

## Implement another day

1. Replace the placeholder in `AdventOfCode/Days/DayNN/DayNNPage.razor`. Keep its `@page` route and add the solver alongside the page.
2. Replace the inherited placeholder tests in `AdventOfCode.Tests/Days/DayNN` with tests for the puzzle logic and page.
3. Update the title and solved flag in [PuzzleDay.cs](AdventOfCode/PuzzleDay.cs). The calendar and progress count use this list.

## Publish

Run `dotnet publish AdventOfCode -c Release` and serve the resulting `wwwroot` directory at the site root. Configure the static host to fall back to `index.html` for page routes so that refreshing a URL such as `/day/01` works.
