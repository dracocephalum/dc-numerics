using System.Globalization;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The error function and its complement against the routines they are
/// ported from. Each row is a number and what the original C routine gave
/// for it, as bits, taken on either side of every place the routine
/// changes its formula, and is matched to the bit: the routines call the
/// library's own exponential, so nothing of the system's is in a result.
/// </summary>
public class SpecialFunctionsErrorFunctionTests
{
    // The number, erf of it and erfc of it, in double precision.
    private static readonly string[] Doubles =
    [
        "8000000000000001 8000000000000001 3FF0000000000000",
        "0000000000000001 0000000000000001 3FF0000000000000",
        "0000000000000000 0000000000000000 3FF0000000000000",
        "8000000000000000 8000000000000000 3FF0000000000000",
        "0000000000000001 0000000000000001 3FF0000000000000",
        "8000000000000001 8000000000000001 3FF0000000000000",
        "3C6FFFFFFFFFFFFF 3C720DD750429B6D 3FF0000000000000",
        "BC6FFFFFFFFFFFFF BC720DD750429B6D 3FF0000000000000",
        "3C70000000000000 3C720DD750429B6D 3FF0000000000000",
        "BC70000000000000 BC720DD750429B6D 3FF0000000000000",
        "3C70000000000001 3C720DD750429B6E 3FF0000000000000",
        "BC70000000000001 BC720DD750429B6E 3FF0000000000000",
        "3E2FFFFFFFFFFFFF 3E320DD750429B6C 3FEFFFFFFDBE4516",
        "BE2FFFFFFFFFFFFF BE320DD750429B6C 3FF000000120DD75",
        "3E30000000000000 3E320DD750429B6D 3FEFFFFFFDBE4516",
        "BE30000000000000 BE320DD750429B6D 3FF000000120DD75",
        "3E30000000000001 3E320DD750429B6E 3FEFFFFFFDBE4516",
        "BE30000000000001 BE320DD750429B6E 3FF000000120DD75",
        "3FCFFFFFFFFFFFFF 3FD1AF54E232D608 3FE728558EE694FC",
        "BFCFFFFFFFFFFFFF BFD1AF54E232D608 3FF46BD5388CB582",
        "3FD0000000000000 3FD1AF54E232D609 3FE728558EE694FC",
        "BFD0000000000000 BFD1AF54E232D609 3FF46BD5388CB582",
        "3FD0000000000001 3FD1AF54E232D60A 3FE728558EE694FB",
        "BFD0000000000001 BFD1AF54E232D60A 3FF46BD5388CB582",
        "3FEAFFFFFFFFFFFF 3FE88D1CD474A2E0 3FCDCB8CAE2D7481",
        "BFEAFFFFFFFFFFFF BFE88D1CD474A2E0 3FFC468E6A3A5170",
        "3FEB000000000000 3FE88D1CD474A2E0 3FCDCB8CAE2D747F",
        "BFEB000000000000 BFE88D1CD474A2E0 3FFC468E6A3A5170",
        "3FEB000000000001 3FE88D1CD474A2E1 3FCDCB8CAE2D747C",
        "BFEB000000000001 BFE88D1CD474A2E1 3FFC468E6A3A5170",
        "3FF3FFFFFFFFFFFF 3FED8865D98ABE00 3FB3BCD133AA1000",
        "BFF3FFFFFFFFFFFF BFED8865D98ABE00 3FFEC432ECC55F00",
        "3FF4000000000000 3FED8865D98ABE01 3FB3BCD133AA0FFC",
        "BFF4000000000000 BFED8865D98ABE01 3FFEC432ECC55F00",
        "3FF4000000000001 3FED8865D98ABE01 3FB3BCD133AA0FF8",
        "BFF4000000000001 BFED8865D98ABE01 3FFEC432ECC55F00",
        "4006DB6DB6DB6DB6 3FEFFF90322BB733 3F0BF37512335B03",
        "C006DB6DB6DB6DB6 BFEFFF90322BB733 3FFFFFC81915DB99",
        "4006DB6DB6DB6DB7 3FEFFF90322BB733 3F0BF37512335AEE",
        "C006DB6DB6DB6DB7 BFEFFF90322BB733 3FFFFFC81915DB99",
        "4006DB6DB6DB6DB8 3FEFFF90322BB733 3F0BF37512335AD9",
        "C006DB6DB6DB6DB8 BFEFFF90322BB733 3FFFFFC81915DB99",
        "4017FFFFFFFFFFFF 3FF0000000000000 3C78CF81557D2102",
        "C017FFFFFFFFFFFF BFF0000000000000 4000000000000000",
        "4018000000000000 3FF0000000000000 3C78CF81557D20B6",
        "C018000000000000 BFF0000000000000 4000000000000000",
        "4018000000000001 3FF0000000000000 3C78CF81557D206B",
        "C018000000000001 BFF0000000000000 4000000000000000",
        "403BFFFFFFFFFFFF 3FF0000000000000 0000000000000000",
        "C03BFFFFFFFFFFFF BFF0000000000000 4000000000000000",
        "403C000000000000 3FF0000000000000 0000000000000000",
        "C03C000000000000 BFF0000000000000 4000000000000000",
        "403C000000000001 3FF0000000000000 0000000000000000",
        "C03C000000000001 BFF0000000000000 4000000000000000",
        "3FE0000000000000 3FE0A7EF5C18EDD2 3FDEB02147CE245C",
        "3FF0000000000000 3FEAF767A741088B 3FC4226162FBDDD5",
        "4000000000000000 3FEFD9AE142795E3 3F7328F5EC350E67",
        "4012000000000000 3FEFFFFFFFE4FA30 3DEB05CFE2E99435",
        "4034000000000000 3FF0000000000000 1B8B54F244DF93DF",
        "0010000000000000 00120DD750429B6D 3FF0000000000000",
        "0000000000000000 0000000000000000 3FF0000000000000",
        "C008000000000000 BFEFFFD1AC4135F9 3FFFFFE8D6209AFD",
        "C03B000000000000 BFF0000000000000 4000000000000000",
    ];

