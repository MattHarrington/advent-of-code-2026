using AdventOfCode.Days.Day04;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day04;

public class Day04PageTests : BunitContext
{
    [Fact]
    public async Task CalendarOpensThePartOneExample()
    {
        var app = Render<App>();
        var link = app.Find(".calendar a[href='/day/04']");
        Assert.Contains("Perilous Pier", link.TextContent);
        var navigation = Services.GetRequiredService<NavigationManager>();
        await app.InvokeAsync(() => navigation.NavigateTo(link.GetAttribute("href")!));

        Assert.Equal("Perilous Pier", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
        Assert.Equal(["16", "29"], app.FindAll("output").Select(output => output.TextContent));
        Assert.Equal(["3", "2", "5", "4", "1", "1"], app.FindAll("tbody td:last-child").Select(cell => cell.TextContent));
        Assert.Equal(["v", "r"], app.FindAll("tbody tr:nth-child(2) .waypoint").Select(cell => cell.TextContent));
        Assert.Equal(16, app.FindAll(".combined-pattern .waypoint").Count);
        Assert.Single(app.FindAll(".combined-pattern [aria-label='More colors']"));
    }

    [Fact]
    public void SelectingPartTwoSolvesTheOriginalDocumentAndShowsTheCombinedPattern()
    {
        var page = Render<Day04Page>();
        page.Find("select").Change("Part 2 example");

        Assert.Equal(["31", "16"], page.FindAll("output").Select(output => output.TextContent));
        Assert.Contains("Barcode length 70", page.Find(".combined-pattern").TextContent);
        Assert.Equal(16, page.FindAll(".combined-pattern .waypoint").Count);
        Assert.Empty(page.FindAll(".combined-pattern [aria-label='More colors']"));

        page.Find("select").Change("");
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Empty(page.FindAll("output"));
        Assert.Empty(page.FindAll(".combined-pattern"));
    }

    [Fact]
    public void EditingClearsThePreviewAndRunIncludesRowsBeyondIt()
    {
        var page = Render<Day04Page>();
        page.Find(".stats button").Click();
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Empty(page.FindAll("output"));
        Assert.Empty(page.FindAll("table"));
        Assert.Empty(page.FindAll(".combined-pattern"));

        page.Find("textarea").Input("r\r\no\r\ny\r\ng\r\nb\r\nv\r\n?rv\r\n");
        Assert.Contains("1 unknown color", page.Find(".stats").TextContent);
        Assert.Empty(page.FindAll("output"));
        page.Find(".run").Click();
        Assert.Equal(["8", "9"], page.FindAll("output").Select(output => output.TextContent));
        Assert.Equal(6, page.FindAll("tbody tr").Count);
        Assert.Contains("all 7", page.Find(".pending").TextContent);
    }

    [Fact]
    public void InvalidInputCanBeCorrectedOrReplacedWithTheExample()
    {
        var page = Render<Day04Page>();
        page.Find("textarea").Input("rg\n?x");
        page.Find(".run").Click();
        Assert.Contains("line 2, column 2", page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("output"));

        page.Find("textarea").Input("???");
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".run").Click();
        Assert.Equal(["1", "1"], page.FindAll("output").Select(output => output.TextContent));

        page.Find("select").Change("Part 1 example");
        Assert.Equal(["16", "29"], page.FindAll("output").Select(output => output.TextContent));
        Assert.Equal(6, page.FindAll("tbody tr").Count);
    }
}
