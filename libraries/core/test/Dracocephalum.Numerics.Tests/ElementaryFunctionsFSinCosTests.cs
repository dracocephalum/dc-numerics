using System.Globalization;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The sine and the cosine in single precision against the routines
/// they are ported from, which are rounded correctly. The port is held
/// to the originals on every number of single precision there is, by the
/// porting tool; what is here keeps it so: a fingerprint over many
/// numbers of each way a number is brought into range, and the numbers
/// that are no ordinary case with the flags each raises, among them
/// those the original keeps apart.
/// </summary>
public class ElementaryFunctionsFSinCosTests
{
    // A number, its sine and the flags that raises, and its cosine and
    // the flags that raises.
    private static readonly string[] Specials =
    [
        "00000000 00000000 0 3F800000 0", // nothing
        "80000000 80000000 0 3F800000 0", // nothing with its sign
        "00000001 00000001 24 3F800000 16", // the least number there is
        "007FFFFF 007FFFFF 24 3F800000 16", // the largest number too small to hold in full
        "00800000 00800000 16 3F800000 16", // the smallest number held in full
        "32FFFFFF 32FFFFFF 16 3F800000 16", // the last number whose sine is the number but for a little
        "33000000 33000000 16 3F800000 16", // and the first of the formula in single precision
        "397FFFFF 397FFFFF 16 3F800000 16", // the last number of that formula
        "39800000 39800000 16 3F800000 16", // and the first of the table and the polynomials
        "39FFFFFF 39FFFFFE 16 3F7FFFFE 16", // the last number whose cosine is one less half the square
        "3A000000 39FFFFFF 16 3F7FFFFE 16", // and the first past it
        "3F000000 3EF57744 16 3F60A940 16", // a half
        "BF000000 BEF57744 16 3F60A940 16", // minus a half
        "3FC90FDB 3F800000 16 B33BBD2E 16", // the number nearest a quarter turn
        "40490FDB B3BBBD2E 16 BF800000 16", // the number nearest a half turn
        "4116CBE3 3579990F 16 BF800000 16", // the last number the sine takes by one product
        "4116CBE4 B2CCDE2E 16 BF800000 16", // and the first it takes by two parts
        "41520C4A 3F085642 16 3F58ACE8 16", // the last number the cosine takes by one product
        "41520C4B 3F085650 16 3F58ACE0 16", // and the first it takes by two parts
        "4C800000 3ED76DD7 16 BF683C6D 16", // two to the 26th, the last of the two parts
        "4C800001 BF756FE7 16 BE918E4A 16", // and the first taken by its bits
        "46199998 BEB1FA5D 16 BF70090B 16", // the one number whose sine the double cannot settle
        "C6199998 3EB1FA5D 16 BF70090B 16", // and the same below nothing
        "3F3ADC51 3F2AB445 16 3F3EC70F 16", // a number the original keeps for the other ways of rounding
        "3FA7832A 3F7741B6 16 3E84AAC0 16", // another
        "4096CBE4 BF800000 16 324CDE2E 16", // another, of the cosine
        "5922AA80 BF587522 16 3F08AEBF 16", // a number whose cosine the double cannot settle
        "5AA4542C 3F5F5646 16 3EFA40A4 16", // another
        "5F18B878 3DAD60F7 16 3F7F14BB 16", // another
        "6115CB11 BE7CC1E1 16 3F78142F 16", // another
        "E115CB11 3E7CC1E1 16 3F78142F 16", // and the same below nothing
        "7F7FFFFF BF0599B3 16 3F5A5F96 16", // the largest number there is
        "FF7FFFFF 3F0599B3 16 3F5A5F96 16", // and below nothing
        "7F800000 7FC00000 1 7FC00000 1", // infinity
        "FF800000 7FC00000 1 7FC00000 1", // the infinity below nothing
        "7FC00000 7FC00000 0 7FC00000 0", // what is no number, quiet
        "7F800001 7FC00001 1 7FC00001 1", // and signaling
        "FFA00000 FFE00000 1 FFE00000 1", // and signaling below nothing
    ];

