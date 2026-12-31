using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The sine against the routine it is ported from, which is rounded
/// correctly: a fingerprint of what the original gave over many numbers
/// made the same way here, of each size it has a way of its own for, and
/// what it gives of the numbers that are no ordinary case.
/// </summary>
public class ElementaryFunctionsSineTests
{
    [Theory]
    [InlineData(1UL, -10.0, 10.0, 0x4ca01a97806114c6UL)]
    [InlineData(2UL, -1e6, 1e6, 0x8754c3f674574412UL)]
    public void Sin_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var numbers = new Numbers(seed);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = ElementaryFunctions.Sin(numbers.Between(low, high));
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Fact]
    public void Sin_WhenGivenFiftyThousandNumbersOfEverySizeUpToTheLargest_ShouldGiveTheBitsTheOriginalGave()
    {
        // Arrange: from a million to ten to the three hundredth, which is
        // past where a number is brought down by the table.
        var numbers = new Numbers(3);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = ElementaryFunctions.Sin(numbers.AcrossMagnitudes(1e6, 1e300));
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(0x5ecb707f421537feUL);
    }

    [Theory]
    [InlineData(0x0000000000000000UL, 0x0000000000000000UL)] // nothing
    [InlineData(0x8000000000000000UL, 0x8000000000000000UL)] // nothing, with its sign
    [InlineData(0x7FF0000000000000UL, 0x7FF8000000000000UL)] // infinity
    [InlineData(0xFFF0000000000000UL, 0x7FF8000000000000UL)]
    [InlineData(0x7FF8000000000000UL, 0x7FF8000000000000UL)] // not a number
    [InlineData(0xFFF8000000000001UL, 0x7FF8000000000000UL)]
    [InlineData(0x7FF0000000000001UL, 0x7FF8000000000000UL)] // a signaling one
    public void Sin_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Act
        var sut = ElementaryFunctions.Sin(BitConverter.UInt64BitsToDouble(number));

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    // Numbers made the same way on every machine, and the way the original
    // was given them: a generator of whole numbers, and nothing of the
    // system's.
    private sealed class Numbers(ulong seed)
    {
        private ulong _state = (seed * 0x9E3779B97F4A7C15UL) | 1;

        public double Between(double low, double high) => low + ((high - low) * NextUnit());

        public double AcrossMagnitudes(double low, double high)
        {
            var lowExponent = Math.ILogB(low);
            var highExponent = Math.ILogB(high);
            var exponent = lowExponent + (int)(NextUnit() * (highExponent - lowExponent));
            var size = Math.ScaleB(1 + NextUnit(), exponent);
            return (Next() & 1) == 0 ? size : -size;
        }

        private double NextUnit() => (Next() >> 11) * (1.0 / (1UL << 53));

        private ulong Next()
        {
            _state ^= _state << 13;
            _state ^= _state >> 7;
            _state ^= _state << 17;
            return _state;
        }
    }
}
