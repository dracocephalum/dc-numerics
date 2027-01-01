using System.Globalization;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The exponential against the routines it is ported from. Each row is a
/// number and what the original C routine gave for it, as bits, taken on
/// either side of every place the routine changes what it does, and is
/// matched to the bit.
/// </summary>
public class ElementaryFunctionsExponentialTests
{
    // The number and e raised to it, in double precision.
    private static readonly string[] Doubles =
    [
        "8000000000000001 3FF0000000000000",
        "8000000000000000 3FF0000000000000",
        "0000000000000001 3FF0000000000000",
        "8000000000000001 3FF0000000000000",
        "0000000000000000 3FF0000000000000",
        "0000000000000001 3FF0000000000000",
        "BE30000000000001 3FEFFFFFFE000000",
        "BE30000000000000 3FEFFFFFFE000000",
        "BE2FFFFFFFFFFFFF 3FEFFFFFFE000000",
        "3E2FFFFFFFFFFFFF 3FF0000001000000",
        "3E30000000000000 3FF0000001000000",
        "3E30000000000001 3FF0000001000000",
        "BFD62E42FEFA39F0 3FE6A09E667F3BCC",
        "BFD62E42FEFA39EF 3FE6A09E667F3BCC",
        "BFD62E42FEFA39EE 3FE6A09E667F3BCD",
        "3FD62E42FEFA39EE 3FF6A09E667F3BCC",
        "3FD62E42FEFA39EF 3FF6A09E667F3BCC",
        "3FD62E42FEFA39F0 3FF6A09E667F3BCD",
        "BFF0A2B23F3BAB74 3FD6A09E667F3BCC",
        "BFF0A2B23F3BAB73 3FD6A09E667F3BCD",
        "BFF0A2B23F3BAB72 3FD6A09E667F3BCE",
        "3FF0A2B23F3BAB72 4006A09E667F3BCA",
        "3FF0A2B23F3BAB73 4006A09E667F3BCC",
        "3FF0A2B23F3BAB74 4006A09E667F3BCE",
        "C0862E42FEFA39F0 0003FFFFFFFFFF9B",
        "C0862E42FEFA39EF 000400000000001B",
        "C0862E42FEFA39EE 000400000000009B",
        "40862E42FEFA39EE 7FEFFFFFFFFFFB2A",
        "40862E42FEFA39EF 7FEFFFFFFFFFFF2A",
        "40862E42FEFA39F0 7FF0000000000000",
        "C0874910D52D3052 0000000000000000",
        "C0874910D52D3051 0000000000000001",
        "C0874910D52D3050 0000000000000001",
        "40874910D52D3050 7FF0000000000000",
        "40874910D52D3051 7FF0000000000000",
        "40874910D52D3052 7FF0000000000000",
        "C086232BDD7ABCD3 000FFFFFFFFFFE7C",
        "C086232BDD7ABCD2 001000000000007C",
        "C086232BDD7ABCD1 001000000000027C",
        "4086232BDD7ABCD1 7FCFFFFFFFFFFB09",
        "4086232BDD7ABCD2 7FCFFFFFFFFFFF09",
        "4086232BDD7ABCD3 7FD0000000000184",
        "BFF0000000000001 3FD78B56362CEF36",
        "BFF0000000000000 3FD78B56362CEF38",
        "BFEFFFFFFFFFFFFF 3FD78B56362CEF38",
        "3FEFFFFFFFFFFFFF 4005BF0A8B145769",
        "3FF0000000000000 4005BF0A8B14576A",
        "3FF0000000000001 4005BF0A8B14576B",
        "BFE0000000000001 3FE368B2FC6F9609",
        "BFE0000000000000 3FE368B2FC6F960A",
        "BFDFFFFFFFFFFFFF 3FE368B2FC6F960A",
        "3FDFFFFFFFFFFFFF 3FFA61298E1E069C",
        "3FE0000000000000 3FFA61298E1E069C",
        "3FE0000000000001 3FFA61298E1E069C",
        "C059000000000001 36EA8C1F14E2AEF2",
        "C059000000000000 36EA8C1F14E2AF5D",
        "C058FFFFFFFFFFFF 36EA8C1F14E2AFC7",
        "4058FFFFFFFFFFFF 48F3494A9B171BA8",
        "4059000000000000 48F3494A9B171BF5",
        "4059000000000001 48F3494A9B171C42",
        "C087440000000000 0000000000000001",
        "C086300000000000 00033802FD28B3C3",
        "40862C0000000000 7FE81E9B4B52D0C9",
    ];

