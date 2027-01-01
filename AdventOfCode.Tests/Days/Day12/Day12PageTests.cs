using AdventOfCode.Days.Day12;
using Microsoft.AspNetCore.Components.Forms;

namespace AdventOfCode.Tests.Days.Day12;

public class Day12PageTests : BunitContext
{
    [Fact]
    public void OpensWithTheOfficialPartOneAnswer()
    {
        var page = Render<Day12Page>();
        Assert.Equal("Unfathomable Workshop", page.Find("h1").TextContent);
        Assert.Equal("19472200", Assert.Single(page.FindAll("output")).TextContent);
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
