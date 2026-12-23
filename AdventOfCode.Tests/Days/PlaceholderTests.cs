using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days;

// Each day inherits these checks until its own puzzle and solver tests replace them.
public abstract class PlaceholderTests<TPage>(int number) : BunitContext where TPage : IComponent
{
    [Fact]
    public async Task CalendarLinkOpensThisDaysPlaceholderAndReturnsHome()
    {
        var url = $"/day/{number:D2}";
        var navigation = Services.GetRequiredService<NavigationManager>();
        var app = Render<App>();
        var link = app.Find($".calendar a[href='{url}']");
        Assert.Contains("Coming soon", link.TextContent);

        await app.InvokeAsync(() => navigation.NavigateTo(link.GetAttribute("href")!));
        Assert.True(app.HasComponent<TPage>());
        Assert.Equal($"Day {number:D2}", app.Find("h1").TextContent);
        Assert.Contains("coming soon", app.Find("main p").TextContent);

        var home = app.Find("header nav a").GetAttribute("href");
        await app.InvokeAsync(() => navigation.NavigateTo(home!));
        Assert.True(app.HasComponent<Pages.Home>());
    }

    [Fact]
    public void NavigationReturnsToCalendarAndStaysWithinTheTwelveDays()
    {
        var page = Render<TPage>();
        Assert.Equal("/", page.Find("header nav a").GetAttribute("href"));
        Assert.Equal($"/day/{number - 1:D2}", page.Find("a[rel=prev]").GetAttribute("href"));
        if (number == 12)
            Assert.Empty(page.FindAll("a[rel=next]"));
        else
            Assert.Equal($"/day/{number + 1:D2}", page.Find("a[rel=next]").GetAttribute("href"));
    }
}
