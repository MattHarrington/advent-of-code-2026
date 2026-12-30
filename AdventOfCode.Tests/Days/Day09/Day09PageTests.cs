using AdventOfCode.Days.Day09;
using Microsoft.AspNetCore.Components.Forms;

namespace AdventOfCode.Tests.Days.Day09;

public class Day09PageTests : BunitContext
{
    [Fact]
    public void OpensWithBothExampleBoards()
    {
        var page = Render<Day09Page>();
        Assert.Equal("Peaceful Parlor", page.Find("h1").TextContent);
        Assert.Equal("/", page.Find("header nav a").GetAttribute("href"));
        Assert.Equal(["290521", "662985"], page.FindAll("output").Select(output => output.TextContent));
        Assert.Contains("L.....", page.FindAll("pre")[0].TextContent);
        Assert.Contains("L7|FJ|", page.FindAll("pre")[1].TextContent);
        Assert.True(PuzzleDay.Get(9).Solved);
    }

    [Fact]
    public void DisconnectedLoopsStillShowThePartOneAnswer()
    {
        var page = Render<Day09Page>();
        page.Find("textarea").Input("F7F7\nLJLJ");
        page.Find(".run").Click();
        Assert.Single(page.FindAll("output"));
        Assert.Contains("single closed loop", page.Find(".pending").TextContent);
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
        page.WaitForAssertion(() => Assert.Equal(["50104", "50104"], page.FindAll("output").Select(output => output.TextContent)));
        Assert.Empty(page.FindAll("[role=alert]"));
    }
}
