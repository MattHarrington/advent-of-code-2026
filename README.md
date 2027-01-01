# Advent of Code 2026

Codex wrote all the code in this repository, including the Blazor app, puzzle solutions, and tests.

One .NET 11 Blazor WebAssembly app hosts all 12 days. The calendar at `/` links to [Day 01](AdventOfCode/Days/Day01), [Day 02](AdventOfCode/Days/Day02), [Day 03](AdventOfCode/Days/Day03), [Day 04](AdventOfCode/Days/Day04), [Day 05](AdventOfCode/Days/Day05), [Day 06](AdventOfCode/Days/Day06), [Day 07](AdventOfCode/Days/Day07), [Day 08](AdventOfCode/Days/Day08), [Day 09](AdventOfCode/Days/Day09), [Day 10](AdventOfCode/Days/Day10), [Day 11](AdventOfCode/Days/Day11), and [Day 12](AdventOfCode/Days/Day12).

## Run locally

With the .NET 11 SDK or later installed, run this command from the repository root.

```sh
dotnet run --project AdventOfCode
```

In VS Code, the **Advent of Code 2026 (Blazor WebAssembly)** launch configuration builds and starts the app.

Once the app is running, open the [local calendar](http://localhost:5144/) and choose a day to run its solver.

## Puzzle solvers

The titles below link to the original puzzles on Advent of Code.

[Day 01 · Dusty Shed](https://adventofcode.com/2026/day/1) opens with a ten-line example. Select **Clear**, paste one integer per line, and select **Run solver**. You can also use **Open file** to load a text file up to 5 MB. **Reset** restores the example.

[Day 02 · Fulminating Farmland](https://adventofcode.com/2026/day/2) starts with the example program `obbvb`. Select **Clear**, paste a program using `r`, `o`, `y`, `g`, `b`, and `v`, then select **Run solver**. The first answer follows the original program. The second gives the maximum distance after rearrangement. Each preview shows the first five moves at most. The example picker also includes the [Part 2 examples](https://forum.elixirforum.com/t/advent-of-code-2026-day-2/77612).

[Day 03 · Foggy Forest](https://adventofcode.com/2026/day/3) starts with the nine-tree example. Choose any of the 16 examples or paste a rectangular map of trees (`#`) and ground (`.`) and select **Run solver**. Part 1 counts grid-aligned squares by side length. Part 2 includes squares at every rotation. The nine trees form five grid-aligned squares and one diamond, giving six squares in total.

[Day 04 · Perilous Pier](https://adventofcode.com/2026/day/4) opens with the Part 1 example. Choose either example or select **Clear**, paste the document with its line breaks, and select **Run solver**. Part 1 adds the shortest pattern lengths for all lines. Part 2 joins the original lines, keeping each `?` unknown, and finds one repeating pattern. The Part 2 example needs 16 instructions to print 70 colors.

[Day 05 · Rhythmic Factory](https://adventofcode.com/2026/day/5) starts with the example buttons. Select **Clear**, paste the microwave buttons including the brackets, and select **Run solver**. Part 1 allows up to three presses and shows up to 16 values per group. Part 2 allows unlimited presses but ignores any press that would exceed 9999. Both answers sum all distinct values reachable from zero. The example gives 4268 for Part 1 and 35332647 for Part 2.

[Day 06 · Obscured Airfield](https://adventofcode.com/2026/day/6) opens with the nine-light example. Select **Open file** to solve a wiring manual up to 5 MB, or select **Clear**, paste one entry per line, and select **Run solver**. Part 1 reconstructs the grid from wire distances and highlights the center light. Part 2 places lights 1, 2 and 3 at `47,30`, `29,59` and `56,35`, then reports the coordinates of light 2026 as `x,y`. The example uses its own reference coordinates and asks for light 7. Its answers are `6` and `12,22`.

[Day 07 · Lava Flows](https://adventofcode.com/2026/day/7) accepts a text file up to 5 MB or pasted instructions. Keep every line, including repeated names. Part 1 follows the references from `SHOVEL`. Part 2 treats the clues connected to `X` as equations and eliminates the other locations. The example adds two clues to the Part 1 puzzle so you can try both parts. It gives `10185,13797` for the shovel and `9940,13827` for X.

[Day 08 · Word Pass](https://adventofcode.com/2026/day/8) accepts three lines for the seed, password start, and password length. Part 2 automatically adds `100000000000000` to the start. The solver traces each requested letter back to the seed. The example gives `dceacbed` for Part 1 and `edebcaac` for Part 2.

[Day 09 · Peaceful Parlor](https://adventofcode.com/2026/day/9) accepts a rectangular board. Part 1 fills in forced trace shapes. Part 2 connects every trace in one closed loop. The example takes `290521` microseconds to print after the first repairs and `662985` after completing the loop.

[Day 10 – Icy Expanse](https://adventofcode.com/2026/day/10) accepts maps separated by blank lines. Part 1 assigns each robot to a separate shelter and multiplies the minimum move counts. Part 2 broadcasts each instruction to the whole group and multiplies the minimum instruction counts. The built-in example opens a passage at row 5, column 16 of the second map and yields `48384` for Part 1 and `11424` for Part 2.

[Day 11 · Sprawling Warehouse](https://adventofcode.com/2026/day/11) accepts a logistics program. Part 1 starts the accumulator at 2026 and runs each instruction whose condition permits it. The example reports location ID `3545`.

[Day 12 - Unfathomable Workshop](https://adventofcode.com/2026/day/12) accepts a workshop schematic. Part 1 finds the shortest left-to-right route after eight recursive expansions. The example takes 19472200 steps. Part 2 has no solver input; earn the other 23 stars and claim the final star on Advent of Code.

Pasted input and selected files stay in your browser.

## Run tests

The [xUnit test project](AdventOfCode.Tests) includes solver, bUnit component and Playwright browser tests. From the repository root, build the project and install Playwright’s headless Chromium once per machine. Repeat the install after upgrading Microsoft.Playwright.

```sh
dotnet build AdventOfCode.Tests
pwsh AdventOfCode.Tests/bin/Debug/net11.0/playwright.ps1 install chromium --only-shell
```

On Linux hosts that need system libraries, add `--with-deps` to the install command. See [Playwright browser installation](https://playwright.dev/dotnet/docs/browsers).

Run the full suite, only browser tests, or only the tests that do not need a browser.

```sh
dotnet test
dotnet test --filter "Category=Browser"
dotnet test --filter "Category!=Browser"
```

The [browser tests](AdventOfCode.Tests/Browser) serve the built WebAssembly app on a temporary loopback port and shut it down after the run. They check the calendar, all 12 days and the 404 page at 320 × 568, 390 × 844, 430 × 932, 768 × 1024 and 1440 × 900. They check for horizontal scrolling, overlapping controls, clipping and unreachable buttons. On solver pages they also open the guide, clear and rerun the example, and compare screenshots of the answer cards before and after that interaction. The comparison uses the same browser session so it does not require stored reference images.

Failed browser cases save full-page screenshots under `AdventOfCode.Tests/bin/Debug/net11.0/TestResults/` (use `Release` for release builds). Screenshot mismatches also save both versions of the answer cards.

All 12 days include solver tests and bUnit component tests covering sample answers, editing, and validation. To run the component and solver tests for one day, use `dotnet test --filter FullyQualifiedName~Days.Day11`.

## Implement another day

1. Replace the placeholder in `AdventOfCode/Days/DayNN/DayNNPage.razor`. Keep its `@page` route and add the solver alongside the page.
2. Replace the inherited placeholder tests in `AdventOfCode.Tests/Days/DayNN` with tests for the puzzle logic and page.
3. Set the title in [PuzzleDay.cs](AdventOfCode/PuzzleDay.cs) when Part 1 is ready. Mark the day solved when both parts are available. The calendar and browser tests use this list.

## Publish

Run `dotnet publish AdventOfCode -c Release` and serve the resulting `wwwroot` directory at the site root. Configure the static host to fall back to `index.html` for page routes so that refreshing a URL such as `/day/01` works.
