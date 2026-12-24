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
        Assert.Equal(["5", "6"], app.FindAll("output").Select(output => output.TextContent));
        Assert.Equal(["5", "1"], app.FindAll(".factor strong").Select(value => value.TextContent));
        Assert.Equal(["2", "4"], app.FindAll("tbody th").Select(cell => cell.TextContent));
        Assert.Equal(["4", "1"], app.FindAll("tbody td:last-child").Select(cell => cell.TextContent));
    }

    [Fact]
    public void SelectingAnExampleReplacesTheMapAndRunsTheSolver()
    {
        var page = Render<Day03Page>();
        Assert.Equal(16, page.FindAll("optgroup option").Count);
        page.Find("select").Change("Full forest");

        Assert.Equal("#####\n#####\n#####\n#####\n#####", page.Find("textarea").GetAttribute("value"));
        Assert.Contains("25 trees", page.Find(".stats").TextContent);
        Assert.Equal(["30", "50"], page.FindAll("output").Select(output => output.TextContent));
        Assert.Equal(["16", "9", "4", "1"], page.FindAll("tbody td:last-child").Select(cell => cell.TextContent));
    }

    [Theory]
    [InlineData("Tilted square", "0", "1")]
    [InlineData("Diamond", "0", "1")]
    [InlineData("Large tilt", "0", "1")]
    [InlineData("Spaced grid", "5", "6")]
    [InlineData("Tilted grid", "0", "6")]
    [InlineData("Mixed forest", "1", "5")]
    [InlineData("Full 7 × 7", "91", "196")]
    public void PartTwoIncludesBothAlignedAndRotatedSquares(string example, string aligned, string total)
    {
        var page = Render<Day03Page>();
        page.Find("select").Change(example);

        Assert.Equal([aligned, total], page.FindAll("output").Select(output => output.TextContent));
    }

    [Fact]
    public void ClearingAndEditingRemoveOldAnswersUntilRun()
    {
        var page = Render<Day03Page>();
        page.Find(".stats button").Click();
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Empty(page.FindAll("output"));
        Assert.Empty(page.FindAll("table"));
        Assert.Empty(page.FindAll(".factors"));

        page.Find("textarea").Input("###\r\n###\r\n");
        Assert.Contains("6 trees", page.Find(".stats").TextContent);
        Assert.Empty(page.FindAll("output"));
        page.Find(".run").Click();
        Assert.Equal(["2", "2"], page.FindAll("output").Select(output => output.TextContent));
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
        Assert.Equal(["0", "0"], page.FindAll("output").Select(output => output.TextContent));
        Assert.Empty(page.FindAll("table"));
    }
}
