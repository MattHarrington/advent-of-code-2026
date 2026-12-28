using AdventOfCode.Days.Day07;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Tests.Days.Day07;

public class Day07PageTests : BunitContext
{
    [Fact]
    public async Task CalendarOpensPartOneWithTheWorkedExample()
    {
        var app = Render<App>();
        var link = app.Find(".calendar a[href='/day/07']");
        Assert.Contains("Lava Flows", link.TextContent);
        Assert.DoesNotContain("solved", link.ClassList);
        var navigation = Services.GetRequiredService<NavigationManager>();
        await app.InvokeAsync(() => navigation.NavigateTo(link.GetAttribute("href")!));

        Assert.Equal("Lava Flows", app.Find("h1").TextContent);
        Assert.Equal("/", app.Find("header nav a").GetAttribute("href"));
        Assert.Equal("10185,13797", Assert.Single(app.FindAll("output")).TextContent);
        Assert.Contains("Used 7 of 8 instructions", app.Find(".display-summary").TextContent);
        Assert.Equal(["A", "B", "E", "D", "C", "F", "SHOVEL"], app.FindAll("tbody th").Select(th => th.TextContent));
        Assert.Equal(["10606,13707", "10623,13546", "10379,13888", "10501,13717", "10410,13777", "9960,13817", "10185,13797"],
            app.FindAll("td").Select(td => td.TextContent));
    }

    [Fact]
    public void PastedInstructionsCanRepeatUnrelatedNames()
    {
        var page = Render<Day07Page>();
        page.Find("textarea").Input("RIDGE is at 10,20\nSHOVEL is at 4,9\nRIDGE is at 5,6");
        page.Find(".run").Click();

        Assert.Empty(page.FindAll("[role=alert]"));
        Assert.Equal("4,9", page.Find("output").TextContent);
        Assert.Equal("Used 1 of 3 instructions", page.Find(".display-summary").TextContent);
    }

    [Fact]
    public void EditingClearsTheResultAndErrorsUntilTheNextRun()
    {
        var page = Render<Day07Page>();
        page.Find("textarea").Input("SHOVEL is +1,+2 from CAMP");
        Assert.Empty(page.FindAll("output, table, .copy"));
        page.Find(".run").Click();
        Assert.Contains("CAMP", page.Find("[role=alert]").TextContent);
        Assert.Equal("true", page.Find("textarea").GetAttribute("aria-invalid"));

        page.Find("textarea").Input("SHOVEL is +1,+2 from CAMP\nCAMP is at 2,-7");
        Assert.Empty(page.FindAll("[role=alert]"));
        page.Find(".run").Click();
        Assert.Equal("3,-5", page.Find("output").TextContent);

        JSInterop.SetupVoid("navigator.clipboard.writeText", "3,-5").SetVoidResult();
        page.Find("[aria-label='Copy Part 1 answer']").Click();
        Assert.Single(JSInterop.Invocations["navigator.clipboard.writeText"]);
    }

    [Fact]
    public void OpeningAFileSolvesAllLocationsButBoundsThePreview()
    {
        var page = Render<Day07Page>();
        var file = InputFileContent.CreateFromText("""
            A is at 0,0
            B is +1,+1 from A
            C is +1,+1 from B
            D is +1,+1 from C
            E is +1,+1 from D
            F is +1,+1 from E
            G is +1,+1 from F
            H is +1,+1 from G
            SHOVEL is +1,+1 from H
            """, "locations.txt");
        page.FindComponent<InputFile>().UploadFiles(file);
        page.WaitForAssertion(() => Assert.Equal("8,8", page.Find("output").TextContent));
        Assert.Equal(8, page.FindAll("tbody tr").Count);
        Assert.Equal("SHOVEL", page.Find("tbody tr:last-child th").TextContent);
        Assert.Contains("last 8", page.Find(".pending").TextContent);

        page.Find(".stats button:last-child").Click();
        Assert.Empty(page.FindAll("output, table"));
        Assert.Equal("", page.Find("textarea").GetAttribute("value"));
        page.Find(".stats button:first-child").Click();
        Assert.Equal("10185,13797", page.Find("output").TextContent);
    }
}
