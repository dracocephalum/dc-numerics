using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The logarithm of the gamma function in single precision against the
/// routine it is ported from, which is rounded correctly. The port is
/// held to the original on every number of single precision there is, by
/// the porting tool; what is here keeps it so: a fingerprint over many
/// numbers of each stretch, the numbers that are no ordinary case with
/// the sign of gamma, the numbers the original keeps in a table, the
/// sign against that of the gamma function, and the flags.
/// </summary>
public class SpecialFunctionsFLogGammaTests
{
    [Theory]
    [InlineData(1UL, -0.66, 0.66, 0xa7364165c0dd9706UL)] // below the first border
    [InlineData(2UL, 0.66, 3.4, 0xce050a20d88eb798UL)] // between the borders, where the noughts at one and at two are
    [InlineData(3UL, 3.4, 1000.0, 0xac0ddc454c7feb8cUL)] // past the second border
    [InlineData(4UL, -3.4, -0.66, 0xc597b6c62ecf123dUL)] // below nothing, next to the three noughts among others
    [InlineData(5UL, -1000.0, -3.4, 0x4a1bb2e35f5e3d10UL)] // far out below nothing
    public void LogGamma_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitsOf(SpecialFunctionsF.LogGamma((float)(low + ((high - low) * DrawUnit(ref state)))))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -140, -1, 0xff685849c1a1ccabUL)]
    [InlineData(8UL, 10, 126, 0xd040e927c5abffd4UL)]
    public void LogGamma_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Arrange: numbers of either sign whose sizes are spread evenly
        // between two powers of two.
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var exponent = leastPower + (int)(DrawUnit(ref state) * (mostPower - leastPower));
            var size = MathF.ScaleB((float)(1 + DrawUnit(ref state)), exponent);
            fingerprint = (fingerprint ^ BitsOf(SpecialFunctionsF.LogGamma((Draw(ref state) & 1) == 0 ? size : -size))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x401ceccbU, 0x401d95caU, 0x58e4319c09c84f28UL)] // 43,268 numbers about the first
    [InlineData(0x402f95c2U, 0x40301b93U, 0x593cfcb4e294ec25UL)] // 34,262 about the second
    [InlineData(0x40492009U, 0x404940efU, 0x1bf6569f168e024dUL)] // 8,427 about the third
    public void LogGamma_WhenGivenEveryNumberNextToANoughtBelowMinusTwo_ShouldGiveTheBitsTheOriginalGave(uint above, uint below, ulong expected)
    {
        // Arrange: the function is nothing at three numbers between minus
        // two and a little below minus three, and next to each it is a
        // series about that number. The numbers are every one the series
        // is used for, by the bits of their sizes, and two past each end,
        // so that where the series begins and ends is held too.
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var bits = above - 2; bits <= below + 2; bits++)
        {
            fingerprint = (fingerprint ^ BitsOf(SpecialFunctionsF.LogGamma(BitConverter.UInt32BitsToSingle(bits | 0x80000000U)))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x00000000U, 0x7F800000U, 1)] // nothing: infinity
    [InlineData(0x80000000U, 0x7F800000U, -1)] // nothing, with its sign
    [InlineData(0x00000001U, 0x42CE8ED0U, 1)] // the least number there is
    [InlineData(0x3F000000U, 0x3F128682U, 1)] // a half: half the logarithm of pi
    [InlineData(0x3F800000U, 0x00000000U, 1)] // one: nothing
    [InlineData(0x40000000U, 0x00000000U, 1)] // two: nothing
    [InlineData(0x40400000U, 0x3F317218U, 1)] // three: the logarithm of two
    [InlineData(0x41200000U, 0x414CD449U, 1)] // ten
    [InlineData(0xBF000000U, 0x3FA1FC4DU, -1)] // minus a half, where gamma is below nothing
    [InlineData(0xBFC00000U, 0x3F5C2C0BU, 1)] // minus one and a half, where it is above
    [InlineData(0xC0200000U, 0xBD665FD0U, -1)] // minus two and a half
    [InlineData(0xBF800000U, 0x7F800000U, 1)] // a whole number below nothing, whose sign is given as one
    [InlineData(0xC2C80000U, 0x7F800000U, 1)] // another
    [InlineData(0x7C44AF8EU, 0x7F800000U, 1)] // the least number whose result is past the largest
    [InlineData(0x7C44AF8DU, 0x7F7FFFFEU, 1)] // and the one below it
    [InlineData(0x7F7FFFFFU, 0x7F800000U, 1)] // the largest number there is
    [InlineData(0xFF7FFFFFU, 0x7F800000U, 1)] // which below nothing is whole
    [InlineData(0x7F800000U, 0x7F800000U, 1)] // infinity
    [InlineData(0xFF800000U, 0x7F800000U, 1)] // the infinity below nothing
    [InlineData(0x7FC00000U, 0x7FC00000U, 1)] // not a number
    [InlineData(0x7F800001U, 0x7FC00001U, 1)] // a signaling value that is no number
    public void LogGammaWithSign_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGivesAndTheSignOfGamma(uint number, uint expected, int expectedSign)
    {
        // Arrange
        var x = BitConverter.UInt32BitsToSingle(number);

        // Act
        var (sut, sign) = SpecialFunctionsF.LogGammaWithSign(x);

        // Assert: the function alone gives the same number.
        BitConverter.SingleToUInt32Bits(sut).ShouldBe(expected);
        sign.ShouldBe(expectedSign);
        BitConverter.SingleToUInt32Bits(SpecialFunctionsF.LogGamma(x)).ShouldBe(expected);
    }

    [Theory]
    [InlineData(-0.5f, -1)]
    [InlineData(-1.5f, 1)]
    [InlineData(-2.5f, -1)]
    [InlineData(-3.5f, 1)]
    [InlineData(-30.25f, -1)]
    [InlineData(-31.25f, 1)]
    [InlineData(0.25f, 1)]
    [InlineData(30.25f, 1)]
    public void LogGammaWithSign_WhenTheNumberIsBelowNothing_ShouldGiveASignThatTurnsWithEachWholeNumber(float x, int expected)
    {
        // Act
        var (logarithm, sign) = SpecialFunctionsF.LogGammaWithSign(x);

        // Assert: the sign is that of the gamma function, and the
        // logarithm that of its size.
        sign.ShouldBe(expected);
        Math.Sign(SpecialFunctionsF.Gamma(x)).ShouldBe(expected);
        ((double)logarithm).ShouldBe(Math.Log(Math.Abs(SpecialFunctions.Gamma((double)x))), 1e-5);
    }

    [Fact]
    public void LogGamma_WhenTheNumberIsOneTheOriginalKeepsInATable_ShouldGiveWhatTheOriginalGives()
    {
        // Arrange: the 27 numbers the original keeps in a table, and what
        // it gives of each when it rounds to nearest. Of three the result
        // worked out in double precision is too near half way between two
        // numbers to round, and the library keeps those; the others are
        // in the original's table for the other ways of rounding.
        ReadOnlySpan<uint> numbers =
        [
            460749311U, 512247085U, 718489054U, 971964035U, 998003626U, 1111919449U, 1150996231U, 1179915542U, 1186030371U, 1329566912U, 1347563346U, 1711055007U, 1903058389U, 2007783028U, 2034491128U, 2182276531U, 2608232959U, 2659730733U, 2809826887U, 2859216383U, 2879504186U, 2966876874U, 2967566368U, 3224110607U, 3241470740U, 3274783139U, 3338133841U,
        ];
        ReadOnlySpan<uint> expected =
        [
            1112000301U, 1110883724U, 1105519476U, 1089875412U, 1085396577U, 1125066151U, 1173149313U, 1205977115U, 1212693215U, 1366959267U, 1385360990U, 1758375258U, 1954425785U, 2060396467U, 2087858903U, 1118453026U, 1112000301U, 1110883724U, 1107635093U, 1105824457U, 1104932705U, 1101149529U, 1101124475U, 3182150627U, 3246872085U, 3292107183U, 3364951774U,
        ];

        for (var index = 0; index < numbers.Length; index++)
        {
            // Act
            var sut = SpecialFunctionsF.LogGamma(BitConverter.UInt32BitsToSingle(numbers[index]));

            // Assert
            BitConverter.SingleToUInt32Bits(sut).ShouldBe(expected[index], $"the number of bits {numbers[index]:X8}");
        }
    }

    [Theory]
    [InlineData(nameof(SpecialFunctionsF.LogGamma))]
    [InlineData(nameof(SpecialFunctionsF.LogGammaWithSign))]
    public void Functions_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull(string name)
    {
        // Arrange
        var function = typeof(SpecialFunctionsF).GetMethod(name, [typeof(float)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0x3F800000U, (int)FloatingPointStatusFlags.None)] // of one, exact
    [InlineData(0x40000000U, (int)FloatingPointStatusFlags.None)] // of two
    [InlineData(0x40400000U, (int)FloatingPointStatusFlags.Inexact)] // of three
    [InlineData(0x3F000000U, (int)FloatingPointStatusFlags.Inexact)] // of a half
    [InlineData(0xC0200000U, (int)FloatingPointStatusFlags.Inexact)] // of minus two and a half
    [InlineData(0x00000000U, (int)FloatingPointStatusFlags.DivideByZero)] // of nothing
    [InlineData(0xBF800000U, (int)FloatingPointStatusFlags.DivideByZero)] // of a whole number below nothing
    [InlineData(0x7C44AF8DU, (int)FloatingPointStatusFlags.Inexact)] // of the last number whose result is one
    [InlineData(0x7C44AF8EU, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))] // past it
    [InlineData(0x7F800000U, (int)FloatingPointStatusFlags.None)] // of infinity
    [InlineData(0x7F800001U, (int)FloatingPointStatusFlags.Invalid)] // of a signaling value
    [InlineData(0x7FC00000U, (int)FloatingPointStatusFlags.None)] // of a quiet one
    public void LogGamma_WhenToldWhereToTellFlags_ShouldRaiseThoseTheOriginalRaises(uint number, int expected)
    {
        // Arrange
        var flags = default(StickyFloatingPointStatusFlagSink);

        // Act
        _ = SpecialFunctionsF.LogGamma(BitConverter.UInt32BitsToSingle(number), out _, ref flags);

        // Assert
        ((int)flags.Value).ShouldBe(expected);
    }

    // The bits of a result, with one value for all that is no number.
    private static uint BitsOf(float value) => float.IsNaN(value) ? 0x7fc00000u : BitConverter.SingleToUInt32Bits(value);

    private static double DrawUnit(ref ulong state) => (Draw(ref state) >> 11) * (1.0 / (1UL << 53));

    private static ulong Draw(ref ulong state)
    {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return state;
    }
}
