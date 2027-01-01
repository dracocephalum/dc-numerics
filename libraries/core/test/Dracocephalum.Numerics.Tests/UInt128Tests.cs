using Shouldly;
using UInt128 = Dracocephalum.Numerics.Functions.UInt128;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The whole number of 128 bits in two halves: each operation against the
/// platform's own type of that size, over numbers whose halves are at
/// their ends and in between, so that every carry from the low half to
/// the high one is met.
/// </summary>
public class UInt128Tests
{
    // Halves at both ends and in between: the pairs of them are the
    // numbers tried.
    private static readonly ulong[] Halves = [0, 1, 2, 0x7FFFFFFFFFFFFFFF, 0x8000000000000000, 0xFFFFFFFFFFFFFFFE, 0xFFFFFFFFFFFFFFFF, 0x0123456789ABCDEF, 0xFEDCBA9876543210];

    public static TheoryData<ulong, ulong, ulong, ulong> Pairs()
    {
        var pairs = new TheoryData<ulong, ulong, ulong, ulong>();
        foreach (var leftHigh in Halves)
        {
            foreach (var leftLow in Halves)
            {
                // Each number beside one made from the halves after its own.
                var at = Array.IndexOf(Halves, leftLow);
                pairs.Add(leftHigh, leftLow, Halves[(at + 3) % Halves.Length], Halves[(at + 5) % Halves.Length]);
                pairs.Add(leftHigh, leftLow, leftHigh, Halves[(at + 1) % Halves.Length]);
            }
        }

        return pairs;
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void Operators_WhenGivenTwoNumbers_ShouldGiveWhatThePlatformsTypeGives(ulong leftHigh, ulong leftLow, ulong rightHigh, ulong rightLow)
    {
        // Arrange
        var (left, right) = (new UInt128(leftHigh, leftLow), new UInt128(rightHigh, rightLow));
        var (expectedLeft, expectedRight) = (new System.UInt128(leftHigh, leftLow), new System.UInt128(rightHigh, rightLow));

        // Act
        var sum = left + right;
        var sumWithHalf = left + rightLow;
        var difference = left - right;
        var productWithHalf = left * rightLow;

        // Assert
        ToPlatform(sum).ShouldBe(expectedLeft + expectedRight);
        ToPlatform(sumWithHalf).ShouldBe(expectedLeft + rightLow);
        ToPlatform(difference).ShouldBe(expectedLeft - expectedRight);
        ToPlatform(productWithHalf).ShouldBe(expectedLeft * rightLow);
        (left < right).ShouldBe(expectedLeft < expectedRight);
        (left > right).ShouldBe(expectedLeft > expectedRight);
        (left <= right).ShouldBe(expectedLeft <= expectedRight);
        (left >= right).ShouldBe(expectedLeft >= expectedRight);
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void MultiplyHigh_WhenGivenTwoNumbers_ShouldGiveTheHighHalfOfTheProductLessWhatTheLowHalvesAdd(ulong leftHigh, ulong leftLow, ulong rightHigh, ulong rightLow)
    {
        // Arrange: the product of the high halves, and the high halves of
        // the two products of a high half and a low one, as the original
        // adds them.
        var expected = ((System.UInt128)leftHigh * rightHigh) + (((System.UInt128)leftHigh * rightLow) >> 64) + (((System.UInt128)leftLow * rightHigh) >> 64);

        // Act
        var sut = UInt128.MultiplyHigh(new UInt128(leftHigh, leftLow), new UInt128(rightHigh, rightLow));

        // Assert
        ToPlatform(sut).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void Shifts_WhenGivenEveryCountTheyTake_ShouldGiveWhatThePlatformsTypeGives(ulong high, ulong low, ulong otherHigh, ulong otherLow)
    {
        // Arrange
        var sut = new UInt128(high ^ otherHigh, low ^ otherLow);
        var expected = new System.UInt128(high ^ otherHigh, low ^ otherLow);

        // Act: up by every count below 64, and the low half of the number
        // moved down by every count below 128.
        var up = Enumerable.Range(1, 63).Select(count => ToPlatform(sut.ShiftLeft(count)));
        var down = Enumerable.Range(1, 127).Select(sut.ShiftRightToUInt64);

        // Assert
        up.ShouldBe(Enumerable.Range(1, 63).Select(count => expected << count));
        down.ShouldBe(Enumerable.Range(1, 127).Select(count => (ulong)(expected >> count)));
    }

    private static System.UInt128 ToPlatform(UInt128 number) => new(number.High, number.Low);
}
