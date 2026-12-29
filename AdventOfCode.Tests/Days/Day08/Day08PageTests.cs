using AdventOfCode.Days.Day08;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day08;

public class Day08PageTests : BunitContext
{
    [Fact]
    public async Task CalendarOpensBothPartsWithThePuzzleExample()
    {
        var app = Render<App>();
        var link = app.Find(".calendar a[href='/day/08']");
        Assert.Contains("Word Pass", link.TextContent);
        Assert.Contains("solved", link.ClassList);
        var navigation = Services.GetRequiredService<NavigationManager>();
        await app.InvokeAsync(() => navigation.NavigateTo(link.GetAttribute("href")!));

        Assert.Equal("Word Pass", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
        Assert.Equal(["dceacbed", "edebcaac"], app.FindAll("output").Select(output => output.TextContent));
        Assert.Equal(["60 → 10 → 4", "100000000000060 → 26534397 → 12148 → 259 → 45 → 14 → 5"],
            app.FindAll(".letter-path").Select(path => path.TextContent));
    }

    [Fact]
    public void EditingClearsThePasswordAndValidationUntilTheNextRun()
    {
        var page = Render<Day08Page>();
        page.Find("textarea").Input("Seed: abc\nPassword start: 0\nPassword length: 2");
        Assert.Empty(page.FindAll("output, .copy, .letter-path"));
        page.Find(".run").Click();
        Assert.Contains("Password start", page.Find("[role=alert]").TextContent);
        Assert.Equal("true", page.Find("textarea").GetAttribute("aria-invalid"));

        page.Find("textarea").Input("Seed: abc\nPassword start: 5\nPassword length: 2");
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".run").Click();
        Assert.Equal(["cb", "ca"], page.FindAll("output").Select(output => output.TextContent));
        JSInterop.SetupVoid("navigator.clipboard.writeText", "ca").SetVoidResult();
        page.Find("[aria-label='Copy Part 2 answer']").Click();
        Assert.Single(JSInterop.Invocations["navigator.clipboard.writeText"]);
    }

    [Fact]
    public void OpeningAFileRunsTheSolverAndResetRestoresTheExample()
    {
        var page = Render<Day08Page>();
        var file = InputFileContent.CreateFromText("Seed: xyz\r\nPassword start: 3\r\nPassword length: 4\r\n", "seed.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() => Assert.Equal(["zxzy", "zyzx"], page.FindAll("output").Select(output => output.TextContent)));
        page.Find(".stats button:last-child").Click();
        Assert.Empty(page.FindAll("output, .letter-path"));
        page.Find(".stats button:first-child").Click();
        Assert.Equal(["dceacbed", "edebcaac"], page.FindAll("output").Select(output => output.TextContent));
    }
}