    // The same in single precision, of the routines for single precision.
    private static readonly string[] Singles =
    [
        "80000001 80000001 3F800000",
        "00000001 00000001 3F800000",
        "00000000 00000000 3F800000",
        "80000000 80000000 3F800000",
        "00000001 00000001 3F800000",
        "80000001 80000001 3F800000",
        "337FFFFF 33906EBA 3F7FFFFF",
        "B37FFFFF B3906EBA 3F800001",
        "33800000 33906EBB 3F7FFFFF",
        "B3800000 B3906EBB 3F800001",
        "33800001 33906EBC 3F7FFFFF",
        "B3800001 B3906EBC 3F800001",
        "387FFFFF 38906EBA 3F7FFB7D",
        "B87FFFFF B8906EBA 3F800242",
        "38800000 38906EBA 3F7FFB7D",
        "B8800000 B8906EBA 3F800242",
        "38800001 38906EBC 3F7FFB7D",
        "B8800001 B8906EBC 3F800242",
        "3E7FFFFF 3E8D7AA7 3F3942AD",
        "BE7FFFFF BE8D7AA7 3FA35EAA",
        "3E800000 3E8D7AA7 3F3942AC",
        "BE800000 BE8D7AA7 3FA35EAA",
        "3E800001 3E8D7AA8 3F3942AC",
        "BE800001 BE8D7AA8 3FA35EAA",
        "3F57FFFF 3F4468E6 3E6E5C68",
        "BF57FFFF BF4468E6 3FE23473",
        "3F580000 3F4468E7 3E6E5C65",
        "BF580000 BF4468E7 3FE23473",
        "3F580001 3F4468E7 3E6E5C63",
        "BF580001 BF4468E7 3FE23474",
        "3F9FFFFF 3F6C432E 3D9DE68D",
        "BF9FFFFF BF6C432E 3FF62197",
        "3FA00000 3F6C432F 3D9DE68A",
        "BFA00000 BF6C432F 3FF62197",
        "3FA00001 3F6C432F 3D9DE686",
        "BFA00001 BF6C432F 3FF62198",
        "4036DB8B 3F7FFC82 385F9940",
        "C036DB8B BF7FFC82 3FFFFE41",
        "4036DB8C 3F7FFC82 385F992A",
        "C036DB8C BF7FFC82 3FFFFE41",
        "4036DB8D 3F7FFC82 385F9915",
        "C036DB8D BF7FFC82 3FFFFE41",
        "407FFFFF 3F800000 32846EFA",
        "C07FFFFF BF800000 40000000",
        "40800000 3F800000 32846EE9",
        "C0800000 BF800000 40000000",
        "40800001 3F800000 32846EC7",
        "C0800001 BF800000 40000000",
        "409FFFFF 3F800000 2BD86119",
        "C09FFFFF BF800000 40000000",
        "40A00000 3F800000 2BD860D4",
        "C0A00000 BF800000 40000000",
        "40A00001 3F800000 2BD8608F",
        "C0A00001 BF800000 40000000",
        "412FFFFF 3F800000 00000000",
        "C12FFFFF BF800000 40000000",
        "41300000 3F800000 00000000",
        "C1300000 BF800000 40000000",
        "41300001 3F800000 00000000",
        "C1300001 BF800000 40000000",
        "3F000000 3F053F7B 3EF5810A",
        "3F800000 3F57BB3D 3E21130B",
        "40000000 3F7ECD71 3B9947AF",
        "40600000 3F7FFFF4 35477955",
        "41100000 3F800000 030CC6A1",
        "00800000 00906EBB 3F800000",
        "00000000 00000000 3F800000",
        "C0400000 BF7FFE8D 3FFFFF47",
        "C1200000 BF800000 40000000",
    ];

