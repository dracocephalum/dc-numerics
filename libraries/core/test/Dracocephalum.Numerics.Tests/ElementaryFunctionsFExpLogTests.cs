using System.Globalization;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The exponential and the natural logarithm in single precision against
/// the routines they are ported from, which are rounded correctly. The
/// ports are held to the originals on every number of single precision
/// there is, by the porting tool; what is here keeps it so: a fingerprint
/// over many numbers of each stretch a routine has a way of its own for,
/// the numbers that are no ordinary case with the flags each raises, and
/// numbers whose quick result is not the result, some of each way there
/// is of working one out again.
/// </summary>
public class ElementaryFunctionsFExpLogTests
{
    // A number, e raised to it and the flags that raises, its logarithm
    // and the flags that raises: 1 invalid, 2 divide by zero, 4 overflow,
    // 8 underflow, 16 inexact.
    private static readonly string[] Specials =
    [
        "00000000 3F800000 0 FF800000 2", // nothing
        "80000000 3F800000 0 FF800000 2", // nothing with its sign
        "00000001 3F800000 16 C2CE8ED0 16", // the least number there is
        "80000001 3F800000 16 7FC00000 1", // and below nothing
        "007FFFFF 3F800000 16 C2AEAC50 16", // the largest number too small to hold in full
        "00800000 3F800000 16 C2AEAC50 16", // the smallest number held in full
        "37C9C09E 3F8000CA 16 C12A2A5E 16", // the last number whose exponential is the first terms of the series
        "37C9C09F 3F8000CA 16 C12A2A5E 16", // and the first of the table
        "B7C9C09E 3F7FFE6D 16 7FC00000 1", // the same below nothing
        "B7C9C09F 3F7FFE6C 16 7FC00000 1",
        "3F000000 3FD3094C 16 BF317218 16", // a half
        "3F7FC000 402DCCDC 16 BA801003 16", // the last number not next to one, below it
        "3F7FC001 402DCCDC 16 BA800E02 16", // and the first that is
        "3F7FFFFF 402DF854 16 B3800000 16", // the number below one
        "3F800000 402DF854 16 00000000 0", // one, whose logarithm is nothing with nothing lost
        "3F800001 402DF856 16 33FFFFFF 16", // the number above one
        "3F801FFF 402E23D7 16 3A7FD807 16", // the last number next to one, above it
        "3F802000 402E23D8 16 3A7FE005 16", // and the first that is not
        "BF800000 3EBC5AB2 16 7FC00000 1", // minus one
        "40000000 40EC7326 16 3F317218 16", // two
        "402DF854 417277DA 16 3F7FFFFF 16", // the number nearest e
        "42B17217 7F7FFF84 16 408F895B 16", // the last number whose exponential can be held
        "42B17218 7F800000 20 408F895C 16", // and the first whose cannot
        "C2AEAC4F 00800026 16 7FC00000 1", // the last number whose exponential is held in full
        "C2AEAC50 007FFFE6 24 7FC00000 1", // and the first whose is not
        "C2CE8EC0 00000001 24 7FC00000 1", // the last number worked out as any other
        "C2CE8EC1 00000001 24 7FC00000 1", // and the first taken along the line
        "C2CFF1B4 00000001 24 7FC00000 1", // the last number whose exponential is the least number
        "C2CFF1B5 00000000 24 7FC00000 1", // and the first whose is nothing
        "7F7FFFFF 7F800000 20 42B17218 16", // the largest number there is
        "FF7FFFFF 00000000 24 7FC00000 1", // and below nothing
        "7F800000 7F800000 0 7F800000 0", // infinity
        "FF800000 00000000 0 7FC00000 1", // the infinity below nothing
        "7FC00000 7FC00000 0 7FC00000 0", // what is no number, quiet
        "7F800001 7FC00001 1 7FC00001 1", // and signaling
        "FFA00000 FFE00000 1 FFE00000 1", // and signaling below nothing
    ];

