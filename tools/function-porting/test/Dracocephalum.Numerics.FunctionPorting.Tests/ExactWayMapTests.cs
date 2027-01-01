#if CHECKED
using Shouldly;

namespace Dracocephalum.Numerics.FunctionPorting.Tests;

/// <summary>
/// The drawing of how often the sine and the cosine take their exact
/// way: a share is the share of the numbers given, and the drawing has a
/// line for each size.
/// </summary>
public class ExactWayMapTests
{
    [Fact]
    public void GiveShare_WhenTheNumbersAreSpreadEvenly_ShouldGiveAFewInAThousand()
    {
        // Arrange
        const int Count = 20000;

        // Act
        var share = ExactWayMap.GiveShare(Count, (_, unit, _) => (unit * 20) - 10);

        // Assert: some are so near half way between two doubles that no
        // quick way settles them, and only some.
        share.ShouldBeInRange(0.0005, 0.01);
    }

    [Fact]
    public void GiveShare_WhenEveryNumberIsNothing_ShouldGiveNone()
    {
        // Arrange: the sine and the cosine of nothing are given outright.
        const int Count = 1000;

        // Act
        var share = ExactWayMap.GiveShare(Count, (_, _, _) => 0.0);

        // Assert
        share.ShouldBe(0);
    }

    [Fact]
    public void Draw_WhenAskedForTheMap_ShouldGiveALineForEachSizeWithNoShareOverOneInFifty()
    {
        // Arrange
        const int Count = 2000;

        // Act
        var lines = ExactWayMap.Draw(Count);

        // Assert: the heading and the distances, thirteen sizes by
        // distance, a heading, and twelve sizes of numbers spread evenly;
        // and nowhere a ridge, which would be fifty in a hundred.
        lines.Count.ShouldBe(2 + 13 + 1 + 12);
        var shares = lines.Skip(2).SelectMany(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1))
            .Where(word => double.TryParse(word, System.Globalization.CultureInfo.InvariantCulture, out _))
            .Select(word => double.Parse(word, System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
        shares.Length.ShouldBeGreaterThan(80);
        shares.ShouldAllBe(share => share <= 2.5);
    }
}
#endif
