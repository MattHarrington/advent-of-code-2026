using AdventOfCode.Days.Day03;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day03;

public class Day03PageTests : BunitContext
{
    [Fact]
    public void CalendarOpensTheNineTreeExampleWithCountsBySide()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("/day/03");
        var app = Render<App>();

        Assert.Equal("Foggy Forest", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
        Assert.Contains("9 trees", app.Find(".stats").TextContent);
        Assert.Equal("5", app.Find("output").TextContent);
        Assert.Equal(["2", "4"], app.FindAll("tbody th").Select(cell => cell.TextContent));
        Assert.Equal(["4", "1"], app.FindAll("tbody td:last-child").Select(cell => cell.TextContent));
    }

    [Fact]
    public void SelectingAnExampleReplacesTheMapAndRunsTheSolver()
    {
        var page = Render<Day03Page>();
        Assert.Equal(10, page.FindAll("optgroup option").Count);
        page.Find("select").Change("Full forest");

        Assert.Equal("#####\n#####\n#####\n#####\n#####", page.Find("textarea").GetAttribute("value"));
        Assert.Contains("25 trees", page.Find(".stats").TextContent);
        Assert.Equal("30", page.Find("output").TextContent);
        Assert.Equal(["16", "9", "4", "1"], page.FindAll("tbody td:last-child").Select(cell => cell.TextContent));
    }

    [Fact]
    public void ClearingAndEditingRemoveOldAnswersUntilRun()
    {
        var page = Render<Day03Page>();
        page.Find(".stats button").Click();
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Empty(page.FindAll("output"));
        Assert.Empty(page.FindAll("table"));

        page.Find("textarea").Input("###\r\n###\r\n");
        Assert.Contains("6 trees", page.Find(".stats").TextContent);
        Assert.Empty(page.FindAll("output"));
        page.Find(".run").Click();
        Assert.Equal("2", page.Find("output").TextContent);
    }

    [Fact]
    public void CorrectingAnUnevenRowCanProduceAValidZero()
    {
        var page = Render<Day03Page>();
        page.Find("textarea").Input("##\n#");
        page.Find(".run").Click();
        Assert.Contains("Row 2", page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("output"));

        page.Find("textarea").Input("##\n#.");
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".run").Click();
        Assert.Equal("0", page.Find("output").TextContent);
        Assert.Empty(page.FindAll("table"));
    }
}
