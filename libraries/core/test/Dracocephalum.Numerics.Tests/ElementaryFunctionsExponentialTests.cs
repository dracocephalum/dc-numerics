using System.Globalization;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The exponential in double precision against the routine it is ported
/// from. Each row is a number and what the original C routine gave for
/// it, as bits, taken on either side of every place the routine changes
/// what it does, and is matched to the bit.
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
    public void Exp_WhenGivenWhatIsNotANumberOrAnInfinity_ShouldGiveNotANumberOrItsLimit()
    {
        // Act & Assert
        double.IsNaN(ElementaryFunctions.Exp(double.NaN)).ShouldBeTrue();
        ElementaryFunctions.Exp(double.PositiveInfinity).ShouldBe(double.PositiveInfinity);
        ElementaryFunctions.Exp(double.NegativeInfinity).ShouldBe(0.0);
    }

    [Fact]
    public void Exp_WhenTheResultIsTooLargeOrTooSmallToHold_ShouldGiveInfinityOrNothing()
    {
        // Act & Assert
        ElementaryFunctions.Exp(710.0).ShouldBe(double.PositiveInfinity);
        ElementaryFunctions.Exp(-746.0).ShouldBe(0.0);
    }
}
