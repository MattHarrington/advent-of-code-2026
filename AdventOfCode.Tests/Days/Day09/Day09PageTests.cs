using AdventOfCode.Days.Day09;
using Microsoft.AspNetCore.Components.Forms;

namespace AdventOfCode.Tests.Days.Day09;

public class Day09PageTests : BunitContext
{
    [Fact]
    public void OpensWithThePartOneExample()
    {
        var page = Render<Day09Page>();
        Assert.Equal("Peaceful Parlor", page.Find("h1").TextContent);
        Assert.Equal("/", page.Find("header nav a").GetAttribute("href"));
        Assert.Equal("290521", page.Find("output").TextContent);
        Assert.StartsWith("F-7#F7", page.Find("pre").TextContent);
        Assert.False(PuzzleDay.Get(9).Solved);
    }

    [Fact]
    public void EditingClearsResultsAndFileUploadRunsTheNewBoard()
    {
        var page = Render<Day09Page>();
        page.Find("textarea").Input("bad");
        Assert.Empty(page.FindAll("output, pre, .copy"));
        page.Find(".run").Click();
        Assert.Contains("Invalid tile", page.Find("[role=alert]").TextContent);

        var file = InputFileContent.CreateFromText("...\r\n.#.\r\n...\r\n", "board.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() => Assert.Equal("50104", page.Find("output").TextContent));
        Assert.Empty(page.FindAll("[role=alert]"));
    }
}
