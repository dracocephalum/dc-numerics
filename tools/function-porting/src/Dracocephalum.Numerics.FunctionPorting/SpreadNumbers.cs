namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// Numbers of every kind a function of an angle is asked for, made the
/// same by this tool and by <c>native/spread.c</c>, so that a function
/// here and a function in C are worked out of the very same numbers
/// without the numbers passing between them. They are made block by
/// block, each block from a seed of its own, of whole numbers alone and
/// of steps a processor rounds one way only.
/// </summary>
/// <remarks>
/// The kinds are those the sine and the cosine have a way of their own
/// for, beside numbers spread evenly: small numbers, numbers next to a
/// multiple of pi over two, the doubles nearest whole multiples of it,
/// and numbers too large to be brought into range in doubles. A function
/// of another family is to add the kinds its own noughts ask for.
/// </remarks>
internal static class SpreadNumbers
{
    /// <summary>How many numbers a block holds.</summary>
    public const int BlockSize = 65536;

    private const double QuarterTurn = 1.5707963267948966;
    private const ulong Mantissa = (1UL << 52) - 1;

    /// <summary>Gets what each kind is, in the order the kinds are made and written in.</summary>
    public static IReadOnlyList<string> Kinds { get; } =
    [
        "any number that is one",
        "spread evenly between -10 and 10",
        "small, of sizes spread evenly",
        "next to a multiple of a quarter turn",
        "the doubles nearest whole quarter turns",
        "of two to the 31st and over, of sizes spread evenly",
        "the doubles nearest whole quarter turns of two to the 31st and over",
        "spread evenly between -184 and 172",
        "next to a whole number between -184 and 171",
        "next to one and to two",
        "next to a nought of the logarithm of gamma below nothing",
        "spread evenly between -6 and 28",
    ];

    // The doubles nearest the seventeen noughts the logarithm of the gamma
    // function has between minus two and minus ten and a half, as the
    // original's source has them.
    private static ReadOnlySpan<double> NoughtsBelowNothing =>
    [
        -2.4570247382208006, -2.7476826467274127, -3.14358088834998, -3.955294284858598,
        -4.039361839740537, -4.991544640560048, -5.0082181683225935, -5.998607480080875,
        -6.001385294453155, -6.999801507890638, -7.000198333407325, -7.999975197095821,
        -8.000024800270682, -8.999997244250977, -9.000002755714823, -9.99999972442663,
        -10.000000275573013,
    ];

    /// <summary>Gives what a block's numbers are drawn from: the first state of its generator.</summary>
    /// <param name="kind">The kind, by its place among the kinds.</param>
    /// <param name="block">The block, counted from nothing.</param>
    /// <returns>The state.</returns>
    public static ulong Seed(int kind, int block) => ((ulong)kind << 32) | (uint)block;

    /// <summary>Draws the next whole number of a block.</summary>
    /// <param name="state">The generator's state, which is moved on.</param>
    /// <returns>A whole number of 64 bits, every one as likely as another.</returns>
    public static ulong Draw(ref ulong state)
    {
        state += 0x9E3779B97F4A7C15;
        var mixed = state;
        mixed = (mixed ^ (mixed >> 30)) * 0xBF58476D1CE4E5B9;
        mixed = (mixed ^ (mixed >> 27)) * 0x94D049BB133111EB;
        return mixed ^ (mixed >> 31);
    }

    /// <summary>Makes a number of one kind from a whole number drawn.</summary>
    /// <param name="kind">The kind, by its place among the kinds.</param>
    /// <param name="drawn">The whole number drawn.</param>
    /// <returns>The number.</returns>
    /// <exception cref="ArgumentOutOfRangeException">There is no such kind.</exception>
    public static double Make(int kind, ulong drawn)
    {
        switch (kind)
        {
            case 0:
                // Any bits, but those of infinity and of what is no number.
                return BitConverter.UInt64BitsToDouble(((drawn >> 52) & 0x7ff) == 0x7ff ? drawn & ~(1UL << 62) : drawn);
            case 1:
                // A whole number of 53 bits either side of nothing, times
                // ten over two to the 52nd.
                return ((long)(drawn >> 11) - (1L << 52)) * 2.2204460492503131e-15;
            case 2:
                // From two to the minus 27th to two to the minus 5th.
                return BitConverter.UInt64BitsToDouble(((drawn & 1) << 63) | ((996 + ((drawn >> 53) % 22)) << 52) | ((drawn >> 1) & Mantissa));
            case 3:
            {
                // A multiple under two to the 20th, and away from it by
                // from two to the minus 6th down to two to the minus 61st.
                var away = BitConverter.UInt64BitsToDouble(((drawn >> 63) << 63) | ((1017 - ((drawn >> 20) % 56)) << 52) | (((drawn >> 26) << 14) & Mantissa));
                var turn = (drawn & 0xFFFFF) * QuarterTurn;
                var near = turn + away;
                return ((drawn >> 62) & 1) == 0 ? near : -near;
            }

            case 4:
            {
                var turn = (drawn & 0x3FFFFFFF) * QuarterTurn;
                return (drawn >> 63) == 0 ? turn : -turn;
            }

            case 5:
                // From two to the 31st to the largest there is.
                return BitConverter.UInt64BitsToDouble(((drawn & 1) << 63) | ((1054 + ((drawn >> 53) % 992)) << 52) | ((drawn >> 1) & Mantissa));
            case 6:
                return ((1UL << 31) + (drawn & ((1UL << 46) - 1))) * QuarterTurn;
            case 7:
                // Where the gamma function is neither past the largest
                // number nor nothing: a whole number of 53 bits, times
                // 356 over two to the 53rd, from minus 184 up.
                return -184.0 + ((drawn >> 11) * (356.0 / (1UL << 53)));
            case 8:
            {
                // A whole number there, and away from it by from two to
                // the minus 3rd down to two to the minus 52nd, either
                // side: the gamma function has a pole at nothing and at
                // each whole number below it.
                var away = BitConverter.UInt64BitsToDouble(((drawn >> 63) << 63) | ((1020 - ((drawn >> 20) % 50)) << 52) | (((drawn >> 26) << 14) & Mantissa));
                return ((long)((drawn & 0xFFFF) % 356) - 184) + away;
            }

            case 9:
            {
                // One or two, and away from it by from two to the minus
                // 3rd down to two to the minus 52nd, either side: the
                // logarithm of the gamma function is nothing at both.
                var away = BitConverter.UInt64BitsToDouble(((drawn >> 63) << 63) | ((1020 - ((drawn >> 20) % 50)) << 52) | (((drawn >> 26) << 14) & Mantissa));
                return (1 + (long)(drawn & 1)) + away;
            }

            case 10:
            {
                // One of the seventeen noughts, and away from it by from
                // two to the minus 8th down to two to the minus 52nd,
                // either side.
                var away = BitConverter.UInt64BitsToDouble(((drawn >> 63) << 63) | ((1015 - ((drawn >> 20) % 45)) << 52) | (((drawn >> 26) << 14) & Mantissa));
                return NoughtsBelowNothing[(int)((drawn & 0xFFFF) % 17)] + away;
            }

            case 11:
                // Where the complement of the error function is neither
                // two nor nothing: a whole number of 53 bits, times 34
                // over two to the 53rd, from minus six up.
                return -6.0 + ((drawn >> 11) * (34.0 / (1UL << 53)));
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such kind of number.");
        }
    }
}
