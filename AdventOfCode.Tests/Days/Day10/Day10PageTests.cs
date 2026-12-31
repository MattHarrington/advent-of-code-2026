using AdventOfCode.Days.Day10;
using Microsoft.AspNetCore.Components.Forms;

namespace AdventOfCode.Tests.Days.Day10;

public class Day10PageTests : BunitContext
{
    [Fact]
    public void OpensWithTheExampleAndItsRegionalMinimums()
    {
        var page = Render<Day10Page>();
        Assert.Equal("Icy Expanse", page.Find("h1").TextContent);
        Assert.Equal(["48384", "11424"], page.FindAll("output").Select(item => item.TextContent));
        Assert.Equal(["28", "36", "48"], page.FindAll("[aria-labelledby=part-1] li").Select(item => item.TextContent));
        Assert.Equal(["21", "16", "34"], page.FindAll("[aria-labelledby=part-2] li").Select(item => item.TextContent));
        Assert.True(PuzzleDay.Get(10).Solved);
    }

    [Fact]
    public void EditingClearsTheAnswerAndUploadingReplacesAnInvalidMap()
    {
        var page = Render<Day10Page>();
        page.Find("textarea").Input("@#S");
        Assert.Empty(page.FindAll("output, .copy"));
        page.Find(".run").Click();
        Assert.Contains("Region 1", page.Find("[role=alert]").TextContent);

        var file = InputFileContent.CreateFromText("@.S\r\n\r\n@..S\r\n", "maps.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() => Assert.Equal(["6", "6"], page.FindAll("output").Select(item => item.TextContent)));
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".input-panel .actions button").Click();
        Assert.Equal(["48384", "11424"], page.FindAll("output").Select(item => item.TextContent));
    }

    [Fact]
    public void ImpossibleBroadcastKeepsThePartOneAnswer()
    {
        var page = Render<Day10Page>();
        page.Find("textarea").Input("@S#S@");
        page.Find(".run").Click();

        Assert.Equal("2", page.Find("output").TextContent);
        Assert.Contains("Region 1 has no broadcast sequence", page.Find("[aria-labelledby=part-2] .pending").TextContent);
    }
}
