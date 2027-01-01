using AdventOfCode.Days.Day12;
using Microsoft.AspNetCore.Components.Forms;

namespace AdventOfCode.Tests.Days.Day12;

public class Day12PageTests : BunitContext
{
    [Fact]
    public void OpensWithTheOfficialPartOneAnswerAndExplainsTheFinalStar()
    {
        var page = Render<Day12Page>();
        Assert.Equal("Unfathomable Workshop", page.Find("h1").TextContent);
        Assert.Equal("19472200", Assert.Single(page.FindAll("output")).TextContent);
        var finale = page.Find("[aria-labelledby=part-2]");
        Assert.Contains("other 23 stars", finale.TextContent);
        Assert.Equal("https://adventofcode.com/2026/day/12", finale.QuerySelector("a")?.GetAttribute("href"));
        Assert.True(PuzzleDay.Get(12).Solved);
    }

    [Fact]
    public void EditingClearsTheAnswerAndAFileCanReplaceAnInvalidSchematic()
    {
        var page = Render<Day12Page>();
        page.Find("textarea").Input("Room \"T\":\nX\n.");
        Assert.Empty(page.FindAll("output"));
        page.Find(".run").Click();
        Assert.Contains("undefined room \"X\"", page.Find("[role=alert]").TextContent);

        var file = InputFileContent.CreateFromText("Room \"T\":\r\nT\r\n.\r\n", "schematic.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() => Assert.Equal("0", page.Find("output").TextContent));
        Assert.Empty(page.FindAll("[role=alert]"));
    }
}