    [Fact]
    public void ErfAndErfc_WhenInDoublePrecision_ShouldGiveWhatTheOriginalRoutinesGive()
    {
        foreach (var row in Doubles)
        {
            // Arrange
            var bits = row.Split(' ').Select(part => long.Parse(part, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToArray();
            var x = BitConverter.Int64BitsToDouble(bits[0]);

            // Act
            var erf = BitConverter.DoubleToInt64Bits(SpecialFunctions.Erf(x));
            var erfc = BitConverter.DoubleToInt64Bits(SpecialFunctions.Erfc(x));

            // Assert
            erf.ShouldBe(bits[1], $"erf of {x:R}");
            erfc.ShouldBe(bits[2], $"erfc of {x:R}");
        }
    }

    [Fact]
    public void ErfAndErfc_WhenInSinglePrecision_ShouldGiveWhatTheOriginalRoutinesGive()
    {
        foreach (var row in Singles)
        {
            // Arrange
            var bits = row.Split(' ').Select(part => int.Parse(part, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToArray();
            var x = BitConverter.Int32BitsToSingle(bits[0]);

            // Act
            var erf = BitConverter.SingleToInt32Bits(SpecialFunctionsF.Erf(x));
            var erfc = BitConverter.SingleToInt32Bits(SpecialFunctionsF.Erfc(x));

            // Assert
            erf.ShouldBe(bits[1], $"erf of {x:R}");
            erfc.ShouldBe(bits[2], $"erfc of {x:R}");
        }
    }

    [Fact]
    public void ErfAndErfc_WhenGivenWhatIsNotANumber_ShouldGiveWhatIsNotANumber()
    {
        // Act & Assert
        double.IsNaN(SpecialFunctions.Erf(double.NaN)).ShouldBeTrue();
        double.IsNaN(SpecialFunctions.Erfc(double.NaN)).ShouldBeTrue();
        float.IsNaN(SpecialFunctionsF.Erf(float.NaN)).ShouldBeTrue();
        float.IsNaN(SpecialFunctionsF.Erfc(float.NaN)).ShouldBeTrue();
    }

    [Fact]
    public void ErfAndErfc_WhenGivenAnInfinity_ShouldGiveTheirLimits()
    {
        // Act & Assert
        SpecialFunctions.Erf(double.PositiveInfinity).ShouldBe(1.0);
        SpecialFunctions.Erf(double.NegativeInfinity).ShouldBe(-1.0);
        SpecialFunctions.Erfc(double.PositiveInfinity).ShouldBe(0.0);
        SpecialFunctions.Erfc(double.NegativeInfinity).ShouldBe(2.0);
        SpecialFunctionsF.Erf(float.PositiveInfinity).ShouldBe(1.0F);
        SpecialFunctionsF.Erf(float.NegativeInfinity).ShouldBe(-1.0F);
        SpecialFunctionsF.Erfc(float.PositiveInfinity).ShouldBe(0.0F);
        SpecialFunctionsF.Erfc(float.NegativeInfinity).ShouldBe(2.0F);
    }

    [Fact]
    public void Erf_WhenGivenNothingWithASign_ShouldKeepTheSign()
    {
        // Act
        var result = SpecialFunctions.Erf(-0.0);

        // Assert
        double.IsNegative(result).ShouldBeTrue();
        result.ShouldBe(0.0);
    }
}
