using System.Globalization;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The tangent, and the sine and the cosine at once, in single precision
/// against the routines they are ported from, which are rounded
/// correctly. The ports are held to the originals on every number of
/// single precision there is, by the porting tool; what is here keeps it
/// so. Of the tangent: a fingerprint over many numbers of each way a
/// number is brought into range, and the numbers that are no ordinary
/// case with the flags each raises. Of the two at once: that they are
/// what the sine and the cosine give apart, which they are to be of
/// every number, each being the nearest.
/// </summary>
public class ElementaryFunctionsFTanTests
{
    // A number, its tangent and the flags that raises, and the flags the
    // sine and the cosine at once raise.
    private static readonly string[] Specials =
    [
        "00000000 00000000 0 0", // nothing
        "80000000 80000000 0 0", // nothing with its sign
        "00000001 00000001 24 24", // the least number there is
        "007FFFFF 007FFFFF 24 24", // the largest number too small to hold in full
        "00800000 00800000 16 16", // the smallest number held in full
        "32FFFFFF 32FFFFFF 16 16", // the last number whose tangent is the number but for a little
        "33000000 33000000 16 16", // and the first of the formula in single precision
        "397FFFFF 397FFFFF 16 16", // the last number of that formula
        "39800000 39800000 16 16", // and the first of the quotient
        "3F000000 3F0BDA7B 16 16", // a half
        "BF000000 BF0BDA7B 16 16", // minus a half
        "3F490FDB 3F800000 16 16", // the number nearest an eighth of a turn
        "3FC90FDB CBAE8A4A 16 16", // the number nearest a quarter turn, where the tangent is large
        "BFC90FDB 4BAE8A4A 16 16", // and the same below nothing
        "40490FDB 33BBBD2E 16 16", // the number nearest a half turn
        "4D7FFFFF 4001B4D2 16 16", // the last number below two to the 28th
        "4D800000 40BE9AFC 16 16", // two to the 28th, the first taken by its bits
        "3F8A1F62 3FEEFCFB 16 16", // a number the original keeps for the other ways of rounding
        "4D56D355 3E740182 16 16", // another
        "57D7B0ED 3EB068E4 16 16", // another
        "5980445E 3FE50F68 16 16", // another
        "63FC86FE 3F2CBFCE 16 16", // another
        "6A662711 C0799AC2 16 16", // another
        "EA662711 40799AC2 16 16", // and the same below nothing
        "6AD36709 BF62B097 16 16", // another
        "72B505BB BFF2150F 16 16", // another
        "7F7FFFFF BF1C9ECA 16 16", // the largest number there is
        "FF7FFFFF 3F1C9ECA 16 16", // and below nothing
        "7F800000 7FC00000 1 1", // infinity
        "FF800000 7FC00000 1 1", // the infinity below nothing
        "7FC00000 7FC00000 0 0", // what is no number, quiet
        "7F800001 7FC00001 1 1", // and signaling
        "FFA00000 FFE00000 1 1", // and signaling below nothing
    ];

