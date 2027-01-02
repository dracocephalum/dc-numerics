using System.Numerics;
using Dracocephalum.Numerics.Functions;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The logarithm in two doubles and in three, which the gamma function
/// and its logarithm work in: held against the platform's logarithm to
/// as many digits as that has, and against itself, the three doubles
/// against the two and a power of two against its exponent times the
/// logarithm of two. The functions that use it are held to their
/// originals to the bit, which holds it further.
/// </summary>
public class PairLogarithmTests
{
    [Theory]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(0.001)]
    [InlineData(123456.789)]
    [InlineData(1e300)]
    [InlineData(1e-300)]
    [InlineData(5e-324)] // the least number there is, which has no exponent of its own
    [InlineData(2.2250738585072009e-308)] // and the largest such
    public void Give_WhenGivenANumberAboveNothing_ShouldGiveItsLogarithmInTwoDoubles(double x)
    {
        // Act
        var (high, low) = PairLogarithm.Give(x);

        // Assert: the two together are the logarithm, as far as the
        // platform's has it; the low part is small beside the high one,
        // and need not be below its last place.
        (high + low).ShouldBe(Math.Log(x), Math.Max(Math.Abs(Math.Log(x)) * 4e-16, 1e-300));
        Math.Abs(low).ShouldBeLessThanOrEqualTo(Math.Max(Math.Abs(high) * 1e-6, 1e-6));
    }

    [Theory]
    [InlineData(1.5)]
    [InlineData(0.001)]
    [InlineData(123456.789)]
    [InlineData(1e-300)]
    [InlineData(5e-324)]
    public void GiveInThree_WhenGivenANumberAboveNothing_ShouldAgreeWithTheTwoDoublesAsFarAsTheyGo(double x)
    {
        // Arrange
        var (high, low) = PairLogarithm.Give(x);

        // Act
        var (exact, middle, least) = PairLogarithm.GiveInThree(x);

        // Assert: the two sums are one number to the seventy bits and
        // more that the quick one is good for, and the third double is
        // far below the first.
        var difference = (exact - high) + (middle - low);
        Math.Abs(difference).ShouldBeLessThan(Math.Abs(exact) * Math.ScaleB(1, -70));
        Math.Abs(least).ShouldBeLessThan(Math.Abs(exact) * Math.ScaleB(1, -100));
    }

    [Fact]
    public void GiveInThree_WhenTheNumberIsAPowerOfTwo_ShouldGiveItsExponentTimesTheLogarithmOfTwo()
    {
        // Arrange: the logarithm of two to 160 bits, as whole numbers of
        // two to the minus 200th, from its series in whole numbers alone:
        // twice the sum of one over an odd number times three to it.
        var logOfTwo = BigInteger.Zero;
        var power = (BigInteger.One << 201) / 3;
        for (var odd = 1; odd < 260; odd += 2)
        {
            logOfTwo += power / odd;
            power /= 9;
        }

        // Act
        var (high, middle, low) = PairLogarithm.GiveInThree(1024.0);

        // Assert: ten times that, to within two to the minus 130th.
        var given = (new BigInteger(Math.ScaleB(high, 200)) + new BigInteger(Math.ScaleB(middle, 200))) + new BigInteger(Math.ScaleB(low, 200));
        BigInteger.Abs(given - (10 * logOfTwo)).ShouldBeLessThan(BigInteger.One << 70);
    }
}
