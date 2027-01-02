using Shouldly;

namespace Dracocephalum.Numerics.FunctionPorting.Tests;

/// <summary>
/// The holding of a port of single precision on every number there is:
/// the fingerprints of blocks whose numbers follow on by their bits, a
/// block that differs counted and told, and a value that is no number
/// taken in as one value.
/// </summary>
public class EveryNumberCheckTests
{
    private static readonly PortedSingleFunction Twice = new("Twice", "twice", x => x + x);

    [Fact]
    public void CompareBlocks_WhenTheFunctionGivesWhatTheFingerprintsHold_ShouldFindNoneDiffering()
    {
        // Arrange
        ulong[] expected = [.. Enumerable.Range(0, 4).Select(block => EveryNumberCheck.GiveFingerprint(Twice, block))];

        // Act
        var result = EveryNumberCheck.CompareBlocks(Twice, expected);

        // Assert
        result.BlockCount.ShouldBe(4);
        result.DifferingCount.ShouldBe(0);
        result.FirstDiffering.ShouldBeEmpty();
    }

    [Fact]
    public void CompareBlocks_WhenOneNumberOfABlockGivesAnotherBit_ShouldCountTheBlockAndTellIt()
    {
        // Arrange: one number of the third block, whose bits begin 0002,
        // gives the next number up.
        const uint Odd = 0x00021234;
        var other = new PortedSingleFunction("Other", "other", x => BitConverter.SingleToUInt32Bits(x) == Odd ? float.BitIncrement(x + x) : x + x);
        ulong[] expected = [.. Enumerable.Range(0, 4).Select(block => EveryNumberCheck.GiveFingerprint(Twice, block))];

        // Act
        var result = EveryNumberCheck.CompareBlocks(other, expected);

        // Assert
        result.DifferingCount.ShouldBe(1);
        result.FirstDiffering.ShouldBe(["0002"]);
    }

    [Fact]
    public void GiveFingerprint_WhenTheFunctionGivesTwoResults_ShouldTakeInBoth()
    {
        // Arrange: a function of two results, one whose second is another,
        // and the first alone.
        var pair = new PortedSingleFunction("Pair", "pair", x => x + x, x => x);
        var other = new PortedSingleFunction("Pair", "pair", x => x + x, x => -x);

        // Act
        var sut = EveryNumberCheck.GiveFingerprint(pair, 3);

        // Assert
        sut.ShouldNotBe(EveryNumberCheck.GiveFingerprint(Twice, 3));
        sut.ShouldNotBe(EveryNumberCheck.GiveFingerprint(other, 3));
        sut.ShouldBe(EveryNumberCheck.GiveFingerprint(pair, 3));
    }

    [Fact]
    public void GiveFingerprint_WhenAResultIsNoNumber_ShouldTakeItInAsOneValueWhateverItsBits()
    {
        // Arrange: nothing over nothing is no number with its sign set on
        // one processor and clear on another.
        var clear = new PortedSingleFunction("Clear", "clear", _ => BitConverter.UInt32BitsToSingle(0x7fc00000));
        var set = new PortedSingleFunction("Set", "set", _ => BitConverter.UInt32BitsToSingle(0xffc00000));

        // Act
        var (ofClear, ofSet) = (EveryNumberCheck.GiveFingerprint(clear, block: 7), EveryNumberCheck.GiveFingerprint(set, block: 7));

        // Assert
        ofSet.ShouldBe(ofClear);
    }

    [Fact]
    public void GiveFingerprint_WhenGivenTwoBlocks_ShouldTakeTheNumbersOfEach()
    {
        // Act: the numbers of a block are those whose bits begin with it,
        // so two blocks of a function that gives its number back differ.
        var same = new PortedSingleFunction("Same", "same", x => x);
        var (first, second) = (EveryNumberCheck.GiveFingerprint(same, block: 0x3f80), EveryNumberCheck.GiveFingerprint(same, block: 0x3f81));

        // Assert
        second.ShouldNotBe(first);
        EveryNumberCheck.GiveFingerprint(same, block: 0x3f80).ShouldBe(first);
    }

    [Fact]
    public void Compare_WhenTheFingerprintsAreNotOneOfEachBlock_ShouldThrow()
    {
        // Arrange: a byte short.
        var fingerprints = new byte[(EveryNumberCheck.BlockCount * sizeof(ulong)) - 1];

        // Act
        Action act = () => EveryNumberCheck.Compare(Twice, fingerprints);

        // Assert
        act.ShouldThrow<InvalidDataException>();
    }
}
