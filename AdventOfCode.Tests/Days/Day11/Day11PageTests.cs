using AdventOfCode.Days.Day11;
using Microsoft.AspNetCore.Components.Forms;

namespace AdventOfCode.Tests.Days.Day11;

public class Day11PageTests : BunitContext
{
    [Fact]
    public void OpensWithTheOfficialExampleAndOnlyPartOne()
    {
        var page = Render<Day11Page>();
        Assert.Equal("Sprawling Warehouse", page.Find("h1").TextContent);
        Assert.Equal("3545", Assert.Single(page.FindAll("output")).TextContent);
        Assert.False(PuzzleDay.Get(11).Solved);
    }

    [Fact]
    public void EditingClearsTheAnswerAndUploadingReplacesAnInvalidProgram()
    {
        var page = Render<Day11Page>();
        page.Find("textarea").Input("acc = acc + 1\ninvalid");
        Assert.Empty(page.FindAll("output"));
        page.Find(".run").Click();
        Assert.Contains("Line 2", page.Find("[role=alert]").TextContent);

        var file = InputFileContent.CreateFromText("acc = acc + -3\r\nacc = 5000 - acc\r\n", "program.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() => Assert.Equal("2977", page.Find("output").TextContent));
        Assert.Empty(page.FindAll("[role=alert]"));

        page.Find(".input-panel .actions button").Click();
        Assert.Equal("3545", page.Find("output").TextContent);
    }
}
