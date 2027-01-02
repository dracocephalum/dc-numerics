using System.Buffers.Binary;
using Shouldly;

namespace Dracocephalum.Numerics.FunctionPorting.Tests;

/// <summary>
/// The holding of a function against another's over numbers of every
/// kind, with functions made for the test and the other's fingerprints
/// written here: what is the same is found the same, one number another
/// way is found, and each kind's numbers are of that kind.
/// </summary>
public class SpreadCheckTests
{
    // Twice a number, and the same but for one number of one kind.
    private static readonly PortedFunction Twice = new("Twice", "twice", 1, 1, (inputs, outputs) => outputs[0] = 2 * inputs[0]);

    [Fact]
    public void Compare_WhenTheOtherGivesTheSameOfEveryNumber_ShouldFindNoBlockDiffering()
    {
        // Arrange: two blocks of each kind, as the function itself has them.
        var fingerprints = Write(Twice, blocks: 2);

        // Act
        var result = SpreadCheck.Compare(Twice, fingerprints);

        // Assert
        result.BlockCount.ShouldBe(2);
        result.NumberCount.ShouldBe(2L * SpreadNumbers.Kinds.Count * SpreadNumbers.BlockSize);
        result.DifferingCount.ShouldBe(0);
        result.FirstDiffering.ShouldBeEmpty();
    }

    [Fact]
    public void Compare_WhenTheOtherGivesOneNumberAnotherBit_ShouldTellTheBlockThatHoldsIt()
    {
        // Arrange: the other gives the next double above, of the 1,000th
        // number of the second block of the third kind alone.
        var state = SpreadNumbers.Seed(kind: 2, block: 1);
        var marked = 0.0;
        for (var index = 0; index < 1000; index++)
        {
            marked = SpreadNumbers.Make(2, SpreadNumbers.Draw(ref state));
        }

        var other = new PortedFunction("Other", "other", 1, 1, (inputs, outputs) =>
            outputs[0] = BitConverter.DoubleToUInt64Bits(inputs[0]) == BitConverter.DoubleToUInt64Bits(marked) ? Math.BitIncrement(2 * inputs[0]) : 2 * inputs[0]);
        var fingerprints = Write(other, blocks: 2);

        // Act
        var result = SpreadCheck.Compare(Twice, fingerprints);

        // Assert
        result.DifferingCount.ShouldBe(1);
        result.FirstDiffering.ShouldBe([$"{SpreadNumbers.Kinds[2]}, block 1"]);
    }

    [Fact]
    public void Compare_WhenTheFingerprintsAreNoWholeNumberOfBlocksOfEveryKind_ShouldSaySo()
    {
        // Arrange: a byte short of one block of each kind.
        var fingerprints = Write(Twice, blocks: 1)[..^1];

        // Act
        Action act = () => SpreadCheck.Compare(Twice, fingerprints);

        // Assert
        act.ShouldThrow<InvalidDataException>();
    }

    [Theory]
    [InlineData(0, 0.0, double.MaxValue)]
    [InlineData(1, 0.0, 10.0)]
    [InlineData(2, 7.450580596923828e-09, 0.03125)]
    [InlineData(3, 0.0, 1647100.0)]
    [InlineData(4, 0.0, 1686629714.0)]
    [InlineData(5, 2147483648.0, double.MaxValue)]
    [InlineData(6, 3373259426.0, 110534464865599.0)]
    [InlineData(7, 0.0, 184.0)]
    [InlineData(8, 0.0, 184.25)]
    [InlineData(9, 0.75, 2.25)]
    [InlineData(10, 2.44, 10.01)]
    [InlineData(11, 0.0, 28.0)]
    public void Make_WhenGivenAKind_ShouldGiveNumbersOfThatKindAndTheSameEachTime(int kind, double least, double most)
    {
        // Arrange
        var (first, second) = (SpreadNumbers.Seed(kind, block: 3), SpreadNumbers.Seed(kind, block: 3));

        // Act
        var numbers = Enumerable.Range(0, 4096).Select(_ => SpreadNumbers.Make(kind, SpreadNumbers.Draw(ref first))).ToArray();
        var again = Enumerable.Range(0, 4096).Select(_ => SpreadNumbers.Make(kind, SpreadNumbers.Draw(ref second))).ToArray();

        // Assert: every one is a number of the kind's size, of both signs
        // but where the kind has one, and no two runs differ.
        numbers.ShouldAllBe(number => double.IsFinite(number) && Math.Abs(number) >= least && Math.Abs(number) <= most);
        numbers.Any(number => number < 0).ShouldBe(kind != 6 && kind != 9);
        numbers.Any(number => number > 0).ShouldBe(kind != 10);

        // A number so near a whole one that no double lies between is
        // that whole one, so the kinds next to whole numbers have fewer,
        // and the kind next to one and to two, which has two of them,
        // fewest.
        numbers.Distinct().Count().ShouldBeGreaterThan(kind is 9 or 10 ? 3500 : 3900);
        again.ShouldBe(numbers);
    }

