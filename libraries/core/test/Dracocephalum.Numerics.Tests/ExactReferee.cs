using System.Numerics;
using Dracocephalum.Numerics.Kernels;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// Sums of products worked out exactly, in whole numbers of any size, and
/// how far a computed sum lies from one: the referee that kinds of
/// arithmetic are judged by, since neither is the exact result.
/// </summary>
/// <remarks>
/// Every finite double is a whole number times a power of two, so every
/// product of two is, and so is their sum: <see cref="BigInteger"/>
/// holds it with no rounding at all. The power the whole numbers are
/// counted in is the least the values given have, and not the least a
/// double can have: the sums are the same and far shorter, which is
/// most of what a test that asks the referee waits for. Values of
/// single precision are doubles exactly. The values given are finite.
/// </remarks>
internal static class ExactReferee
{
    /// <summary>Gives how far a computed sum of products lies from the exact sum, against the sum of the products' sizes.</summary>
    /// <param name="left">The first factor of each product.</param>
    /// <param name="right">The second factor of each product.</param>
    /// <param name="computed">The sum as computed.</param>
    /// <returns>
    /// The error over the sum of the absolute values of the products, the
    /// measure a dot product's error is bounded by; zero where every
    /// product is zero and so is what was computed.
    /// </returns>
    public static double GetRelativeError(ReadOnlySpan<double> left, ReadOnlySpan<double> right, double computed)
    {
        // Each side's values as whole numbers of its own least power of
        // two, so that a product is one of the two powers together.
        var leftPower = GetLeastPower(left);
        var rightPower = GetLeastPower(right);
        var exact = BigInteger.Zero;
        var size = BigInteger.Zero;
        for (var index = 0; index < left.Length; index++)
        {
            var product = ToWhole(left[index], leftPower) * ToWhole(right[index], rightPower);
            exact += product;
            size += BigInteger.Abs(product);
        }

        // What was computed may have a lesser power than the products:
        // the sums are then counted in it, which changes neither.
        var (mantissa, power) = Split(computed);
        var unit = leftPower + rightPower;
        if (mantissa != 0 && power < unit)
        {
            exact <<= unit - power;
            size <<= unit - power;
            unit = power;
        }

        var error = BigInteger.Abs((new BigInteger(mantissa) << (mantissa == 0 ? 0 : power - unit)) - exact);
        if (error.IsZero)
        {
            return 0;
        }

        return size.IsZero ? double.PositiveInfinity : Math.Exp(BigInteger.Log(error) - BigInteger.Log(size));
    }

    // The least power of two that the values other than zero are whole
    // numbers of; nought where every value is zero.
    private static int GetLeastPower(ReadOnlySpan<double> values)
    {
        var least = int.MaxValue;
        foreach (var value in values)
        {
            var (mantissa, power) = Split(value);
            if (mantissa != 0)
            {
                least = Math.Min(least, power);
            }
        }

        return least == int.MaxValue ? 0 : least;
    }

    // The value as a whole number of two to the power given, exactly:
    // the power is no greater than the value's own.
    private static BigInteger ToWhole(double value, int power)
    {
        var (mantissa, own) = Split(value);
        return mantissa == 0 ? BigInteger.Zero : new BigInteger(mantissa) << (own - power);
    }

    // The value as a whole number, with its sign, times a power of two.
    private static (long Mantissa, int Power) Split(double value)
    {
        var bits = BitConverter.DoubleToInt64Bits(value);
        var exponent = (int)((bits >> 52) & 0x7FF);
        var mantissa = bits & 0xF_FFFF_FFFF_FFFFL;
        if (exponent == 0)
        {
            exponent = 1;
        }
        else
        {
            mantissa |= 1L << 52;
        }

        // The value is mantissa * 2^(exponent - 1075).
        return (bits < 0 ? -mantissa : mantissa, exponent - 1075);
    }
}
