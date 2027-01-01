using AdventOfCode.Days.Day12;

namespace AdventOfCode.Tests.Days.Day12;

public class SolverTests
{
    [Fact]
    public void CountsEveryRoomDetourAndEverySeamAcrossNineTemplateLayers()
    {
        const string schematic = """
            Room "T":
            TT
            TT

            ##.##
            #####
            ..#..
            #...#
            ##.##
            """;

        // Each horizontal corridor crosses 2^9 rooms, taking six steps in each.
        Assert.Equal(512 * 6 + 511, Solver.SolvePart1(schematic));
    }

    [Fact]
    public void DoesNotJoinDoorwaysAtDifferentOffsets()
    {
        const string schematic = """
            Room "T":
            TX
            TX

            ##.##
            #####
            .....
            #####
            ##.##

            Room "X":
            XX
            XX

            ##.##
            .....
            #####
            #####
            ##.##
            """;

        var error = Assert.Throws<InvalidDataException>(() => Solver.SolvePart1(schematic));
        Assert.Contains("no route", error.Message);
    }
}
