using System.Numerics;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The sine and the cosine, each alone and the two at once, against the
/// routines they are ported from, which are rounded correctly: a
/// fingerprint of what the original gave over many numbers made the same
/// way here, of each size it has a way of its own for, what it gives of
/// the numbers that are no ordinary case, and the two at once held against
/// each alone, which being rounded correctly they are to equal.
/// </summary>
public class ElementaryFunctionsTrigonometricTests
{
    // How many bits after the point the exact sums below keep.
    private const int Places = 400;

    [Theory]
    [InlineData(1UL, -10.0, 10.0, 0x4ca01a97806114c6UL)]
    [InlineData(2UL, -1e6, 1e6, 0x8754c3f674574412UL)]
    public void Sin_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var numbers = new Numbers(seed);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = ElementaryFunctions.Sin(numbers.Between(low, high));
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Fact]
    public void Sin_WhenGivenFiftyThousandNumbersOfEverySizeUpToTheLargest_ShouldGiveTheBitsTheOriginalGave()
    {
        // Arrange: from a million to ten to the three hundredth, which is
        // past where a number is brought down by the table.
        var numbers = new Numbers(3);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = ElementaryFunctions.Sin(numbers.AcrossMagnitudes(1e6, 1e300));
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(0x5ecb707f421537feUL);
    }

    [Theory]
    [InlineData(0x0000000000000000UL, 0x0000000000000000UL)] // nothing
    [InlineData(0x8000000000000000UL, 0x8000000000000000UL)] // nothing, with its sign
    [InlineData(0x7FF0000000000000UL, 0x7FF8000000000000UL)] // infinity
    [InlineData(0xFFF0000000000000UL, 0x7FF8000000000000UL)]
    [InlineData(0x7FF8000000000000UL, 0x7FF8000000000000UL)] // not a number
    [InlineData(0xFFF8000000000001UL, 0x7FF8000000000000UL)]
    [InlineData(0x7FF0000000000001UL, 0x7FF8000000000000UL)] // a signaling one
    public void Sin_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Act
        var sut = ElementaryFunctions.Sin(BitConverter.UInt64BitsToDouble(number));

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Theory]
    [InlineData(4UL, -10.0, 10.0, 0x057bc34614bf3a9cUL)]
    [InlineData(5UL, -1e6, 1e6, 0x57b6c322aa3da054UL)]
    public void Cos_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var numbers = new Numbers(seed);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = ElementaryFunctions.Cos(numbers.Between(low, high));
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x0000000000000000UL, 0x3FF0000000000000UL)] // nothing
    [InlineData(0x8000000000000000UL, 0x3FF0000000000000UL)]
    [InlineData(0x0000000000000001UL, 0x3FF0000000000000UL)] // the least number there is
    [InlineData(0x7FF0000000000000UL, 0x7FF8000000000000UL)] // infinity
    [InlineData(0xFFF0000000000000UL, 0xFFF8000000000000UL)]
    [InlineData(0x7FF8000000000000UL, 0x7FF8000000000000UL)] // not a number
    [InlineData(0xFFF8000000000001UL, 0xFFF8000000000001UL)]
    [InlineData(0x7FF0000000000001UL, 0x7FF8000000000001UL)] // a signaling one
    public void Cos_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Act
        var sut = ElementaryFunctions.Cos(BitConverter.UInt64BitsToDouble(number));

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Theory]
    [InlineData(1UL, -10.0, 10.0)]
    [InlineData(2UL, -1e6, 1e6)]
    [InlineData(6UL, -1e-3, 1e-3)]
    [InlineData(7UL, -1e-7, 1e-7)]
    public void SinCos_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveWhatEachAloneGives(ulong seed, double low, double high)
    {
        // Arrange
        var numbers = new Numbers(seed);
        var differing = 0;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var number = numbers.Between(low, high);
            var (sine, cosine) = ElementaryFunctions.SinCos(number);
            if (BitConverter.DoubleToUInt64Bits(sine) != BitConverter.DoubleToUInt64Bits(ElementaryFunctions.Sin(number))
                || BitConverter.DoubleToUInt64Bits(cosine) != BitConverter.DoubleToUInt64Bits(ElementaryFunctions.Cos(number)))
            {
                differing++;
            }
        }

        // Assert
        differing.ShouldBe(0);
    }

    [Fact]
    public void SinCos_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveWhatEachAloneGives()
    {
        // Arrange: from the least sizes to the largest, through every way
        // the routines have.
        var numbers = new Numbers(8);
        var differing = 0;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var number = numbers.AcrossMagnitudes(1e-300, 1e300);
            var (sine, cosine) = ElementaryFunctions.SinCos(number);
            if (BitConverter.DoubleToUInt64Bits(sine) != BitConverter.DoubleToUInt64Bits(ElementaryFunctions.Sin(number))
                || BitConverter.DoubleToUInt64Bits(cosine) != BitConverter.DoubleToUInt64Bits(ElementaryFunctions.Cos(number)))
            {
                differing++;
            }
        }

        // Assert
        differing.ShouldBe(0);
    }

    [Theory]
    [InlineData(0x0000000000000000UL, 0x0000000000000000UL, 0x3FF0000000000000UL)] // nothing
    [InlineData(0x8000000000000000UL, 0x8000000000000000UL, 0x3FF0000000000000UL)]
    [InlineData(0x7FF0000000000000UL, 0x7FF8000000000000UL, 0x7FF8000000000000UL)] // infinity
    [InlineData(0xFFF0000000000000UL, 0xFFF8000000000000UL, 0xFFF8000000000000UL)]
    [InlineData(0x7FF0000000000001UL, 0x7FF8000000000001UL, 0x7FF8000000000001UL)] // a signaling value
    public void SinCos_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGives(ulong number, ulong expectedSine, ulong expectedCosine)
    {
        // Act
        var (sine, cosine) = ElementaryFunctions.SinCos(BitConverter.UInt64BitsToDouble(number));

        // Assert
        (BitConverter.DoubleToUInt64Bits(sine), BitConverter.DoubleToUInt64Bits(cosine)).ShouldBe((expectedSine, expectedCosine));
    }

    [Theory]
    [InlineData(-6, 120_000)]
    [InlineData(-7, 60_000)]
    [InlineData(-8, 20_000)]
    [InlineData(-10, 5_000)]
    [InlineData(-13, 5_000)]
    [InlineData(-16, 5_000)]
    [InlineData(-17, 5_000)]
    [InlineData(-21, 5_000)]
    [InlineData(-26, 5_000)]
    [InlineData(-27, 5_000)]
    public void SinAndCos_WhenTheNumberIsSmall_ShouldGiveTheirSeriesSummedExactlyAndRoundedOnce(int power, int count)
    {
        // Arrange: numbers of one size, of either sign, where the sine and
        // the cosine have quick ways that are the library's own and not
        // the original's.
        var numbers = new Numbers(seed: (ulong)(100 - power));
        var inputs = new double[count];
        for (var index = 0; index < count; index++)
        {
            var size = Math.ScaleB(1.0, power);
            inputs[index] = numbers.Between(size, 2 * size) * ((index & 1) == 0 ? 1 : -1);
        }

        // Act
        var sines = Array.ConvertAll(inputs, ElementaryFunctions.Sin);
        var cosines = Array.ConvertAll(inputs, ElementaryFunctions.Cos);
        var both = Array.ConvertAll(inputs, ElementaryFunctions.SinCos);

        // Assert: each alone, and each of the two at once, is its series
        // rounded.
        for (var index = 0; index < count; index++)
        {
            var sine = BitConverter.DoubleToUInt64Bits(SumSeries(inputs[index], isCosine: false));
            var cosine = BitConverter.DoubleToUInt64Bits(SumSeries(inputs[index], isCosine: true));
            BitConverter.DoubleToUInt64Bits(sines[index]).ShouldBe(sine, $"the sine of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(cosines[index]).ShouldBe(cosine, $"the cosine of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(both[index].Sin).ShouldBe(sine, $"the sine, of the two at once, of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(both[index].Cos).ShouldBe(cosine, $"the cosine, of the two at once, of {inputs[index]:R}");
        }
    }

    [Theory]
    [InlineData(0, 600, false)]
    [InlineData(3, 600, false)]
    [InlineData(7, 600, false)]
    [InlineData(12, 600, false)]
    [InlineData(18, 600, false)]
    [InlineData(24, 600, false)]
    [InlineData(29, 2_000, false)]
    [InlineData(2, 130_000, true)]
    public void SinAndCos_WhenTheNumberIsNextToAMultipleOfAQuarterTurn_ShouldGiveWhatExactArithmeticRoundsTo(int power, int count, bool isFarthestOnly)
    {
        // Arrange: multiples of pi over two of one size, and numbers at
        // every distance from them down to the multiple itself as nearly as
        // a double holds it, where one of the two is next to nothing and
        // has a quick way that is the library's own. The last case is of
        // the farthest alone, and many: there the bound is at its widest,
        // and a bound too narrow would give a wrong last place once in
        // some thousands of numbers.
        int[] distances = isFarthestOnly ? [-6] : [-6, -7, -9, -12, -16, -24, -34, -44, -60, 0];
        var numbers = new Numbers(seed: (ulong)(200 + power));
        var inputs = new double[count * distances.Length];
        for (var index = 0; index < inputs.Length; index++)
        {
            var multiple = Math.Round(numbers.Between(1, 2) * Math.ScaleB(1.0, power));
            var distance = distances[index % distances.Length];
            var away = distance == 0 ? 0.0 : numbers.Between(1, 2) * Math.ScaleB(1.0, distance);
            inputs[index] = ((multiple * 1.5707963267948966) + ((index & 16) == 0 ? away : -away)) * ((index & 32) == 0 ? 1 : -1);
        }

        // Act
        var sines = Array.ConvertAll(inputs, ElementaryFunctions.Sin);
        var cosines = Array.ConvertAll(inputs, ElementaryFunctions.Cos);
        var both = Array.ConvertAll(inputs, ElementaryFunctions.SinCos);

        // Assert
        for (var index = 0; index < inputs.Length; index++)
        {
            var sine = BitConverter.DoubleToUInt64Bits(SumSeries(inputs[index], isCosine: false));
            var cosine = BitConverter.DoubleToUInt64Bits(SumSeries(inputs[index], isCosine: true));
            BitConverter.DoubleToUInt64Bits(sines[index]).ShouldBe(sine, $"the sine of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(cosines[index]).ShouldBe(cosine, $"the cosine of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(both[index].Sin).ShouldBe(sine, $"the sine, of the two at once, of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(both[index].Cos).ShouldBe(cosine, $"the cosine, of the two at once, of {inputs[index]:R}");
        }
    }

    [Theory]
    [InlineData(31, 44, 12_000, true)]
    [InlineData(31, 60, 30_000, false)]
    [InlineData(100, 400, 20_000, false)]
    [InlineData(900, 1000, 20_000, false)]
    public void SinAndCos_WhenTheNumberIsTwoToThe31stOrOver_ShouldGiveWhatExactArithmeticRoundsTo(int lowPower, int highPower, int count, bool isAQuarterTurn)
    {
        // Arrange: numbers too large to be brought into range in doubles.
        // Of numbers of such sizes spread evenly, four in a hundred are
        // next to a multiple of pi over two, where one of the two has a
        // quick way that is the library's own; and the doubles nearest
        // whole multiples of it are next to them all, with one of the two
        // next to nothing.
        var numbers = new Numbers(seed: (ulong)(300 + lowPower + highPower));
        var inputs = new double[count];
        for (var index = 0; index < count; index++)
        {
            var size = Math.ScaleB(numbers.Between(1, 2), lowPower + (index % (highPower - lowPower)));
            var number = isAQuarterTurn ? Math.Round(size / 1.5707963267948966) * 1.5707963267948966 : size;
            inputs[index] = (index & 1) == 0 ? number : -number;
        }

        // Act
        var sines = Array.ConvertAll(inputs, ElementaryFunctions.Sin);
        var cosines = Array.ConvertAll(inputs, ElementaryFunctions.Cos);
        var both = Array.ConvertAll(inputs, ElementaryFunctions.SinCos);

        // Assert
        for (var index = 0; index < count; index++)
        {
            var sine = BitConverter.DoubleToUInt64Bits(SumSeries(inputs[index], isCosine: false));
            var cosine = BitConverter.DoubleToUInt64Bits(SumSeries(inputs[index], isCosine: true));
            BitConverter.DoubleToUInt64Bits(sines[index]).ShouldBe(sine, $"the sine of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(cosines[index]).ShouldBe(cosine, $"the cosine of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(both[index].Sin).ShouldBe(sine, $"the sine, of the two at once, of {inputs[index]:R}");
            BitConverter.DoubleToUInt64Bits(both[index].Cos).ShouldBe(cosine, $"the cosine, of the two at once, of {inputs[index]:R}");
        }
    }

    [Theory]
    [InlineData(nameof(ElementaryFunctions.Sin))]
    [InlineData(nameof(ElementaryFunctions.Cos))]
    [InlineData(nameof(ElementaryFunctions.SinCos))]
    public void Functions_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull(string name)
    {
        // Arrange: the platform runs a method without the mark in a first,
        // unoptimized form until it has been called often and the program
        // has gone quiet, which a short program never does.
        var function = typeof(ElementaryFunctions).GetMethod(name, [typeof(double)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0, 0x0000000000000000UL, (int)FloatingPointStatusFlags.None)] // the sine of nothing is exact
    [InlineData(0, 0x3FF0000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of one
    [InlineData(0, 0x3E10000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of a number below two to the minus 26th
    [InlineData(0, 0x0000000000000001UL, (int)(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact))] // of the least number there is
    [InlineData(0, 0x4200000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of two to the 33rd
    [InlineData(0, 0x7FF0000000000000UL, (int)FloatingPointStatusFlags.Invalid)] // of infinity
    [InlineData(0, 0x7FF0000000000001UL, (int)FloatingPointStatusFlags.Invalid)] // of a signaling value
    [InlineData(0, 0x7FF8000000000000UL, (int)FloatingPointStatusFlags.None)] // of a quiet one
    [InlineData(1, 0x0000000000000000UL, (int)FloatingPointStatusFlags.None)] // the cosine of nothing is exact
    [InlineData(1, 0x0000000000000001UL, (int)FloatingPointStatusFlags.Inexact)]
    [InlineData(1, 0x3FF0000000000000UL, (int)FloatingPointStatusFlags.Inexact)]
    [InlineData(1, 0x4200000000000000UL, (int)FloatingPointStatusFlags.Inexact)]
    [InlineData(1, 0xFFF0000000000000UL, (int)FloatingPointStatusFlags.Invalid)]
    [InlineData(1, 0x7FF8000000000000UL, (int)FloatingPointStatusFlags.None)]
    [InlineData(2, 0x0000000000000000UL, (int)FloatingPointStatusFlags.None)] // the two at once
    [InlineData(2, 0x0000000000000001UL, (int)(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact))]
    [InlineData(2, 0x3FF0000000000000UL, (int)FloatingPointStatusFlags.Inexact)]
    [InlineData(2, 0x4200000000000000UL, (int)FloatingPointStatusFlags.Inexact)]
    [InlineData(2, 0x7FF0000000000000UL, (int)FloatingPointStatusFlags.Invalid)]
    [InlineData(2, 0x7FF8000000000000UL, (int)FloatingPointStatusFlags.None)]
    public void Functions_WhenToldWhereToTellFlags_ShouldRaiseThoseTheOriginalsRaise(int function, ulong number, int expected)
    {
        // Arrange
        var flags = default(StickyFloatingPointStatusFlagSink);
        var x = BitConverter.UInt64BitsToDouble(number);

        // Act
        _ = function switch
        {
            0 => ElementaryFunctions.Sin(x, ref flags),
            1 => ElementaryFunctions.Cos(x, ref flags),
            _ => ElementaryFunctions.SinCos(x, ref flags).Sin,
        };

        // Assert
        ((int)flags.Value).ShouldBe(expected);
    }

    // The sine or the cosine of a number of any size, worked out with none
    // of the library's arithmetic: the multiple of pi over two nearest the
    // number is taken from it exactly, with pi to 1,700 bits, the series
    // of what is left is summed with every term kept to 400 bits after
    // the point, and the sum is rounded to the nearest double once. That
    // is what a function rounded correctly is.
    private static double SumSeries(double x, bool isCosine)
    {
        var bits = BitConverter.DoubleToUInt64Bits(Math.Abs(x));
        var mantissa = new BigInteger((bits & 0xfffffffffffffUL) | (1UL << 52));
        var size = (int)(bits >> 52) - 1075;

        // The multiple is taken away at as many places more as the number
        // has bits before the point, so that the multiple times what pi
        // leaves out at that many places is nothing to what is left. The
        // number is exact there, being no smaller than two to the minus
        // 27th. The multiple, rounded to nearest, and what is left, which
        // may be below nothing.
        var wide = Math.Max(0, size + 64);
        var exponent = Places + wide + size;
        var scaled = exponent >= 0 ? mantissa << exponent : mantissa >> -exponent;
        var halfPi = Pi.Value >> (Pi.Places - Places - wide + 1);
        var multiple = ((2 * scaled) + halfPi) / (2 * halfPi);
        var left = (scaled - (multiple * halfPi)) >> wide;
        var square = (left * left) >> Places;

        // An even multiple leaves the function what it is and an odd one
        // gives the other, and every second multiple turns the sign. The
        // sine begins at what is left and the cosine at one, and each term
        // is the one before times the square, over the next two whole
        // numbers, with the signs in turn.
        var quarter = (int)(multiple % 4);
        var isCosineOfRest = isCosine ^ ((quarter & 1) != 0);
        var isTurned = isCosine ? quarter is 1 or 2 : quarter is 2 or 3;
        var term = isCosineOfRest ? BigInteger.One << Places : left;
        var sum = term;
        for (var n = 1; !term.IsZero; n++)
        {
            var last = isCosineOfRest ? 2 * n : (2 * n) + 1;
            term = ((term * square) >> Places) / ((last - 1) * last);
            sum += (n & 1) == 0 ? term : -term;
        }

        // The 53 bits kept and what follows them; a sum this near half way
        // would say nothing, and there is none.
        var isBelow = (sum.Sign < 0) ^ isTurned ^ (!isCosine && x < 0);
        sum = BigInteger.Abs(sum);
        var kept = (int)sum.GetBitLength() - 53;
        var rest = sum & ((BigInteger.One << kept) - 1);
        var half = BigInteger.One << (kept - 1);
        BigInteger.Abs(rest - half).ShouldBeGreaterThan(BigInteger.One << 40);
        var rounded = (sum >> kept) + (rest > half ? 1 : 0);
        return Math.ScaleB((double)rounded, kept - Places) * (isBelow ? -1 : 1);
    }

    // Pi by Machin's formula, as a whole number of two to the minus 1,700th.
    private static class Pi
    {
        public const int Places = 1700;

        public static readonly BigInteger Value = ((16 * GiveArcTangentOfOneOver(5)) - (4 * GiveArcTangentOfOneOver(239))) >> 40;

        private static BigInteger GiveArcTangentOfOneOver(int number)
        {
            var term = (BigInteger.One << (Places + 40)) / number;
            var sum = term;
            var square = (BigInteger)number * number;
            for (var odd = 3; !term.IsZero; odd += 2)
            {
                term /= square;
                sum += ((odd / 2) % 2) == 1 ? -(term / odd) : term / odd;
            }

            return sum;
        }
    }

    // Numbers made the same way on every machine, and the way the original
    // was given them: a generator of whole numbers, and nothing of the
    // system's.
    private sealed class Numbers(ulong seed)
    {
        private ulong _state = (seed * 0x9E3779B97F4A7C15UL) | 1;

        public double Between(double low, double high) => low + ((high - low) * NextUnit());

        public double AcrossMagnitudes(double low, double high)
        {
            var lowExponent = Math.ILogB(low);
            var highExponent = Math.ILogB(high);
            var exponent = lowExponent + (int)(NextUnit() * (highExponent - lowExponent));
            var size = Math.ScaleB(1 + NextUnit(), exponent);
            return (Next() & 1) == 0 ? size : -size;
        }

        private double NextUnit() => (Next() >> 11) * (1.0 / (1UL << 53));

        private ulong Next()
        {
            _state ^= _state << 13;
            _state ^= _state >> 7;
            _state ^= _state << 17;
            return _state;
        }
    }
}