    [Theory]
    [InlineData(1UL, -9.4, 9.4, 0x08d485f940c6e83dUL)]
    [InlineData(2UL, 10.4, 60000000, 0x49c11885a1fc437fUL)]
    [InlineData(3UL, -60000000, -10.4, 0xd06f0c8787393fdcUL)]
    public void Sin_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Act
        var sut = FingerprintBetween(ElementaryFunctionsF.Sin, seed, low, high);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(1UL, -9.4, 9.4, 0x91209fb8c740d3dbUL)]
    [InlineData(2UL, 10.4, 60000000, 0x122aeba509970d18UL)]
    [InlineData(3UL, -60000000, -10.4, 0x50130c905da7a362UL)]
    public void Cos_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Act
        var sut = FingerprintBetween(ElementaryFunctionsF.Cos, seed, low, high);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -149, -10, 0xa608cf587066da90UL)]
    [InlineData(8UL, 26, 127, 0x2090fff9dff62970UL)]
    public void Sin_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Act
        var sut = FingerprintOfSizes(ElementaryFunctionsF.Sin, seed, leastPower, mostPower);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -149, -10, 0x84c3f734d4b56d74UL)]
    [InlineData(8UL, 26, 127, 0x773f19ac766e59a6UL)]
    public void Cos_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Act
        var sut = FingerprintOfSizes(ElementaryFunctionsF.Cos, seed, leastPower, mostPower);

        // Assert
        sut.ShouldBe(expected);
    }

    [Fact]
    public void SinAndCos_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalsGiveAndRaiseTheirFlags()
    {
        foreach (var row in Specials)
        {
            // Arrange
            var parts = row.Split(' ');
            var x = BitConverter.UInt32BitsToSingle(uint.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            var sinFlags = default(StickyFloatingPointStatusFlagSink);
            var cosFlags = default(StickyFloatingPointStatusFlagSink);

            // Act
            var sin = ElementaryFunctionsF.Sin(x, ref sinFlags);
            var cos = ElementaryFunctionsF.Cos(x, ref cosFlags);

            // Assert: the functions a caller uses give the same numbers.
            BitConverter.SingleToUInt32Bits(sin).ToString("X8", CultureInfo.InvariantCulture).ShouldBe(parts[1], $"the sine of {parts[0]}");
            ((int)sinFlags.Value).ShouldBe(int.Parse(parts[2], CultureInfo.InvariantCulture), $"the flags of the sine of {parts[0]}");
            BitConverter.SingleToUInt32Bits(cos).ToString("X8", CultureInfo.InvariantCulture).ShouldBe(parts[3], $"the cosine of {parts[0]}");
            ((int)cosFlags.Value).ShouldBe(int.Parse(parts[4], CultureInfo.InvariantCulture), $"the flags of the cosine of {parts[0]}");
            BitConverter.SingleToUInt32Bits(ElementaryFunctionsF.Sin(x)).ShouldBe(BitConverter.SingleToUInt32Bits(sin));
            BitConverter.SingleToUInt32Bits(ElementaryFunctionsF.Cos(x)).ShouldBe(BitConverter.SingleToUInt32Bits(cos));
        }
    }

    [Theory]
    [InlineData(nameof(ElementaryFunctionsF.Sin))]
    [InlineData(nameof(ElementaryFunctionsF.Cos))]
    public void Functions_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull(string name)
    {
        // Arrange
        var function = typeof(ElementaryFunctionsF).GetMethod(name, [typeof(float)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    private static ulong FingerprintBetween(Func<float, float> function, ulong seed, double low, double high)
    {
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitConverter.SingleToUInt32Bits(function((float)(low + ((high - low) * DrawUnit(ref state)))))) * 1099511628211UL;
        }

        return fingerprint;
    }

    // Numbers of either sign whose sizes are spread evenly between two
    // powers of two.
    private static ulong FingerprintOfSizes(Func<float, float> function, ulong seed, int leastPower, int mostPower)
    {
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;
        for (var index = 0; index < 50_000; index++)
        {
            var exponent = leastPower + (int)(DrawUnit(ref state) * (mostPower - leastPower));
            var size = MathF.ScaleB((float)(1 + DrawUnit(ref state)), exponent);
            fingerprint = (fingerprint ^ BitConverter.SingleToUInt32Bits(function((Draw(ref state) & 1) == 0 ? size : -size))) * 1099511628211UL;
        }

        return fingerprint;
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
