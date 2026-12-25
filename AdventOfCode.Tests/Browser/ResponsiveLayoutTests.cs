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
    public async Task PageFitsAndControlsAreReachable(string route, int width, int height)
    {
        await using var context = await browser.NewContextAsync(width, height);
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(5000);
        var day = PuzzleDay.All.SingleOrDefault(day => day.Url == route);
        var title = day?.Title ?? day?.Label ?? (route == "/" ? "Puzzle calendar" : "Page not found");
        var name = route == "/" ? "calendar" : route.TrimStart('/').Replace('/', '-');
        var artifact = Path.Combine(AppContext.BaseDirectory, "TestResults", $"{name}-{width}x{height}");
        try
        {
            await page.GotoAsync(route);
            await Expect(page.Locator("main h1")).ToHaveTextAsync(title, new() { Timeout = 15000 });
            await Expect(page.Locator("#blazor-error-ui")).ToBeHiddenAsync();

            if (route == "/")
                await Expect(page.Locator(".calendar .tile")).ToHaveCountAsync(12);
            if (day?.Solved == true)
                await Expect(page.Locator("output")).ToHaveCountAsync(2);

            var issues = await page.EvaluateAsync<string[]>(LayoutChecks, width);
            Assert.True(issues.Length == 0, string.Join(Environment.NewLine, issues));

            // Trial clicks scroll each target into view and check that it receives input
            // without following links, opening file dialogs or writing to the clipboard.
            var controls = page.Locator(":is(header, main) :is(a, button, input, select, textarea)");
            foreach (var control in await controls.AllAsync())
                await control.ClickAsync(new() { Trial = true, Timeout = 3000 });

            if (day?.Solved == true)
                await CheckSolverAsync(page, artifact);
        }
        catch
        {
            await page.ScreenshotAsync(new() { Path = artifact + ".png", FullPage = true });
            output.WriteLine($"Failure screenshot: {artifact}.png");
            throw;
        }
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
        // Use the same scroll position so a shadow on the viewport edge isn't cropped.
        await cards.EvaluateAsync("element => element.scrollIntoView({ block: 'start' })");
        return await cards.ScreenshotAsync();
    }
}
