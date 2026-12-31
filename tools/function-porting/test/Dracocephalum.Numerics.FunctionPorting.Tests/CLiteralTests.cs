using Shouldly;

namespace Dracocephalum.Numerics.FunctionPorting.Tests;

/// <summary>
/// The reading of a number as C writes it and the writing of it as C#
/// reads it, each held to the bit.
/// </summary>
public class CLiteralTests
{
    [Theory]
    [InlineData("0x1p0", 0x3FF0000000000000UL)]
    [InlineData("0x1p-53", 0x3CA0000000000000UL)]
    [InlineData("-0x1.8p-2", 0xBFD8000000000000UL)]
    [InlineData("0x1.921fb54442d18p+1", 0x400921FB54442D18UL)]
    [InlineData("-0x1.921fb54442d18p-13", 0xBF2921FB54442D18UL)]
    [InlineData("0X1.8P1", 0x4008000000000000UL)]
    [InlineData("0x3p0", 0x4008000000000000UL)]
    [InlineData("0x0.8p1", 0x3FF0000000000000UL)]
    [InlineData("0x0p+0", 0x0000000000000000UL)]
    [InlineData("-0x0p+0", 0x8000000000000000UL)]
    [InlineData("0x1p-1074", 0x0000000000000001UL)]
    [InlineData("0x1.fffffffffffffp1023", 0x7FEFFFFFFFFFFFFFUL)]
    [InlineData("1.0", 0x3FF0000000000000UL)]
    [InlineData("-0.0", 0x8000000000000000UL)]
    [InlineData(" 0.5 ", 0x3FE0000000000000UL)]
    public void ReadDouble_WhenGivenALiteral_ShouldGiveItsBits(string text, ulong expected)
    {
        // Act
        var value = CLiteral.ReadDouble(text);

        // Assert
        BitConverter.DoubleToUInt64Bits(value).ShouldBe(expected);
    }

    [Theory]
    [InlineData("0x1.921fb54442d188p+1")]
    [InlineData("0x1p-1075")]
    [InlineData("0x1.8p-1074")]
    [InlineData("0x1p1024")]
    [InlineData("0x1.8")]
    [InlineData("pih")]
    public void ReadDouble_WhenADoubleCannotHoldItToTheBit_ShouldThrow(string text)
    {
        // Act
        Action act = () => CLiteral.ReadDouble(text);

        // Assert
        Should.Throw<FormatException>(act);
    }

    [Theory]
    [InlineData("0", 0UL)]
    [InlineData("43", 43UL)]
    [InlineData("0x28be60db9391054a", 0x28BE60DB9391054AUL)]
    [InlineData("0xffffffffffffffffull", 0xFFFFFFFFFFFFFFFFUL)]
    [InlineData("0x10UL", 16UL)]
    public void ReadUInt64_WhenGivenALiteral_ShouldGiveTheNumber(string text, ulong expected)
    {
        // Act
        var value = CLiteral.ReadUInt64(text);

        // Assert
        value.ShouldBe(expected);
    }

    [Theory]
    [InlineData("128")]
    [InlineData("-129")]
    [InlineData("0x80")]
    [InlineData("1.5")]
    public void ReadWhole_WhenTheTypeDoesNotHoldIt_ShouldThrow(string text)
    {
        // Act
        Action act = () => CLiteral.ReadWhole<sbyte>(text);

        // Assert
        Should.Throw<FormatException>(act);
    }

    [Theory]
    [InlineData(1.0, "1.0")]
    [InlineData(-0.0, "-0.0")]
    [InlineData(0.1, "0.1")]
    [InlineData(1e300, "1E+300")]
    [InlineData(-3.814697265625E-06, "-3.814697265625E-06")]
    public void WriteDouble_WhenGivenADouble_ShouldWriteTheShortestThatReadsBack(double value, string expected)
    {
        // Act
        var text = CLiteral.WriteDouble(value);

        // Assert
        text.ShouldBe(expected);
    }

    [Fact]
    public void WriteDouble_WhenGivenDoublesAcrossEveryMagnitude_ShouldReadBackToTheSameBits()
    {
        // Arrange
        var bits = 0x9E3779B97F4A7C15UL;
        var wrong = new List<ulong>();

        // Act
        for (var index = 0; index < 100_000; index++)
        {
            bits ^= bits << 13;
            bits ^= bits >> 7;
            bits ^= bits << 17;
            var value = BitConverter.UInt64BitsToDouble(bits);
            if (double.IsFinite(value) && BitConverter.DoubleToUInt64Bits(double.Parse(CLiteral.WriteDouble(value), System.Globalization.CultureInfo.InvariantCulture)) != bits)
            {
                wrong.Add(bits);
            }
        }

        // Assert
        wrong.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void WriteDouble_WhenGivenNoNumber_ShouldThrow(double value)
    {
        // Act
        Action act = () => CLiteral.WriteDouble(value);

        // Assert
        Should.Throw<ArgumentOutOfRangeException>(act);
    }
}