    // The same in single precision, of the routine for single precision.
    private static readonly string[] Singles =
    [
        "80000001 3F800000",
        "80000000 3F800000",
        "00000001 3F800000",
        "80000001 3F800000",
        "00000000 3F800000",
        "00000001 3F800000",
        "B8800001 3F7FFC00",
        "B8800000 3F7FFC00",
        "B87FFFFF 3F7FFC00",
        "387FFFFF 3F800200",
        "38800000 3F800200",
        "38800001 3F800200",
        "BEB17219 3F3504F3",
        "BEB17218 3F3504F3",
        "BEB17217 3F3504F4",
        "3EB17217 3FB504F3",
        "3EB17218 3FB504F3",
        "3EB17219 3FB504F4",
        "BF851593 3EB504F2",
        "BF851592 3EB504F3",
        "BF851591 3EB504F4",
        "3F851591 403504F2",
        "3F851592 403504F3",
        "3F851593 403504F4",
        "C2B17181 00200971",
        "C2B17180 00200981",
        "C2B1717F 00200991",
        "42B1717F 7F7FB390",
        "42B17180 7F7FB40F",
        "42B17181 7F7FB48F",
        "C2CFF1B6 00000000",
        "C2CFF1B5 00000000",
        "C2CFF1B4 00000001",
        "42CFF1B4 7F800000",
        "42CFF1B5 7F800000",
        "42CFF1B6 7F800000",
        "C2AEAC50 007FFFE6",
        "C2AEAC4F 00800026",
        "C2AEAC4E 00800066",
        "42AEAC4E 7E7FFF34",
        "42AEAC4F 7E7FFFB4",
        "42AEAC50 7E80001A",
        "BF800001 3EBC5AB0",
        "BF800000 3EBC5AB2",
        "BF7FFFFF 3EBC5AB2",
        "3F7FFFFF 402DF854",
        "3F800000 402DF854",
        "3F800001 402DF856",
        "BF000001 3F1B4597",
        "BF000000 3F1B4598",
        "BEFFFFFF 3F1B4598",
        "3EFFFFFF 3FD3094C",
        "3F000000 3FD3094C",
        "3F000001 3FD3094D",
        "C1F00001 29D2B6EC",
        "C1F00000 29D2B706",
        "C1EFFFFF 29D2B720",
        "41EFFFFF 551B8225",
        "41F00000 551B8238",
        "41F00001 551B824C",
        "C2CF0000 00000001",
        "C2B40000 0008EC28",
        "42B10000 7F4CDCC4",
    ];

    [Fact]
    public void Exp_WhenInDoublePrecision_ShouldGiveWhatTheOriginalRoutineGives()
    {
        foreach (var row in Doubles)
        {
            // Arrange
            var bits = row.Split(' ').Select(part => long.Parse(part, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToArray();
            var x = BitConverter.Int64BitsToDouble(bits[0]);

            // Act
            var result = BitConverter.DoubleToInt64Bits(ElementaryFunctions.Exp(x));

            // Assert
            result.ShouldBe(bits[1], $"exp of {x:R}");
        }
    }

    [Fact]
    public void Exp_WhenInSinglePrecision_ShouldGiveWhatTheOriginalRoutineGives()
    {
        foreach (var row in Singles)
        {
            // Arrange
            var bits = row.Split(' ').Select(part => int.Parse(part, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToArray();
            var x = BitConverter.Int32BitsToSingle(bits[0]);

            // Act
            var result = BitConverter.SingleToInt32Bits(ElementaryFunctionsF.Exp(x));

            // Assert
            result.ShouldBe(bits[1], $"exp of {x:R}");
        }
    }

    [Fact]
    public void Exp_WhenGivenWhatIsNotANumberOrAnInfinity_ShouldGiveNotANumberOrItsLimit()
    {
        // Act & Assert
        double.IsNaN(ElementaryFunctions.Exp(double.NaN)).ShouldBeTrue();
        ElementaryFunctions.Exp(double.PositiveInfinity).ShouldBe(double.PositiveInfinity);
        ElementaryFunctions.Exp(double.NegativeInfinity).ShouldBe(0.0);
        float.IsNaN(ElementaryFunctionsF.Exp(float.NaN)).ShouldBeTrue();
        ElementaryFunctionsF.Exp(float.PositiveInfinity).ShouldBe(float.PositiveInfinity);
        ElementaryFunctionsF.Exp(float.NegativeInfinity).ShouldBe(0.0F);
    }

    [Fact]
    public void Exp_WhenTheResultIsTooLargeOrTooSmallToHold_ShouldGiveInfinityOrNothing()
    {
        // Act & Assert
        ElementaryFunctions.Exp(710.0).ShouldBe(double.PositiveInfinity);
        ElementaryFunctions.Exp(-746.0).ShouldBe(0.0);
        ElementaryFunctionsF.Exp(89.0F).ShouldBe(float.PositiveInfinity);
        ElementaryFunctionsF.Exp(-104.0F).ShouldBe(0.0F);
    }
}