    [Theory]
    [InlineData(1UL, -1.5, 1.5, 0x8a25f7c81de1837aUL)]
    [InlineData(2UL, 1.5, 200000000, 0xaa69a1d915fdd1d2UL)]
    [InlineData(3UL, -200000000, -1.5, 0x1e32fc2ab19a9a99UL)]
    public void Tan_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitConverter.SingleToUInt32Bits(ElementaryFunctionsF.Tan((float)(low + ((high - low) * DrawUnit(ref state)))))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -149, -10, 0xed22574f8bbb3c5dUL)]
    [InlineData(8UL, 28, 127, 0xd4a0ea222fd07884UL)]
    public void Tan_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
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
            fingerprint = (fingerprint ^ BitConverter.SingleToUInt32Bits(ElementaryFunctionsF.Tan((Draw(ref state) & 1) == 0 ? size : -size))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Fact]
    public void Tan_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGivesAndRaiseItsFlags()
    {
        foreach (var row in Specials)
        {
            // Arrange
            var parts = row.Split(' ');
            var x = BitConverter.UInt32BitsToSingle(uint.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            var flags = default(StickyFloatingPointStatusFlagSink);

            // Act
            var sut = ElementaryFunctionsF.Tan(x, ref flags);

            // Assert: the function a caller uses gives the same number.
            BitConverter.SingleToUInt32Bits(sut).ToString("X8", CultureInfo.InvariantCulture).ShouldBe(parts[1], $"the tangent of {parts[0]}");
            ((int)flags.Value).ShouldBe(int.Parse(parts[2], CultureInfo.InvariantCulture), $"the flags of the tangent of {parts[0]}");
            BitConverter.SingleToUInt32Bits(ElementaryFunctionsF.Tan(x)).ShouldBe(BitConverter.SingleToUInt32Bits(sut));
        }
    }

    [Fact]
    public void SinCos_WhenTheNumberIsNoOrdinaryOne_ShouldGiveTheSineAndTheCosineAndRaiseTheirFlags()
    {
        foreach (var row in Specials)
        {
            // Arrange
            var parts = row.Split(' ');
            var x = BitConverter.UInt32BitsToSingle(uint.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            var flags = default(StickyFloatingPointStatusFlagSink);

            // Act
            var (sin, cos) = ElementaryFunctionsF.SinCos(x, ref flags);

            // Assert
            BitsOf(sin).ShouldBe(BitsOf(ElementaryFunctionsF.Sin(x)), $"the sine of {parts[0]}");
            BitsOf(cos).ShouldBe(BitsOf(ElementaryFunctionsF.Cos(x)), $"the cosine of {parts[0]}");
            ((int)flags.Value).ShouldBe(int.Parse(parts[3], CultureInfo.InvariantCulture), $"the flags of the two of {parts[0]}");
        }
    }

    [Theory]
    [InlineData(0x46199998U)] // the one number below two to the 26th that is kept apart
    [InlineData(0xC6199998U)] // and the same below nothing
    [InlineData(0x5922AA80U)] // the three past it whose cosine the double cannot settle
    [InlineData(0x5F18B878U)]
    [InlineData(0x6115CB11U)]
    [InlineData(0xE115CB11U)]
    [InlineData(0x4096CBE4U)] // and the two the original keeps for the other ways of rounding
    [InlineData(0x5AA4542CU)]
    public void SinCos_WhenTheNumberIsOneTheOriginalKeepsApart_ShouldGiveTheSineAndTheCosine(uint number)
    {
        // Arrange
        var x = BitConverter.UInt32BitsToSingle(number);

        // Act
        var (sin, cos) = ElementaryFunctionsF.SinCos(x);

        // Assert
        BitsOf(sin).ShouldBe(BitsOf(ElementaryFunctionsF.Sin(x)));
        BitsOf(cos).ShouldBe(BitsOf(ElementaryFunctionsF.Cos(x)));
    }

    [Theory]
    [InlineData(1UL, -9.4, 9.4)]
    [InlineData(2UL, 9.4, 60000000.0)]
    [InlineData(3UL, -60000000.0, -9.4)]
    public void SinCos_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheSineAndTheCosineOfEach(ulong seed, double low, double high)
    {
        // Arrange
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;

        for (var index = 0; index < 50_000; index++)
        {
            var x = (float)(low + ((high - low) * DrawUnit(ref state)));

            // Act
            var (sin, cos) = ElementaryFunctionsF.SinCos(x);

            // Assert
            if (BitsOf(sin) != BitsOf(ElementaryFunctionsF.Sin(x)) || BitsOf(cos) != BitsOf(ElementaryFunctionsF.Cos(x)))
            {
                Assert.Fail($"The two at once of the number of bits {BitConverter.SingleToUInt32Bits(x):X8} are not its sine and its cosine.");
            }
        }
    }

    [Theory]
    [InlineData(7UL, -149, -10)]
    [InlineData(8UL, 26, 127)]
    public void SinCos_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheSineAndTheCosineOfEach(ulong seed, int leastPower, int mostPower)
    {
        // Arrange
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;

        for (var index = 0; index < 50_000; index++)
        {
            var exponent = leastPower + (int)(DrawUnit(ref state) * (mostPower - leastPower));
            var size = MathF.ScaleB((float)(1 + DrawUnit(ref state)), exponent);
            var x = (Draw(ref state) & 1) == 0 ? size : -size;

            // Act
            var (sin, cos) = ElementaryFunctionsF.SinCos(x);

            // Assert
            if (BitsOf(sin) != BitsOf(ElementaryFunctionsF.Sin(x)) || BitsOf(cos) != BitsOf(ElementaryFunctionsF.Cos(x)))
            {
                Assert.Fail($"The two at once of the number of bits {BitConverter.SingleToUInt32Bits(x):X8} are not its sine and its cosine.");
            }
        }
    }

    [Theory]
    [InlineData(nameof(ElementaryFunctionsF.Tan))]
    [InlineData(nameof(ElementaryFunctionsF.SinCos))]
    public void Functions_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull(string name)
    {
        // Arrange
        var function = typeof(ElementaryFunctionsF).GetMethod(name, [typeof(float)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    private static uint BitsOf(float value) => BitConverter.SingleToUInt32Bits(value);

    private static double DrawUnit(ref ulong state) => (Draw(ref state) >> 11) * (1.0 / (1UL << 53));

    private static ulong Draw(ref ulong state)
    {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return state;
    }
}
