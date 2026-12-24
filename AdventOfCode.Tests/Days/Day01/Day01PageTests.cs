using AdventOfCode.Days.Day01;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day01;

public class Day01PageTests : BunitContext
{
    [Fact]
    public void CalendarRouteLoadsTheExampleAndBothAnswers()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("/day/01");
        var app = Render<App>();

        Assert.True(app.HasComponent<Day01Page>());
        Assert.Equal("ID Frequencies", app.Find("h1").TextContent);
        Assert.Equal("3\n3\n5\n2\n7\n2\n3\n5\n11\n13", app.Find("textarea").GetAttribute("value"));
        Assert.Contains("10 lines", app.Find(".stats").TextContent);
        Assert.Contains("6 unique IDs", app.Find(".stats").TextContent);
        Assert.Equal(["30", "1001"], app.FindAll("output").Select(x => x.TextContent));
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
    }

    [Fact]
    public void ClearAllowsPastingNewIdsAndResetRestoresTheExample()
    {
        var page = Render<Day01Page>();
        var example = page.Find("textarea").GetAttribute("value");
        page.FindAll(".stats button").Single(button => button.TextContent.Trim() == "Clear").Click();
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        Assert.Contains("0 lines", page.Find(".stats").TextContent);
        Assert.Empty(page.FindAll("output"));

        page.Find("textarea").Input("4\n5\n6\n7");
        page.Find(".run").Click();
        Assert.Equal(["120", "210"], page.FindAll("output").Select(x => x.TextContent));

        page.FindAll(".stats button").Single(button => button.TextContent.Trim() == "Reset").Click();
        Assert.Equal(example, page.Find("textarea").GetAttribute("value"));
        Assert.Equal(["30", "1001"], page.FindAll("output").Select(x => x.TextContent));
    }

    [Fact]
    public void InvalidInputShowsAnErrorUntilCorrected()
    {
        var page = Render<Day01Page>();
        page.Find("textarea").Input("1\ninvalid\n3");
        Assert.Empty(page.FindAll("output"));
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
