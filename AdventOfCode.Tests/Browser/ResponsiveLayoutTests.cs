using System.Text;
using AdventOfCode.Tests.Days.Day06;
using Microsoft.Playwright;
using Xunit.Abstractions;
using static Microsoft.Playwright.Assertions;

namespace AdventOfCode.Tests.Browser;

[Trait("Category", "Browser")]
public class ResponsiveLayoutTests(BrowserFixture browser, ITestOutputHelper output) : IClassFixture<BrowserFixture>
{
    private static readonly string LayoutChecks =
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Browser", "layout.js"));

    public static TheoryData<string, int, int> Pages
    {
        get
        {
            var cases = new TheoryData<string, int, int>();
            var routes = PuzzleDay.All.Select(day => day.Url).Prepend("/").Append("/not-found");
            foreach (var (width, height) in new[] { (320, 568), (390, 844), (430, 932), (768, 1024), (1440, 900) })
            {
                foreach (var route in routes)
                    cases.Add(route, width, height);
            }
            return cases;
        }
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public Task PageFitsAndControlsAreReachable(string route, int width, int height) =>
        CheckPageAsync(route, width, height, async (page, artifact) =>
        {
            var day = PuzzleDay.All.SingleOrDefault(day => day.Url == route);
            var title = day?.Title ?? day?.Label ?? (route == "/" ? "Puzzle calendar" : "Page not found");
            await Expect(page.Locator("main h1")).ToHaveTextAsync(title, new() { Timeout = 15000 });
            await Expect(page.Locator("#blazor-error-ui")).ToBeHiddenAsync();

            if (route == "/")
                await Expect(page.Locator(".calendar .tile")).ToHaveCountAsync(12);
            if (day?.Title != null)
            {
                // Day 12 Part 2 is the finale and has no computed answer.
                var answerCount = day.Solved && day.Number != 12 ? 2 : 1;
                await Expect(page.Locator("output")).ToHaveCountAsync(answerCount);
            }

            await CheckLayoutAsync(page, width);

            // Trial clicks scroll each target into view and check that it receives input
            // without following links, opening file dialogs or writing to the clipboard.
            var controls = page.Locator(":is(header, main) :is(a, button, input, select, textarea)");
            foreach (var control in await controls.AllAsync())
                await control.ClickAsync(new() { Trial = true, Timeout = 3000 });

            if (day?.Title != null)
                await CheckSolverAsync(page, artifact);
        });

    [Theory]
    [InlineData(320, 568)]
    [InlineData(390, 844)]
    [InlineData(430, 932)]
    public Task Day05ShowsLongValuesAndValidationOnPhones(int width, int height) =>
        CheckPageAsync("/day/05", width, height, async (page, _) =>
        {
            await Expect(page.Locator("output")).ToHaveTextAsync(["4268", "35332647"], new() { Timeout = 15000 });
            await Expect(page.Locator(".display-groups span")).ToHaveCountAsync(22);
            await Expect(page.GetByRole(AriaRole.Meter)).ToHaveAttributeAsync("value", "8040");

            var editor = page.Locator("textarea");
            var run = page.GetByRole(AriaRole.Button, new() { Name = "Run solver" });
            await editor.FillAsync("[invalid]");
            await run.TapAsync();
            await Expect(page.Locator(".error")).ToBeVisibleAsync();
            await CheckLayoutAsync(page, width);

            await editor.FillAsync("[1234567890]");
            await run.TapAsync();
            await Expect(page.Locator("output")).ToHaveTextAsync(["123456789024691357803703703670", "0"]);
            await Expect(page.GetByRole(AriaRole.Meter)).ToHaveAttributeAsync("value", "1");
            await Expect(page.Locator(".display-groups dd").Last).ToHaveTextAsync("123456789012345678901234567890");
            await CheckLayoutAsync(page, width);
        }, "-input");

    [Fact]
    public Task Day06SwitchesBetweenTheExampleAndAnUploadedManualOnPhones() =>
        CheckPageAsync("/day/06", 320, 568, async (page, _) =>
        {
            var answers = page.Locator("output");
            await Expect(answers).ToHaveTextAsync(["6", "12,22"], new() { Timeout = 15000 });
            await page.Locator("input[type=file]").SetInputFilesAsync(new FilePayload
            {
                Name = "manual.txt",
                MimeType = "text/plain",
                Buffer = Encoding.UTF8.GetBytes(TestManual.Puzzle(0, 3))
            });
            await Expect(answers).ToHaveTextAsync(["10544", "32,42"]);
            await Expect(page.Locator("#part-2")).ToContainTextAsync("Light 2026");
            await Expect(page.Locator(".reference-lights dd")).ToHaveTextAsync(["47,30", "29,59", "56,35"]);
            await CheckLayoutAsync(page, 320);

            await page.GetByRole(AriaRole.Button, new() { Name = "Reset" }).TapAsync();
            await Expect(answers).ToHaveTextAsync(["6", "12,22"]);
        }, "-input");

    [Fact]
    public Task Day07ShowsMissingLocationsAndLongCoordinatesOnPhones() =>
        CheckPageAsync("/day/07", 320, 568, async (page, _) =>
        {
            var answer = page.Locator("output");
            await Expect(answer).ToHaveTextAsync(["10185,13797", "9940,13827"], new() { Timeout = 15000 });
            var editor = page.Locator("textarea");
            var run = page.GetByRole(AriaRole.Button, new() { Name = "Run solver" });
            const string name = "NORTHERNMOSTEMERGENCYBACKUPSHOVELDEPOT";
            var instruction = $"SHOVEL is +1,-1 from {name}";
            await editor.FillAsync(instruction);
            await run.TapAsync();
            await Expect(page.GetByRole(AriaRole.Alert)).ToContainTextAsync(name);
            await CheckLayoutAsync(page, 320);

            await editor.FillAsync($"{instruction}\n{name} is at 123456789,-987654320");
            await run.TapAsync();
            await Expect(answer).ToHaveTextAsync("123456790,-987654321");
            await Expect(page.Locator(".pending")).ToContainTextAsync("No instruction mentions X");
            await CheckLayoutAsync(page, 320);

            await editor.FillAsync("SHOVEL is at 1,2\nM is between X and SHOVEL\nM is +6,-8 from X");
            await run.TapAsync();
            await Expect(answer).ToHaveTextAsync(["1,2", "-11,18"]);
            await CheckLayoutAsync(page, 320);
        }, "-input");

    private async Task CheckPageAsync(string route, int width, int height, Func<IPage, string, Task> check, string suffix = "")
    {
        await using var context = await browser.NewContextAsync(width, height);
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(5000);
        var name = route == "/" ? "calendar" : route.TrimStart('/').Replace('/', '-');
        var artifact = Path.Combine(AppContext.BaseDirectory, "TestResults", $"{name}-{width}x{height}{suffix}");
        try
        {
            await page.GotoAsync(route);
            await check(page, artifact);
        }
        catch
        {
            await page.ScreenshotAsync(new() { Path = artifact + ".png", FullPage = true });
            output.WriteLine($"Failure screenshot: {artifact}.png");
            throw;
        }
    }

    private static async Task CheckLayoutAsync(IPage page, int width)
    {
        var issues = await page.EvaluateAsync<string[]>(LayoutChecks, width);
        Assert.True(issues.Length == 0, string.Join(Environment.NewLine, issues));
    }

    private static async Task CheckSolverAsync(IPage page, string artifact)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "How it works" }).ClickAsync();
        var guide = page.Locator("#guide");
        await Expect(guide).ToBeInViewportAsync(new() { Ratio = 1 });
        await guide.Locator("p").Last.ScrollIntoViewIfNeededAsync();
        await Expect(guide.Locator("p").Last).ToBeInViewportAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "Close" }).ClickAsync();
        await Expect(guide).ToBeHiddenAsync();

        var editor = page.Locator("textarea");
        var example = await editor.InputValueAsync();
        var answers = page.Locator("output");
        var expected = await answers.AllTextContentsAsync();
        var cards = page.Locator(".answers");
        var before = await CaptureCardsAsync(cards);
        await page.GetByRole(AriaRole.Button, new() { Name = "Clear" }).ClickAsync();
        await Expect(answers).ToHaveCountAsync(0);
        await editor.FillAsync(example);
        await page.GetByRole(AriaRole.Button, new() { Name = "Run solver" }).ClickAsync();
        await Expect(answers).ToHaveTextAsync(expected);

        // Compare like-for-like renders without depending on fonts from another OS.
        var after = await CaptureCardsAsync(cards);
        if (!before.SequenceEqual(after))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(artifact)!);
            await File.WriteAllBytesAsync(artifact + "-before.png", before);
            await File.WriteAllBytesAsync(artifact + "-after.png", after);
            Assert.Fail($"Re-running the same input changed the answer cards. Compare {artifact}-before.png and {artifact}-after.png.");
        }
    }

    private static async Task<byte[]> CaptureCardsAsync(ILocator cards)
    {
        // Closing the guide can leave the pointer hovering over Copy on narrow screens.
        await cards.Page.Mouse.MoveAsync(0, 0);
        // Use the same scroll position so a shadow on the viewport edge isn't cropped.
        await cards.EvaluateAsync("element => element.scrollIntoView({ block: 'start' })");
        // Give the cards their own layer so the rounded borders are rasterized
        // consistently regardless of which parts of the page were repainted.
        return await cards.ScreenshotAsync(new() { Style = ".answers { will-change: transform; }" });
    }
}
