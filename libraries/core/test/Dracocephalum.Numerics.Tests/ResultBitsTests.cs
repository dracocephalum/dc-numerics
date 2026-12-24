using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// What the tests take for the same result: every bit, and of a value
/// that is no number every bit but its sign. A zero keeps its sign, and
/// a number is never taken for a value that is none.
/// </summary>
public class ResultBitsTests
{
    private static readonly double NoNumberOfTheOtherSign = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(double.NaN) ^ long.MinValue);

    [Fact]
    public void AreSame_OfTheSameBits_ShouldHold()
    {
        // Arrange
        double[] values = [1.5, -0.0, double.NaN, double.NegativeInfinity];

        // Act
        var areSame = ResultBits.AreSame<double>(values, [1.5, -0.0, double.NaN, double.NegativeInfinity]);

        // Assert
        areSame.ShouldBeTrue();
    }

    [Fact]
    public void AreSame_OfValuesThatAreNoNumbersAndDifferByTheirSign_ShouldHold()
    {
        // Arrange
        double[] actual = [1.5, NoNumberOfTheOtherSign, double.NaN];
        float[] singles = [BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(float.NaN) ^ int.MinValue)];

        // Act
        var areSame = ResultBits.AreSame<double>(actual, [1.5, double.NaN, NoNumberOfTheOtherSign]);
        var areSameSingles = ResultBits.AreSame<float>(singles, [float.NaN]);

        // Assert
        double.IsNaN(NoNumberOfTheOtherSign).ShouldBeTrue();
        BitConverter.DoubleToInt64Bits(NoNumberOfTheOtherSign).ShouldNotBe(BitConverter.DoubleToInt64Bits(double.NaN));
        areSame.ShouldBeTrue();
        areSameSingles.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0.0, -0.0)]
    [InlineData(1.0, -1.0)]
    [InlineData(1.0, double.NaN)]
    [InlineData(double.NaN, double.PositiveInfinity)]
    [InlineData(double.PositiveInfinity, double.NegativeInfinity)]
    [InlineData(1.0, 1.0000000000000002)]
    public void AreSame_OfValuesThatDifferOtherwise_ShouldNotHold(double actual, double expected)
    {
        // Act
        var areSame = ResultBits.AreSame<double>([2.0, actual], [2.0, expected]);

        // Assert
        areSame.ShouldBeFalse();
    }

    [Fact]
    public void AreSame_OfValuesThatAreNoNumbersAndDifferByMoreThanTheirSign_ShouldNotHold()
    {
        // Arrange: another value that is no number, with a bit set that the usual one has not.
        var other = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(double.NaN) | 1);

        // Act
        var areSame = ResultBits.AreSame<double>([other], [double.NaN]);

        // Assert
        double.IsNaN(other).ShouldBeTrue();
        areSame.ShouldBeFalse();
    }

    [Fact]
    public void AreSame_OfRunsOfDifferentLengths_ShouldNotHold()
    {
        // Act
        var areSame = ResultBits.AreSame<double>([1.0, 2.0], [1.0]);

        // Assert
        areSame.ShouldBeFalse();
    }

    [Fact]
    public void AreSame_OfIntegers_ShouldHoldOfTheSameAndNoOther()
    {
        // Act
        var areSame = ResultBits.AreSame<long>([1, -2, 3], [1, -2, 3]);
        var areOthers = ResultBits.AreSame<long>([1, -2, 3], [1, 2, 3]);

        // Assert
        areSame.ShouldBeTrue();
        areOthers.ShouldBeFalse();
    }
}
