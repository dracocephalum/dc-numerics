using System.Buffers.Binary;
using Shouldly;

namespace Dracocephalum.Numerics.FunctionPorting.Tests;

/// <summary>
/// The holding of a function against cases its original wrote, with a
/// function made for the test and cases written here.
/// </summary>
public class HardCaseCheckTests
{
    // Twice a number: what the cases below are written of.
    private static readonly PortedFunction Twice = new("Twice", "twice", 1, 1, (inputs, outputs) => outputs[0] = 2 * inputs[0]);

    [Fact]
    public void Compare_WhenTheFunctionGivesWhatTheCasesHold_ShouldFindNoneDiffering()
    {
        // Arrange
        var cases = Write(1.5, 3.0, -0.0, -0.0, double.NaN, double.NaN);

        // Act
        var result = HardCaseCheck.Compare(Twice, cases);

        // Assert
        result.CaseCount.ShouldBe(3);
        result.DifferingCount.ShouldBe(0);
        result.FirstDiffering.ShouldBeEmpty();
    }

    [Fact]
    public void Compare_WhenACaseHoldsAnotherBit_ShouldCountItAndTellItsNumber()
    {
        // Arrange: the second case holds the next double above the true one.
        var cases = Write(1.5, 3.0, 2.5, Math.BitIncrement(5.0));

        // Act
        var result = HardCaseCheck.Compare(Twice, cases);

        // Assert
        result.CaseCount.ShouldBe(2);
        result.DifferingCount.ShouldBe(1);
        result.FirstDiffering.ShouldBe(["4004000000000000"]);
    }

    [Fact]
    public void Compare_WhenACaseHoldsNothingOfTheOtherSign_ShouldCountIt()
    {
        // Arrange: twice nothing below nothing is below nothing, which
        // equals nothing as numbers go and is another bit.
        var cases = Write(-0.0, 0.0);

        // Act
        var result = HardCaseCheck.Compare(Twice, cases);

        // Assert
        result.DifferingCount.ShouldBe(1);
    }

    [Fact]
    public void Compare_WhenACaseHoldsNoNumberOfTheOtherSign_ShouldFindItTheSame()
    {
        // Arrange: nothing over nothing is no number with its sign set on
        // one processor and clear on another.
        var function = new PortedFunction("Same", "same", 1, 1, (inputs, outputs) => outputs[0] = inputs[0]);
        var cases = Write(double.NaN, BitConverter.UInt64BitsToDouble(BitConverter.DoubleToUInt64Bits(double.NaN) ^ (1UL << 63)));

        // Act
        var result = HardCaseCheck.Compare(function, cases);

        // Assert
        result.DifferingCount.ShouldBe(0);
    }

    [Fact]
    public void Compare_WhenACaseHoldsNoNumberOfOtherBits_ShouldCountIt()
    {
        // Arrange
        var function = new PortedFunction("Same", "same", 1, 1, (inputs, outputs) => outputs[0] = inputs[0]);
        var cases = Write(double.NaN, BitConverter.UInt64BitsToDouble(BitConverter.DoubleToUInt64Bits(double.NaN) | 1UL));

        // Act
        var result = HardCaseCheck.Compare(function, cases);

        // Assert
        result.DifferingCount.ShouldBe(1);
    }

    [Fact]
    public void Compare_WhenManyCasesDiffer_ShouldTellTheFirstFewAndCountAll()
    {
        // Arrange
        var cases = Write([.. Enumerable.Range(1, 8).SelectMany(index => new[] { index, 0.0 })]);

        // Act
        var result = HardCaseCheck.Compare(Twice, cases);

        // Assert
        result.DifferingCount.ShouldBe(8);
        result.FirstDiffering.Count.ShouldBe(5);
    }

    [Fact]
    public void Compare_WhenAFunctionGivesTwoNumbers_ShouldHoldBoth()
    {
        // Arrange: the second case holds the first number wrong.
        var both = new PortedFunction("Both", "both", 1, 2, (inputs, outputs) => (outputs[0], outputs[1]) = (inputs[0], -inputs[0]));
        var cases = Write(1.0, 1.0, -1.0, 2.0, 3.0, -2.0);

        // Act
        var result = HardCaseCheck.Compare(both, cases);

        // Assert
        result.CaseCount.ShouldBe(2);
        result.DifferingCount.ShouldBe(1);
    }

    [Fact]
    public void Compare_WhenTheCasesAreNoWholeNumberOfCases_ShouldThrow()
    {
        // Arrange
        var cases = Write(1.5, 3.0)[..^1];

        // Act
        var act = () => HardCaseCheck.Compare(Twice, cases);

        // Assert
        Should.Throw<InvalidDataException>(act);
    }

    // The doubles as the original writes them, the least significant byte
    // of each first.
    private static byte[] Write(params double[] values)
    {
        var bytes = new byte[values.Length * sizeof(double)];
        for (var index = 0; index < values.Length; index++)
        {
            BinaryPrimitives.WriteDoubleLittleEndian(bytes.AsSpan(index * sizeof(double)), values[index]);
        }

        return bytes;
    }
}
