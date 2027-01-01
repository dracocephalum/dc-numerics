using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The arithmetic of a number held as two doubles: each part of a result
/// against what the true sum or product is, in cases small enough to work
/// out by hand, where what a <see cref="double"/> leaves out is a known
/// power of two.
/// </summary>
public class PairArithmeticTests
{
    [Theory]
    [InlineData(1.0, -1, 1.5, 0.0)]
    [InlineData(1.0, -60, 1.0, 1.0)]
    [InlineData(-1.0, -60, -1.0, 1.0)]
    [InlineData(9007199254740992.0, 0, 9007199254740992.0, 1.0)]
    public void AddQuickly_WhenTheFirstIsTheLarger_ShouldGiveTheSumRoundedAndWhatItLeftOut(double x, int power, double expectedSum, double leftOut)
    {
        // Arrange: the smaller is a power of two, and what is left out is
        // none of it or all of it.
        var y = PowerOfTwo(power);
        var expectedError = leftOut * y;

        // Act
        var sut = PairArithmetic.AddQuickly(x, y, out var error);

        // Assert
        sut.ShouldBe(expectedSum);
        error.ShouldBe(expectedError);
    }

    [Theory]
    [InlineData(1.0, -60)]
    [InlineData(-1.0, -60)]
    [InlineData(3.0, -53)]
    [InlineData(0.0, -5)]
    public void Add_WhenEitherIsTheLarger_ShouldGiveTheSumRoundedAndWhatItLeftOut(double x, int power)
    {
        // Arrange: a number and a power of two, which is the smaller one
        // way round and the larger the other.
        var y = PowerOfTwo(power);
        var expectedSum = x + y;
        var expectedError = (decimal)x + (decimal)y - (decimal)expectedSum;

        // Act
        var sut = PairArithmetic.Add(x, y, out var error);
        var other = PairArithmetic.Add(y, x, out var otherError);

        // Assert: the same either way round, and the two together are the
        // sum exactly.
        sut.ShouldBe(expectedSum);
        other.ShouldBe(expectedSum);
        error.ShouldBe(otherError);
        ((decimal)error).ShouldBe(expectedError);
    }

    [Fact]
    public void AddPairs_WhenTheSumOfTheHighPartsLeavesSomethingOut_ShouldKeepItWithTheLowParts()
    {
        // Arrange: one and two to the minus 60th are more than a double
        // apart, so their sum is one and leaves the smaller out.
        var xh = 1.0;
        var xl = PowerOfTwo(-70);
        var yh = PowerOfTwo(-60);
        var yl = PowerOfTwo(-80);

        // Act
        var sut = PairArithmetic.AddPairs(xh, xl, yh, yl, out var low);

        // Assert
        sut.ShouldBe(1.0);
        low.ShouldBe(PowerOfTwo(-60) + PowerOfTwo(-70) + PowerOfTwo(-80));
    }

    [Fact]
    public void MultiplyPairs_WhenTheProductOfTheHighPartsIsNotExact_ShouldGiveWhatItLeftOutAndTheCrossProducts()
    {
        // Arrange: the square of one and two to the minus 30th is one,
        // two to the minus 29th and two to the minus 60th, of which a
        // double holds the first two.
        var xh = 1.0 + PowerOfTwo(-30);
        var xl = PowerOfTwo(-70);
        var ch = 1.0 + PowerOfTwo(-30);
        var cl = PowerOfTwo(-71);

        // Act
        var sut = PairArithmetic.MultiplyPairs(xh, xl, ch, cl, out var low);

        // Assert: the cross products are three times two to the minus
        // 71st and three times two to the minus 101st.
        sut.ShouldBe(1.0 + PowerOfTwo(-29));
        low.ShouldBe(PowerOfTwo(-60) + (3 * PowerOfTwo(-71)) + (3 * PowerOfTwo(-101)));
    }

    private static double PowerOfTwo(int power) => Math.ScaleB(1.0, power);
}
