using AdventOfCode.Days.Day05;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day05;

public class Day05PageTests : BunitContext
{
    [Fact]
    public async Task CalendarOpensBothPartsWithTheWorkedExample()
    {
        var app = Render<App>();
        var link = app.Find(".calendar a[href='/day/05']");
        Assert.Contains("Rhythmic Factory", link.TextContent);
        Assert.Contains("solved", link.ClassList);
        var navigation = Services.GetRequiredService<NavigationManager>();
        await app.InvokeAsync(() => navigation.NavigateTo(link.GetAttribute("href")!));

        Assert.Equal("Rhythmic Factory", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
        Assert.Contains("6 buttons", app.Find(".stats").TextContent);
        Assert.Equal(["4268", "35332647"], app.FindAll("output").Select(answer => answer.TextContent));
        Assert.Equal("22 distinct values", app.Find(".display-summary").TextContent);
        Assert.Equal([1, 1, 4, 16], app.FindAll("dd").Select(group => group.QuerySelectorAll("span").Length));
        Assert.Equal("8040", app.Find("meter").GetAttribute("value"));
        Assert.Equal("10000", app.Find("meter").GetAttribute("max"));
    }

    [Fact]
    public void ClearingAndEditingRemoveTheAnswerAndItsBreakdown()
    {
        var page = Render<Day05Page>();
        page.Find(".stats button").Click();
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Empty(page.FindAll("output, dl, meter"));

        page.Find("textarea").Input("[1]\r\n[2][3]");
        page.Find(".run").Click();
        Assert.Equal("40 distinct values", page.Find(".display-summary").TextContent);
        Assert.Equal(["6198", "186180"], page.FindAll("output").Select(answer => answer.TextContent));
        Assert.Equal("121", page.Find("meter").GetAttribute("value"));
        Assert.Contains("+11 more", page.Find("dd:last-child").TextContent);

        page.Find("textarea").Input("[bksp]");
        Assert.Empty(page.FindAll("output, dl, meter"));
        page.Find(".run").Click();
        Assert.Equal(["0", "0"], page.FindAll("output").Select(answer => answer.TextContent));
        Assert.Equal("1", page.Find("meter").GetAttribute("value"));
        Assert.Equal("1 distinct value", page.Find(".display-summary").TextContent);
    }

    [Fact]
    public void InvalidInputCanBeCorrectedOrReplacedWithTheExample()
    {
        var page = Render<Day05Page>();
        page.Find("textarea").Input("[9] [?]");
        page.Find(".run").Click();
        Assert.Contains("character 5", page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("output, meter"));

        page.Find("textarea").Input("[0->8]");
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".run").Click();
        Assert.Equal(["8", "8"], page.FindAll("output").Select(answer => answer.TextContent));
        page.Find(".input-panel .row button").Click();
        Assert.Equal(["4268", "35332647"], page.FindAll("output").Select(answer => answer.TextContent));
    }
}
