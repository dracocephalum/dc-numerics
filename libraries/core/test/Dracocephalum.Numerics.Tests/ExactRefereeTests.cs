using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The referee itself, on sums whose exact value is known by how they
/// are made: what the other tests hold results to has to be right first.
/// </summary>
public class ExactRefereeTests
{
    [Fact]
    public void GetRelativeError_WhenTheSumIsExact_ShouldBeZero()
    {
        // Act
        var error = ExactReferee.GetRelativeError([1.5, -2.0, 0.25], [2.0, 0.5, 4.0], 3.0);

        // Assert
        error.ShouldBe(0);
    }

    [Fact]
    public void GetRelativeError_WhenASmallProductWasLost_ShouldBeThatProductOverTheSizes()
    {
        // Arrange: one, and a product of two to the minus sixtieth that
        // a double's sum with one cannot hold.
        var small = Math.ScaleB(1.0, -60);

        // Act
        var error = ExactReferee.GetRelativeError([1.0, 1.0], [1.0, small], 1.0);

        // Assert
        error.ShouldBe(small / (1.0 + small), small * 1e-12);
    }

    [Fact]
    public void GetRelativeError_WhenWhatWasComputedHasALesserPowerThanTheProducts_ShouldCountInIt()
    {
        // Arrange: the products are whole numbers, and what was computed
        // is one step of a double above their sum.
        var computed = Math.BitIncrement(1.0);

        // Act
        var error = ExactReferee.GetRelativeError([1.0], [1.0], computed);

        // Assert
        error.ShouldBe(Math.ScaleB(1.0, -52), 1e-27);
    }

    [Fact]
    public void GetRelativeError_WhenTheProductsCancel_ShouldBeAgainstTheirSizesAndNotTheirSum()
    {
        // Act: one and minus one, with two to the minus thirtieth computed.
        var error = ExactReferee.GetRelativeError([1.0, -1.0], [1.0, 1.0], Math.ScaleB(1.0, -30));

        // Assert
        error.ShouldBe(Math.ScaleB(1.0, -31), 1e-21);
    }

    [Fact]
    public void GetRelativeError_OfTheSmallestNumbersADoubleHolds_ShouldCountThemWhole()
    {
        // Act: three of the smallest, of which one was computed.
        var error = ExactReferee.GetRelativeError([double.Epsilon, 1.0], [1.0, 2 * double.Epsilon], double.Epsilon);

        // Assert
        error.ShouldBe(2.0 / 3.0, 1e-12);
    }

    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(1.0, double.PositiveInfinity)]
    public void GetRelativeError_WhenEveryProductIsZero_ShouldBeZeroOnlyForZero(double computed, double expected)
    {
        // Act
        var error = ExactReferee.GetRelativeError([0.0, -0.0, 3.0], [5.0, 0.0, 0.0], computed);

        // Assert
        error.ShouldBe(expected);
    }
}