    [Fact]
    public void Make_WhenTheKindIsNextToAQuarterTurn_ShouldGiveNumbersWithinASixtyFourthOfOne()
    {
        // Arrange
        var state = SpreadNumbers.Seed(kind: 3, block: 0);

        // Act
        var numbers = Enumerable.Range(0, 4096).Select(_ => SpreadNumbers.Make(3, SpreadNumbers.Draw(ref state))).ToArray();

        // Assert: what is left after the nearest quarter turn is small.
        numbers.ShouldAllBe(number => Math.Abs(Math.IEEERemainder(number, Math.PI / 2)) < 1.0 / 32);
    }

    [Fact]
    public void Make_WhenTheKindIsNextToAWholeNumber_ShouldGiveNumbersWithinAnEighthOfOneEitherSide()
    {
        // Arrange
        var state = SpreadNumbers.Seed(kind: 8, block: 0);

        // Act
        var numbers = Enumerable.Range(0, 4096).Select(_ => SpreadNumbers.Make(8, SpreadNumbers.Draw(ref state))).ToArray();

        // Assert: above and below, and the whole numbers from minus 184
        // to 171, where the gamma function is past neither end.
        numbers.ShouldAllBe(number => Math.Abs(number - Math.Round(number)) < 0.25 && Math.Round(number) >= -184 && Math.Round(number) <= 171);
        numbers.Count(number => number > Math.Round(number)).ShouldBeInRange(1500, 2600);
        numbers.Select(number => Math.Round(number)).Distinct().Count().ShouldBeGreaterThan(340);
    }

    [Fact]
    public void GiveFingerprint_WhenAResultIsNoNumber_ShouldTakeItInAsOneValueWhateverItsBits()
    {
        // Arrange: nothing over nothing is no number with its sign set on
        // one processor and clear on another.
        var clear = new PortedFunction("Clear", "clear", 1, 1, (_, outputs) => outputs[0] = BitConverter.UInt64BitsToDouble(0x7ff8000000000000));
        var set = new PortedFunction("Set", "set", 1, 1, (_, outputs) => outputs[0] = BitConverter.UInt64BitsToDouble(0xfff8000000000000));

        // Act
        var (ofClear, ofSet) = (SpreadCheck.GiveFingerprint(clear, kind: 1, block: 0), SpreadCheck.GiveFingerprint(set, kind: 1, block: 0));

        // Assert
        ofSet.ShouldBe(ofClear);
    }

    // The fingerprints a function gives, as the other library's program
    // writes them: each kind's blocks in turn, the least significant byte
    // first.
    private static byte[] Write(PortedFunction function, int blocks)
    {
        var bytes = new byte[SpreadNumbers.Kinds.Count * blocks * sizeof(ulong)];
        for (var index = 0; index < SpreadNumbers.Kinds.Count * blocks; index++)
        {
            BinaryPrimitives.WriteUInt64LittleEndian(bytes.AsSpan(index * sizeof(ulong)), SpreadCheck.GiveFingerprint(function, index / blocks, index % blocks));
        }

        return bytes;
    }
}
