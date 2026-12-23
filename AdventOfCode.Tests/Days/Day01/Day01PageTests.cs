using AdventOfCode.Days.Day01;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day01;

public class Day01PageTests : BunitContext
{
    [Fact]
    public void CalendarRouteLoadsOriginalAnswers()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("/day/01");
        var app = Render<App>();

        Assert.True(app.HasComponent<Day01Page>());
        Assert.Equal("ID Frequencies", app.Find("h1").TextContent);
        Assert.Contains("500 unique IDs", app.Find(".stats").TextContent);
        Assert.Equal(["39288496", "102181716"], app.FindAll("output").Select(x => x.TextContent));
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
    }

    [Fact]
    public void EditingClearsStaleResultsAndResetRestoresTheBundledInput()
    {
        var page = Render<Day01Page>();
        page.Find("textarea").Input("5\n2\n3\n7");
        Assert.Empty(page.FindAll("output"));

        page.Find(".run").Click();
        Assert.Equal(["30", "42"], page.FindAll("output").Select(x => x.TextContent));
        page.Find(".stats button").Click();
        Assert.Equal(["39288496", "102181716"], page.FindAll("output").Select(x => x.TextContent));
    }

    [Fact]
    public void InvalidInputShowsAnErrorUntilCorrected()
    {
        var page = Render<Day01Page>();
        page.Find("textarea").Input("1\ninvalid\n3");
        page.Find(".run").Click();
        Assert.Contains("Line 2", page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("output"));

        page.Find("textarea").Input("1\n2\n3");
        page.Find(".run").Click();
        Assert.Empty(page.FindAll("[role=alert]"));
        Assert.Equal("6", page.Find("output").TextContent);
    }

    [Fact]
    public void OpeningAFileRunsTheSolverImmediately()
    {
        var page = Render<Day01Page>();
        var file = InputFileContent.CreateFromText("7\r\n10\r\n2\r\n", "input.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() =>
            Assert.Equal(["140", "140"], page.FindAll("output").Select(x => x.TextContent)));
    }
}
