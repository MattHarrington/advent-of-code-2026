using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests;

public class CalendarTests : BunitContext
{
    [Fact]
    public void CalendarLinksToAllTwelveDaysInOrder()
    {
        var app = Render<App>();
        var links = app.FindAll(".calendar a");

        Assert.Equal(12, links.Count);
        for (var i = 0; i < links.Count; i++)
        {
            var day = (i + 1).ToString("D2");
            Assert.Equal($"/day/{day}", links[i].GetAttribute("href"));
            Assert.Contains($"Day {day}", links[i].TextContent);
            Assert.Equal($"day-icons.svg#day-{i + 1}", links[i].QuerySelector("use")?.GetAttribute("href"));
        }
    }

    [Fact]
    public void ProgressMatchesTheSolvedDays()
    {
        var app = Render<App>();
        var solved = app.FindAll(".calendar a.solved");

        Assert.Contains(solved, link => link.TextContent.Contains("Dusty Shed"));
        Assert.Contains(solved, link => link.TextContent.Contains("Fulminating Farmland"));
        Assert.Contains(solved, link => link.TextContent.Contains("Foggy Forest"));
        Assert.Contains(solved, link => link.TextContent.Contains("Perilous Pier"));
        Assert.Contains(solved, link => link.TextContent.Contains("Rhythmic Factory"));
        Assert.Contains(solved, link => link.TextContent.Contains("Obscured Airfield"));
        Assert.Contains(solved, link => link.TextContent.Contains("Lava Flows"));
        Assert.Contains($"{solved.Count} of 12 solved", app.Find(".progress").TextContent);
        Assert.Equal(solved.Count, app.FindAll(".segments .complete").Count);
    }

    [Theory]
    [InlineData("/day/00")]
    [InlineData("/day/13")]
    [InlineData("/day/unknown")]
    public void UnknownDaysOfferAWayBackToTheCalendar(string url)
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo(url);
        var app = Render<App>();

        Assert.Equal("Page not found", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("main a").GetAttribute("href"));
    }
}
