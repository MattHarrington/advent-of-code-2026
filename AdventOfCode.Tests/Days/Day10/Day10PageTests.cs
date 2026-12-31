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
        Assert.Equal("48384", page.Find("output").TextContent);
        Assert.Equal(["28", "36", "48"], page.FindAll("ol li").Select(item => item.TextContent));
        Assert.False(PuzzleDay.Get(10).Solved);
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
        page.WaitForAssertion(() => Assert.Equal("6", page.Find("output").TextContent));
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".input-panel .actions button").Click();
        Assert.Equal("48384", page.Find("output").TextContent);
    }
}
