using AdventOfCode.Days.Day02;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day02;

public class Day02PageTests : BunitContext
{
    [Fact]
    public void CalendarOpensTheWorkedExample()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("/day/02");
        var app = Render<App>();

        Assert.Equal("Fulminating Farmland", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
        Assert.Equal("obbvb", app.Find("textarea").GetAttribute("value"));
        Assert.Equal(["16", "25"], app.FindAll("output").Select(x => x.TextContent));
        Assert.Equal(["Start", "+1", "+3", "+6", "+1", "+5"],
            app.FindAll(".answer:first-child .route-preview small").Select(x => x.TextContent));
        Assert.Equal(["r", "v", "b", "b", "b", "o"],
            app.FindAll(".answer:last-child .route-preview .waypoint").Select(x => x.TextContent));
    }

    [Fact]
    public void ChoosingAnExampleRunsBothPartsAndLimitsOnlyThePreview()
    {
        var page = Render<Day02Page>();
        Assert.Equal(8, page.FindAll("optgroup option").Count);
        page.Find("select").Change("vrvbvg");

        Assert.Equal("vrvbvg", page.Find("textarea").GetAttribute("value"));
        Assert.Contains("6 instructions", page.Find(".stats").TextContent);
        Assert.Equal(["21", "33"], page.FindAll("output").Select(x => x.TextContent));
        Assert.Equal(2, page.FindAll("[aria-label='More moves']").Count);
    }

    [Fact]
    public void ClearAndPasteReplacesTheExampleAndInvalidatesOldAnswers()
    {
        var page = Render<Day02Page>();
        page.Find(".stats button").Click();
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Empty(page.FindAll("output"));

        page.Find("textarea").Input("  rb\r\nro\n");
        Assert.Contains("4 instructions", page.Find(".stats").TextContent);
        Assert.Empty(page.FindAll("output"));
        page.Find(".run").Click();
        Assert.Equal(["13", "19"], page.FindAll("output").Select(x => x.TextContent));

        page.Find("select").Change("obbvb");
        Assert.Equal(["16", "25"], page.FindAll("output").Select(x => x.TextContent));
    }

    [Fact]
    public void BadInputDoesNotLeaveStaleAnswersAndCanBeCorrected()
    {
        var page = Render<Day02Page>();
        page.Find("textarea").Input("b!g");
        page.Find(".run").Click();
        Assert.Contains("character 2", page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("output"));

        page.Find("textarea").Input("r");
        page.Find(".run").Click();
        Assert.Empty(page.FindAll("[role=alert]"));
        Assert.Equal(["6", "6"], page.FindAll("output").Select(x => x.TextContent));
    }
}
