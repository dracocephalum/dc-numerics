using System.Numerics;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The gamma function in single precision against the routine it is
/// ported from, which is rounded correctly. The port is held to the
/// original on every number of single precision there is, by the porting
/// tool; what is here keeps it so: a fingerprint over many numbers of
/// each stretch, the numbers that are no ordinary case, the ten the
/// original keeps in a table, the flags, and whole numbers against the
/// product of the whole numbers below each.
/// </summary>
public class SpecialFunctionsFGammaTests
{
    [Theory]
    [InlineData(1UL, -42.0, 35.0, 0x8758f3e33159dd27UL)] // wherever gamma is neither past the largest number nor nothing
    [InlineData(2UL, -3.0, 4.0, 0x5d7b19be76adfb87UL)] // a few steps either side of the series
    [InlineData(3UL, 0.0, 1.0, 0x2df0872c374e0f7bUL)] // between nothing and one
    public void Gamma_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var state = (seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = SpecialFunctionsF.Gamma((float)(low + ((high - low) * DrawUnit(ref state))));
            fingerprint = (fingerprint ^ BitConverter.SingleToUInt32Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Fact]
    public void Gamma_WhenGivenFiftyThousandSmallNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave()
    {
        // Arrange: from two to the minus 140th to two to the minus 18th,
        // below which gamma is one over the number and a little, and past
        // where that is the largest number there is.
        var state = unchecked(7UL * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var exponent = -140 + (int)(DrawUnit(ref state) * 122);
            var size = MathF.ScaleB((float)(1 + DrawUnit(ref state)), exponent);
            var sut = SpecialFunctionsF.Gamma((Draw(ref state) & 1) == 0 ? size : -size);
            fingerprint = (fingerprint ^ BitConverter.SingleToUInt32Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(0x9cf490a37bdb98e7UL);
    }

    [Theory]
    [InlineData(0x00000000U, 0x7F800000U)] // nothing: infinity
    [InlineData(0x80000000U, 0xFF800000U)] // nothing, with its sign
    [InlineData(0x00000001U, 0x7F800000U)] // the least number there is
    [InlineData(0x00200000U, 0x7F800000U)] // two to the minus 128th
    [InlineData(0x80200000U, 0xFF800000U)]
    [InlineData(0x3F000000U, 0x3FE2DFC5U)] // a half: the square root of pi
    [InlineData(0x3F800000U, 0x3F800000U)] // one
    [InlineData(0x40000000U, 0x3F800000U)] // two
    [InlineData(0x41700000U, 0x51A261D9U)] // 15, the first whose gamma is not held in full
    [InlineData(0x420C2910U, 0x7F800000U)] // the least number whose gamma is past the largest
    [InlineData(0xBF800000U, 0x7FC00000U)] // a whole number below nothing
    [InlineData(0xC3480000U, 0x7FC00000U)] // minus 200, one too
    [InlineData(0xC22A0000U, 0x80000000U)] // minus 42.5: nothing, below it
    [InlineData(0xC22E0000U, 0x00000000U)] // minus 43.5: nothing
    [InlineData(0x7F800000U, 0x7F800000U)] // infinity
    [InlineData(0xFF800000U, 0x7FC00000U)] // the infinity below nothing
    [InlineData(0x7FC00000U, 0x7FC00000U)] // not a number
    [InlineData(0xFFC00001U, 0xFFC00001U)]
    [InlineData(0x7F800001U, 0x7FC00001U)] // a signaling one
    public void Gamma_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGives(uint number, uint expected)
    {
        // Act
        var sut = SpecialFunctionsF.Gamma(BitConverter.UInt32BitsToSingle(number));

        // Assert
        BitConverter.SingleToUInt32Bits(sut).ShouldBe(expected);
    }

    [Fact]
    public void Gamma_WhenTheNumberIsOneTheOriginalKeepsInATable_ShouldGiveWhatTheOriginalGives()
    {
        // Arrange: the ten numbers the original keeps in a table, and
        // what it gives of each when it rounds to nearest. Of three the
        // gamma worked out in double precision is too near half way
        // between two numbers to round, and the library keeps those; the
        // seven others are in the original's table for the other ways of
        // rounding, and one of them would be wrong here if it were read.
        ReadOnlySpan<uint> numbers = [668894889U, 669013109U, 3057381299U, 1014740336U, 1105757905U, 3228029303U, 3180976689U, 3210003546U, 1106147326U, 1065630308U];
        ReadOnlySpan<uint> expected = [1460879667U, 1460802065U, 3366869874U, 1115754184U, 1889110453U, 1048265350U, 3244261172U, 3235076726U, 1919529358U, 1065050908U];

        for (var index = 0; index < numbers.Length; index++)
        {
            // Act
            var sut = SpecialFunctionsF.Gamma(BitConverter.UInt32BitsToSingle(numbers[index]));

            // Assert
            BitConverter.SingleToUInt32Bits(sut).ShouldBe(expected[index], $"gamma of the number of bits {numbers[index]:X8}");
        }
    }

    [Fact]
    public void Gamma_WhenTheNumberIsWhole_ShouldGiveTheProductOfTheWholeNumbersBelowItRoundedOnce()
    {
        // Arrange: the products in whole numbers of any size, so with none
        // of the library's arithmetic. Gamma of 36 is past the largest
        // number there is.
        var product = BigInteger.One;

        for (var whole = 1; whole <= 35; whole++)
        {
            // Act
            var sut = SpecialFunctionsF.Gamma((float)whole);

            // Assert
            sut.ShouldBe(RoundOnce(product), $"gamma of {whole}");
            product *= whole;
        }
    }

    [Fact]
    public void Gamma_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull()
    {
        // Arrange
        var function = typeof(SpecialFunctionsF).GetMethod(nameof(SpecialFunctionsF.Gamma), [typeof(float)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0x3F800000U, (int)FloatingPointStatusFlags.None)] // of one, exact
    [InlineData(0x41600000U, (int)FloatingPointStatusFlags.None)] // of 14, the last whole number whose gamma is
    [InlineData(0x41700000U, (int)FloatingPointStatusFlags.Inexact)] // of 15
    [InlineData(0x3F000000U, (int)FloatingPointStatusFlags.Inexact)] // of a half
    [InlineData(0x35000000U, (int)FloatingPointStatusFlags.Inexact)] // of two to the minus 21st
    [InlineData(0x00000000U, (int)FloatingPointStatusFlags.DivideByZero)] // of nothing
    [InlineData(0x00000001U, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))] // of the least number there is
    [InlineData(0x420C2910U, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))] // past the largest
    [InlineData(0xC22A0000U, (int)(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact))] // of minus 42.5
    [InlineData(0xC21A0000U, (int)(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact))] // of minus 38.5, too small to hold in full
    [InlineData(0xBF800000U, (int)FloatingPointStatusFlags.Invalid)] // of a whole number below nothing
    [InlineData(0xFF800000U, (int)FloatingPointStatusFlags.Invalid)] // of the infinity below nothing
    [InlineData(0x7F800000U, (int)FloatingPointStatusFlags.None)] // of infinity
    [InlineData(0x7F800001U, (int)FloatingPointStatusFlags.Invalid)] // of a signaling value
    [InlineData(0x7FC00000U, (int)FloatingPointStatusFlags.None)] // of a quiet one
    public void Gamma_WhenToldWhereToTellFlags_ShouldRaiseThoseTheOriginalRaises(uint number, int expected)
    {
        // Arrange
        var flags = default(StickyFloatingPointStatusFlagSink);

        // Act
        _ = SpecialFunctionsF.Gamma(BitConverter.UInt32BitsToSingle(number), ref flags);

        // Assert
        ((int)flags.Value).ShouldBe(expected);
    }

    // The number of single precision nearest a whole number of any size,
    // a tie going to the one whose last bit is clear.
    private static float RoundOnce(BigInteger value)
    {
        var length = (int)value.GetBitLength();
        if (length <= 24)
        {
            return (float)(uint)value;
        }

        var shift = length - 24;
        var kept = (uint)(value >> shift);
        var rest = value & ((BigInteger.One << shift) - 1);
        var half = BigInteger.One << (shift - 1);
        if (rest > half || (rest == half && (kept & 1) == 1))
        {
            kept++;
        }

        return MathF.ScaleB((float)kept, shift);
    }

    private static double DrawUnit(ref ulong state) => (Draw(ref state) >> 11) * (1.0 / (1UL << 53));

    private static ulong Draw(ref ulong state)
    {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return state;
    }
}
