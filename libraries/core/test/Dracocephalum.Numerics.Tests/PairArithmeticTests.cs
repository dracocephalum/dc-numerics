using Dracocephalum.Numerics.Functions;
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AddPairsOfAnySize_WhenEitherHighPartIsTheLarger_ShouldGiveTheSameSum(bool isLargerFirst)
    {
        // Arrange: one and two to the 30th, whose sum a double holds, and
        // two low parts far below.
        var (smallHigh, smallLow) = (1.0, Math.ScaleB(1, -60));
        var (largeHigh, largeLow) = (Math.ScaleB(1, 30), Math.ScaleB(1, -61));

        // Act
        var high = isLargerFirst
            ? PairArithmetic.AddPairsOfAnySize(largeHigh, largeLow, smallHigh, smallLow, out var low)
            : PairArithmetic.AddPairsOfAnySize(smallHigh, smallLow, largeHigh, largeLow, out low);

        // Assert
        high.ShouldBe(Math.ScaleB(1, 30) + 1);
        low.ShouldBe(Math.ScaleB(1, -60) + Math.ScaleB(1, -61));
    }

    [Fact]
    public void AddPairsOfAnySize_WhenTheSumOfTheHighPartsLeavesSomethingOut_ShouldKeepItWhicheverIsTheLarger()
    {
        // Arrange: one and two to the 60th, whose sum no double holds: the
        // one is left out of the high part and is to be in the low.
        // Act
        var high = PairArithmetic.AddPairsOfAnySize(1.0, 0.0, Math.ScaleB(1, 60), 0.0, out var low);

        // Assert
        high.ShouldBe(Math.ScaleB(1, 60));
        low.ShouldBe(1.0);
    }

    [Fact]
    public void MultiplyPairByDouble_WhenTheProductWithTheHighPartIsNotExact_ShouldGiveWhatItLeftOutAndTheProductWithTheLow()
    {
        // Arrange: (1 + 2^-30) times (1 + 2^-31 + 2^-70).
        var x = 1 + Math.ScaleB(1, -30);
        var high = 1 + Math.ScaleB(1, -31);
        var low = Math.ScaleB(1, -70);

        // Act
        var productHigh = PairArithmetic.MultiplyPairByDouble(x, high, low, out var productLow);

        // Assert: the product of the two high parts is 1 + 2^-30 + 2^-31
        // + 2^-61, whose last term a double cannot hold beside the first.
        productHigh.ShouldBe(1 + Math.ScaleB(1, -30) + Math.ScaleB(1, -31));
        productLow.ShouldBe(Math.ScaleB(1, -61) + Math.ScaleB(1, -70) + Math.ScaleB(1, -100));
    }

    [Fact]
    public void Multiply_WhenTheProductIsNotExact_ShouldGiveWhatItLeftOut()
    {
        // Arrange: (1 + 2^-30) times (1 + 2^-31).
        var x = 1 + Math.ScaleB(1, -30);
        var y = 1 + Math.ScaleB(1, -31);

        // Act
        var high = PairArithmetic.Multiply(x, y, out var low);

        // Assert: the product is 1 + 2^-30 + 2^-31 + 2^-61, whose last
        // term a double cannot hold beside the first.
        high.ShouldBe(1 + Math.ScaleB(1, -30) + Math.ScaleB(1, -31));
        low.ShouldBe(Math.ScaleB(1, -61));
    }

    [Fact]
    public void MultiplyPairsInTurn_WhenBothHaveLowParts_ShouldAddEachCrossProductAndLeaveOutTheProductOfTheLowParts()
    {
        // Arrange: (1 + 2^-30 + 2^-70) times (1 + 2^-31 + 2^-80).
        var xh = 1 + Math.ScaleB(1, -30);
        var xl = Math.ScaleB(1, -70);
        var yh = 1 + Math.ScaleB(1, -31);
        var yl = Math.ScaleB(1, -80);

        // Act
        var high = PairArithmetic.MultiplyPairsInTurn(xh, xl, yh, yl, out var low);

        // Assert: what the product of the high parts left out, 2^-61; the
        // first's high part times the second's low, 2^-80 + 2^-110; and
        // the first's low times the second's high, 2^-70 + 2^-101. The
        // product of the two low parts, 2^-150, is not there.
        high.ShouldBe(1 + Math.ScaleB(1, -30) + Math.ScaleB(1, -31));
        low.ShouldBe(Math.ScaleB(1, -61) + Math.ScaleB(1, -70) + Math.ScaleB(1, -80) + Math.ScaleB(1, -101) + Math.ScaleB(1, -110));
    }

    [Fact]
    public void MultiplyPairsInFull_WhenBothHaveLowParts_ShouldKeepTheProductOfTheTwoLowParts()
    {
        // Arrange: (1 + 2^-30 + 2^-70) times (1 + 2^-31 + 2^-40 * 2^-31),
        // the second's low part 2^-71.
        var (xh, xl) = (1 + Math.ScaleB(1, -30), Math.ScaleB(1, -70));
        var (yh, yl) = (1 + Math.ScaleB(1, -31), Math.ScaleB(1, -71));

        // Act
        var high = PairArithmetic.MultiplyPairsInFull(xh, xl, yh, yl, out var low);

        // Assert: what the product of the high parts leaves out, 2^-61;
        // the two cross products, 2^-70 + 2^-101 and 2^-71 + 2^-101; and
        // the product of the low parts, 2^-141, which is below what the
        // low part holds beside the rest.
        high.ShouldBe(1 + Math.ScaleB(1, -30) + Math.ScaleB(1, -31));
        low.ShouldBe(Math.ScaleB(1, -61) + Math.ScaleB(1, -70) + Math.ScaleB(1, -71) + Math.ScaleB(1, -100));
    }

    [Fact]
    public void EvaluatePairs_WhenATermHasALowPart_ShouldCarryItThroughThePowers()
    {
        // Arrange: 1 + 2x + (3 + 2^-60)x^2 at two.
        ReadOnlySpan<double> terms = [1, 0, 2, 0, 3, Math.ScaleB(1, -60)];
        var low = 0.0;

        // Act
        var high = PairArithmetic.EvaluatePairs(2, terms, ref low);

        // Assert
        high.ShouldBe(17);
        low.ShouldBe(Math.ScaleB(1, -58));
    }

    [Fact]
    public void EvaluatePairs_WhenSomethingIsGivenForTheLastTerm_ShouldAddItToThatTerm()
    {
        // Arrange: 1 + (2 + 2^-60)x at four.
        ReadOnlySpan<double> terms = [1, 0, 2, 0];
        var low = Math.ScaleB(1, -60);

        // Act
        var high = PairArithmetic.EvaluatePairs(4, terms, ref low);

        // Assert
        high.ShouldBe(9);
        low.ShouldBe(Math.ScaleB(1, -58));
    }

    [Fact]
    public void EvaluatePairsAtPair_WhenTheNumberHasALowPart_ShouldCarryItIntoTheResult()
    {
        // Arrange: 8 + 2x at two and 2^-60.
        ReadOnlySpan<double> terms = [8, 0, 2, 0];
        var low = 0.0;

        // Act
        var high = PairArithmetic.EvaluatePairsAtPair(2, Math.ScaleB(1, -60), terms, ref low);

        // Assert
        high.ShouldBe(12);
        low.ShouldBe(Math.ScaleB(1, -59));
    }

    [Fact]
    public void EvaluatePairsOfLargerTerms_WhenATermHasALowPart_ShouldCarryItThroughThePowers()
    {
        // Arrange: 64 + 2x + (1 + 2^-60)x^2 at a half, each term larger
        // than what is added to it.
        ReadOnlySpan<double> terms = [64, 0, 2, 0, 1, Math.ScaleB(1, -60)];
        var low = 0.0;

        // Act
        var high = PairArithmetic.EvaluatePairsOfLargerTerms(0.5, terms, ref low);

        // Assert
        high.ShouldBe(65.25);
        low.ShouldBe(Math.ScaleB(1, -62));
    }
}
