using System.Globalization;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The error function and its complement in single precision against
/// the routines they are ported from, which are rounded correctly. The
/// port is held to the originals on every number of single precision
/// there is, by the porting tool; what is here keeps it so: a
/// fingerprint over many numbers of each stretch, and the numbers that
/// are no ordinary case with the flags each raises, among them the one
/// number the original keeps apart.
/// </summary>
public class SpecialFunctionsFErfTests
{
    // A number, its error function and the flags that raises, and its
    // complement and the flags that raises.
    private static readonly string[] Specials =
    [
        "00000000 00000000 0 3F800000 0", // nothing
        "80000000 80000000 0 3F800000 0", // nothing with its sign
        "00000001 00000001 24 3F800000 16", // the least number there is
        "80000001 80000001 24 3F800000 16", // and below nothing
        "00716FE2 00800000 24 3F800000 16", // the largest number whose error function is too small to hold in full
        "00716FE3 00800001 16 3F800000 16", // and the one past it
        "00800000 00906EBB 16 3F800000 16", // the smallest number held in full
        "3EDFFFFF 3EED840E 16 3F093DF9 16", // the last number of the polynomial about nothing
        "3EE00000 3EED840E 16 3F093DF9 16", // and the first of those about a sixteenth
        "3F000000 3F053F7B 16 3EF5810A 16", // a half
        "BF000000 BF053F7B 16 3FC29FBD 16", // minus a half
        "3F800000 3F57BB3D 16 3E21130B 16", // one
        "407AD444 3F7FFFFF 16 3300000C 16", // the last number whose error function is below one
        "407AD445 3F800000 16 32FFFFF8 16", // and the first where it is one
        "C07AD445 BF800000 16 40000000 16", // the same below nothing
        "C07547CA BF7FFFFF 16 3FFFFFFF 16", // the last number whose complement is below two
        "C07547CB BF7FFFFF 16 40000000 16", // and the first where it is two
        "32E2DFC4 32FFFFFF 16 3F800000 16", // the last number above nothing whose complement is one
        "32E2DFC5 33000000 16 3F7FFFFF 16", // and the first where it is less
        "B2E2DFC4 B2FFFFFF 16 3F800000 16", // the same below nothing
        "B2E2DFC5 B3000000 16 3F800000 16", // where it is still one
        "B76C9F62 B7858000 16 3F800085 16", // the one number the double cannot settle
        "3DB80000 3DCF1082 16 3F661DF0 16", // the last number of the polynomial next to nothing
        "3DB80001 3DCF1083 16 3F661DF0 16", // and the first past it
        "40051000 3F7F291B 16 3B56E4B8 16", // the last number of the first stretch
        "40051001 3F7F291B 16 3B56E4A8 16", // and the first of the second
        "41131CDF 3F800000 16 00800083 16", // the last number whose complement is held in full
        "41131CE0 3F800000 16 007FFFEF 24", // and the first where it is not
        "4120DDFB 3F800000 16 00000001 24", // the last number whose complement is not nothing
        "4120DDFC 3F800000 16 00000000 24", // and the first where it is
        "7F7FFFFF 3F800000 16 00000000 24", // the largest number there is
        "FF7FFFFF BF800000 16 40000000 16", // and below nothing
        "7F800000 3F800000 0 00000000 0", // infinity
        "FF800000 BF800000 0 40000000 0", // the infinity below nothing
        "7FC00000 7FC00000 0 7FC00000 0", // what is no number, quiet
        "7F800001 7FC00001 1 7FC00001 1", // and signaling
        "FFA00000 FFE00000 1 FFE00000 1", // and signaling below nothing
    ];

    [Theory]
    [InlineData(1UL, -0.4375, 0.4375, 0x41a52236050ba9edUL)]
    [InlineData(2UL, 0.4375, 3.92, 0x4bb4966622d5bd15UL)]
    [InlineData(3UL, -3.92, -0.4375, 0x7879e8de57ecf673UL)]
    public void Erf_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Act
        var sut = FingerprintBetween(SpecialFunctionsF.Erf, seed, low, high);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(1UL, -3.84, -0.09, 0xe82b261bc39f6dafUL)]
    [InlineData(2UL, -0.09, 0.09, 0x27c7e141260214a3UL)]
    [InlineData(3UL, 0.09, 2.08, 0x568d16565d791ee0UL)]
    [InlineData(4UL, 2.08, 10.06, 0x6344707b0ca33118UL)]
    public void Erfc_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Act
        var sut = FingerprintBetween(SpecialFunctionsF.Erfc, seed, low, high);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -149, -2, 0xc335b48752dc2603UL)]
    public void Erf_WhenGivenFiftyThousandNumbersOfEverySmallSize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Act
        var sut = FingerprintOfSizes(SpecialFunctionsF.Erf, seed, leastPower, mostPower);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -149, -2, 0x0d7a415d7ea16b56UL)]
    public void Erfc_WhenGivenFiftyThousandNumbersOfEverySmallSize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Act
        var sut = FingerprintOfSizes(SpecialFunctionsF.Erfc, seed, leastPower, mostPower);

        // Assert
        sut.ShouldBe(expected);
    }

    [Fact]
    public void ErfAndErfc_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalsGiveAndRaiseTheirFlags()
    {
        foreach (var row in Specials)
        {
            // Arrange
            var parts = row.Split(' ');
            var x = BitConverter.UInt32BitsToSingle(uint.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            var erfFlags = default(StickyFloatingPointStatusFlagSink);
            var erfcFlags = default(StickyFloatingPointStatusFlagSink);

            // Act
            var erf = SpecialFunctionsF.Erf(x, ref erfFlags);
            var erfc = SpecialFunctionsF.Erfc(x, ref erfcFlags);

            // Assert: the functions a caller uses give the same numbers.
            BitConverter.SingleToUInt32Bits(erf).ToString("X8", CultureInfo.InvariantCulture).ShouldBe(parts[1], $"erf of {parts[0]}");
            ((int)erfFlags.Value).ShouldBe(int.Parse(parts[2], CultureInfo.InvariantCulture), $"the flags of erf of {parts[0]}");
            BitConverter.SingleToUInt32Bits(erfc).ToString("X8", CultureInfo.InvariantCulture).ShouldBe(parts[3], $"erfc of {parts[0]}");
            ((int)erfcFlags.Value).ShouldBe(int.Parse(parts[4], CultureInfo.InvariantCulture), $"the flags of erfc of {parts[0]}");
            BitConverter.SingleToUInt32Bits(SpecialFunctionsF.Erf(x)).ShouldBe(BitConverter.SingleToUInt32Bits(erf));
            BitConverter.SingleToUInt32Bits(SpecialFunctionsF.Erfc(x)).ShouldBe(BitConverter.SingleToUInt32Bits(erfc));
        }
    }

    [Theory]
    [InlineData(nameof(SpecialFunctionsF.Erf))]
    [InlineData(nameof(SpecialFunctionsF.Erfc))]
    public void Functions_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull(string name)
    {
        // Arrange
        var function = typeof(SpecialFunctionsF).GetMethod(name, [typeof(float)]);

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