    [Theory]
    [InlineData(1UL, -87.0, 88.7, 0x86e0f5901c855937UL)]
    [InlineData(2UL, -104.0, -87.0, 0xe90da6860fcf1792UL)]
    [InlineData(3UL, -1.0, 1.0, 0x84621979c1f5795eUL)]
    public void Exp_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitsOf(ElementaryFunctionsF.Exp((float)(low + ((high - low) * DrawUnit(ref state)))))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -149, -16, 0xdeb68405bf61836fUL)]
    [InlineData(8UL, -16, 7, 0x267bd125e2ef4bf0UL)]
    public void Exp_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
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
            fingerprint = (fingerprint ^ BitsOf(ElementaryFunctionsF.Exp((Draw(ref state) & 1) != 0 ? -size : size))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(1UL, 0.5, 2.0, 0x045618262959ea72UL)]
    [InlineData(2UL, 0.0, 1000.0, 0x7bb0d45efb351df7UL)]
    [InlineData(3UL, 0.999, 1.001, 0x771a8eacec6c4bf2UL)]
    public void Log_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitsOf(ElementaryFunctionsF.Log((float)(low + ((high - low) * DrawUnit(ref state)))))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -149, -126, 0x3cce1166c0db3bc8UL)]
    [InlineData(8UL, -126, 127, 0x449b3fa844475aceUL)]
    public void Log_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Arrange: numbers above nothing whose sizes are spread evenly
        // between two powers of two, the first row's all too small to
        // hold in full.
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var exponent = leastPower + (int)(DrawUnit(ref state) * (mostPower - leastPower));
            var size = MathF.ScaleB((float)(1 + DrawUnit(ref state)), exponent);
            Draw(ref state);
            fingerprint = (fingerprint ^ BitsOf(ElementaryFunctionsF.Log(size))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Fact]
    public void ExpAndLog_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalsGiveAndRaiseTheirFlags()
    {
        foreach (var row in Specials)
        {
            // Arrange
            var parts = row.Split(' ');
            var x = BitConverter.UInt32BitsToSingle(uint.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            var expFlags = default(StickyFloatingPointStatusFlagSink);
            var logFlags = default(StickyFloatingPointStatusFlagSink);

            // Act
            var exp = ElementaryFunctionsF.Exp(x, ref expFlags);
            var log = ElementaryFunctionsF.Log(x, ref logFlags);

            // Assert: the functions a caller uses give the same numbers.
            BitsOf(exp).ToString("X8", CultureInfo.InvariantCulture).ShouldBe(parts[1], $"the exponential of {parts[0]}");
            ((int)expFlags.Value).ShouldBe(int.Parse(parts[2], CultureInfo.InvariantCulture), $"the flags of the exponential of {parts[0]}");
            BitsOf(log).ToString("X8", CultureInfo.InvariantCulture).ShouldBe(parts[3], $"the logarithm of {parts[0]}");
            ((int)logFlags.Value).ShouldBe(int.Parse(parts[4], CultureInfo.InvariantCulture), $"the flags of the logarithm of {parts[0]}");
            BitsOf(ElementaryFunctionsF.Exp(x)).ShouldBe(BitsOf(exp));
            BitsOf(ElementaryFunctionsF.Log(x)).ShouldBe(BitsOf(log));
        }
    }

    [Theory]
    [InlineData(0x38AD9E29U, 0x3F8002B6U)]
    [InlineData(0x3CA17987U, 0x3F828C4EU)]
    [InlineData(0x3E9DB28CU, 0x3FAE2B93U)]
    [InlineData(0x401BA322U, 0x41361349U)]
    [InlineData(0x419E6F3FU, 0x4DBE3A9FU)]
    [InlineData(0xBB3714E8U, 0x3F7F492CU)]
    [InlineData(0xBBD79DF5U, 0x3F7E522EU)]
    [InlineData(0xBD09C1A7U, 0x3F77888CU)]
    [InlineData(0xBE2D4DF3U, 0x3F58244EU)]
    [InlineData(0xBFAF4736U, 0x3E822F9BU)]
    [InlineData(0xC12BA848U, 0x37B7CA92U)]
    [InlineData(0xC2B0272AU, 0x003D12E3U)] // one whose result is too small to hold in full
    public void Exp_WhenTheQuickResultIsNotTheNearest_ShouldGiveTheNearest(uint number, uint expected)
    {
        // Arrange
        var x = BitConverter.UInt32BitsToSingle(number);

        // Act
        var result = ElementaryFunctionsF.Exp(x);

        // Assert
        BitsOf(result).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x00810E62U, 0xC2AEA81AU)]
    [InlineData(0x36A8B0E8U, 0xC14335B3U)]
    [InlineData(0x3E40B139U, 0xBFD5CEECU)]
    [InlineData(0x3F4B4C55U, 0xBE6C092AU)]
    [InlineData(0x3F78BD9EU, 0xBCEBA7B2U)]
    [InlineData(0x3F7F0BF2U, 0xBB74829FU)]
    [InlineData(0x3F80800CU, 0x3B7F983DU)]
    [InlineData(0x3F838AACU, 0x3CDF96B9U)]
    [InlineData(0x3FA0E656U, 0x3E6A3DC4U)]
    [InlineData(0x40AB545AU, 0x3FD6C3E1U)]
    [InlineData(0x481347E8U, 0x413EC7F1U)]
    [InlineData(0x7DE2B9CAU, 0x42AD0B3FU)]
    [InlineData(0x3F7FC008U, 0xBA7FFFFDU)] // next to one, where the longer polynomial is all
    [InlineData(0x3F7FC7B4U, 0xBA6148C6U)]
    [InlineData(0x3F7FD363U, 0xBA32838EU)]
    [InlineData(0x3F7FE5DEU, 0xB9D11AACU)]
    [InlineData(0x3F800DEFU, 0x39DEE3DFU)]
    [InlineData(0x3F801FB8U, 0x3A7DA095U)]
    public void Log_WhenTheQuickResultIsNotTheNearest_ShouldGiveTheNearest(uint number, uint expected)
    {
        // Arrange
        var x = BitConverter.UInt32BitsToSingle(number);

        // Act
        var result = ElementaryFunctionsF.Log(x);

        // Assert
        BitsOf(result).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x3C413D3AU, 0xC08E158FU)] // the five the closer sum alone rounds to the wrong side
    [InlineData(0x41178FEBU, 0x400FE5E7U)]
    [InlineData(0x4C5D65A5U, 0x418F034BU)]
    [InlineData(0x65D890D3U, 0x4254D1F9U)]
    [InlineData(0x6F31A8ECU, 0x42845A89U)]
    [InlineData(0x1F116AB8U, 0xC233B53EU)] // and the three it rounds to the right one
    [InlineData(0x4D604EBEU, 0x419A352CU)]
    [InlineData(0x66A8C860U, 0x42595E46U)]
    public void Log_WhenTheCloserSumLiesMidwayBetweenTwoNumbers_ShouldGiveTheNearest(uint number, uint expected)
    {
        // Arrange: the eight numbers there are whose closer sum a double
        // holds as midway between two numbers of single precision.
        var x = BitConverter.UInt32BitsToSingle(number);

        // Act
        var result = ElementaryFunctionsF.Log(x);

        // Assert
        BitsOf(result).ShouldBe(expected);
    }

    [Theory]
    [InlineData(nameof(ElementaryFunctionsF.Exp))]
    [InlineData(nameof(ElementaryFunctionsF.Log))]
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
