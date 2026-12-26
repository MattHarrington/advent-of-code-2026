using AdventOfCode.Days.Day06;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day06;

public class Day06PageTests : BunitContext
{
    [Fact]
    public async Task CalendarOpensBothPartsWithTheWorkedExample()
    {
        var app = Render<App>();
        var link = app.Find(".calendar a[href='/day/06']");
        Assert.Contains("Obscured Airfield", link.TextContent);
        Assert.Contains("solved", link.ClassList);
        var navigation = Services.GetRequiredService<NavigationManager>();
        await app.InvokeAsync(() => navigation.NavigateTo(link.GetAttribute("href")!));

        Assert.Equal("Obscured Airfield", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
        Assert.Contains("12 connections", app.Find(".stats").TextContent);
        Assert.Equal(["6", "12,22"], app.FindAll("output").Select(answer => answer.TextContent));
        Assert.Contains("Light 7", app.Find("#part-2").TextContent);
        Assert.Equal(["11,20", "10,22", "12,20"], app.FindAll("dd").Select(cell => cell.TextContent));
        Assert.Equal("Center of the 3 × 3 grid", app.Find("caption").TextContent);
        Assert.Equal("6", app.Find("td .center").TextContent);
        Assert.Equal(9, app.FindAll("td").Count);
    }

    [Fact]
    public void LargerManualShowsOnlyTheCentralNineLightsAndClearsStaleResults()
    {
        var page = Render<Day06Page>();
        page.Find(".stats button:last-child").Click();
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Empty(page.FindAll("output, table"));

        page.Find("textarea").Input(TestManual.FromGrid(Enumerable.Range(1, 25).Select(i => (long)i).ToArray(), 5));
        page.Find(".run").Click();
        Assert.Equal("13", Assert.Single(page.FindAll("output")).TextContent);
        Assert.Contains("2026", page.Find(".pending").TextContent);
        Assert.Empty(page.FindAll("dd, [aria-label='Copy Part 2 answer']"));
        Assert.Equal("Center of the 5 × 5 grid", page.Find("caption").TextContent);
        Assert.Equal("13", page.Find("td .center").TextContent);
        Assert.Equal([7, 8, 9, 12, 13, 14, 17, 18, 19], page.FindAll("td").Select(td => int.Parse(td.TextContent)).Order());

        page.Find("textarea").Input("1-2");
        Assert.Empty(page.FindAll("output, table"));
    }

    [Fact]
    public void InvalidManualCanBeEditedOrReplacedWithTheExample()
    {
        var page = Render<Day06Page>();
        page.Find("textarea").Input("1-2\n3-?");
        page.Find(".run").Click();
        Assert.Contains("Line 2", page.Find("[role=alert]").TextContent);
        Assert.Equal("true", page.Find("textarea").GetAttribute("aria-invalid"));
        Assert.Empty(page.FindAll("output, table"));

        page.Find("textarea").Input("1-2");
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".run").Click();
        Assert.Contains("odd square", page.Find("[role=alert]").TextContent);
        page.Find(".stats button:first-child").Click();
        Assert.Empty(page.FindAll("[role=alert]"));
        Assert.Equal(["6", "12,22"], page.FindAll("output").Select(answer => answer.TextContent));
    }

    [Fact]
    public void OpeningAManualRunsTheSolverAndResetRestoresTheExample()
    {
        var page = Render<Day06Page>();
        var file = InputFileContent.CreateFromText("1-2,4\r\n2-3,5\r\n3-6\r\n4-5,7\r\n5-6,8\r\n6-9\r\n7-8\r\n8-9", "manual.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() => Assert.Equal("5", page.Find("output").TextContent));
        Assert.Equal("5", page.Find("td .center").TextContent);
        Assert.Contains("cannot all be placed", page.Find(".pending").TextContent);
        page.Find(".stats button:first-child").Click();
        Assert.Equal(["6", "12,22"], page.FindAll("output").Select(answer => answer.TextContent));
    }

    [Fact]
    public void CopiesTheCoordinatesAsACommaSeparatedPair()
    {
        var page = Render<Day06Page>();
        page.Find("textarea").Input(TestManual.Puzzle(2, 1));
        page.Find(".run").Click();
        Assert.Equal(["10544", "32,42"], page.FindAll("output").Select(answer => answer.TextContent));

        JSInterop.SetupVoid("navigator.clipboard.writeText", "32,42").SetVoidResult();
        page.Find("[aria-label='Copy Part 2 answer']").Click();
        Assert.Single(JSInterop.Invocations["navigator.clipboard.writeText"]);
    }
}
