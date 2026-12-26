// SPDX-License-Identifier: Apache-2.0 AND SunPro
// Part of Dracocephalum.Numerics. Ported from FreeBSD's lib/msun/src/e_exp.c,
// whose notice follows and is kept with it:
//
// ====================================================
// Copyright (C) 2004 by Sun Microsystems, Inc. All rights reserved.
//
// Permission to use, copy, modify, and distribute this
// software is freely granted, provided that this notice
// is preserved.
// ====================================================

#nullable enable

using System;

namespace Dracocephalum.Numerics;

/// <content>The routine of one source file, nested in the class a caller uses.</content>
public static partial class ElementaryFunctions
{
    /// <summary>
    /// The exponential in double precision, as the C library it is ported
    /// from works it out, with an error below one unit in the last place.
    /// <see cref="ElementaryFunctions"/> is what a caller uses.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The number is taken as <c>k ln2 + r</c>, with <c>r</c> no more than
    /// half of ln2 either way and kept as a high and a low part so that
    /// nothing of it is lost; <c>exp(r)</c> is a ratio built on one
    /// polynomial in <c>r*r</c>; and the result is that scaled by two to the
    /// <c>k</c>.
    /// </para>
    /// <para>
    /// The original raises a floating-point flag where a result is not exact,
    /// too large or too small to hold. The platform reads no such flag, so the
    /// routine tells what it is given each one the original raises.
    /// </para>
    /// </remarks>
    internal static class ExponentialDouble
    {
        private const double OverflowThreshold = 7.09782712893383973096e+02; // 0x40862E42, 0xFEFA39EF
        private const double UnderflowThreshold = -7.45133219101941108420e+02; // 0xc0874910, 0xD52D3051
        private const double Ln2High = 6.93147180369123816490e-01; // 0x3fe62e42, 0xfee00000
        private const double Ln2Low = 1.90821492927058770002e-10; // 0x3dea39ef, 0x35793c76
        private const double InverseLn2 = 1.44269504088896338700e+00; // 0x3ff71547, 0x652b82fe
        private const double P1 = 1.66666666666666019037e-01; // 0x3FC55555, 0x5555553E
        private const double P2 = -2.77777777770155933842e-03; // 0xBF66C16C, 0x16BEBD93
        private const double P3 = 6.61375632143793436117e-05; // 0x3F11566A, 0xAF25DE2C
        private const double P4 = -1.65339022054652515390e-06; // 0xBEBBBD41, 0xC5D26BF1
        private const double P5 = 4.13813679705723846039e-08; // 0x3E663769, 0x72BEA4D0
        private const double TwoToMinus1000 = 9.33263618503218878990e-302; // 2**-1000 = 0x01700000, 0

        /// <summary>Gives e raised to a number, and says what it raises.</summary>
        /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
        /// <param name="x">The number.</param>
        /// <param name="flags">Is told each flag the routine raises.</param>
        /// <returns>exp(x); infinity where it is too large to hold, nothing where it is too small, and not a number where <paramref name="x"/> is not one.</returns>
        public static double Exp<TFlags>(double x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var bits = BitConverter.DoubleToInt64Bits(x);
            var isNegative = bits < 0;
            var hx = (uint)(bits >> 32) & 0x7fffffff;
            var hi = 0.0;
            var lo = 0.0;
            var k = 0;

            if (hx >= 0x40862E42)
            {
                // |x| >= 709.78...
                if (hx >= 0x7ff00000)
                {
                    if (((hx & 0xfffff) | (uint)bits) != 0)
                    {
                        // Not a number stays one, and a signaling one is made quiet.
                        if (double.IsSignalingNaN(x))
                        {
                            flags.Raise(FloatingPointStatusFlags.Invalid);
                        }

                        return x + x;
                    }

                    // Plus infinity gives itself and minus infinity nothing.
                    return isNegative ? 0.0 : x;
                }

                if (x > OverflowThreshold)
                {
                    flags.Raise(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact);
                    return double.PositiveInfinity;
                }

                if (x < UnderflowThreshold)
                {
                    flags.Raise(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact);
                    return 0.0;
                }
            }

            if (hx > 0x3fd62e42)
            {
                // |x| > 0.5 ln2
                if (hx < 0x3FF0A2B2)
                {
                    // |x| < 1.5 ln2
                    hi = isNegative ? x + Ln2High : x - Ln2High;
                    lo = isNegative ? -Ln2Low : Ln2Low;
                    k = isNegative ? -1 : 1;
                }
                else
                {
                    k = (int)((InverseLn2 * x) + (isNegative ? -0.5 : 0.5));
                    double t = k;
                    hi = x - (t * Ln2High);
                    lo = t * Ln2Low;
                }

                x = hi - lo;
            }
            else if (hx < 0x3e300000)
            {
                // |x| < 2**-28: one and the number, which is exact for nothing alone.
                if (x != 0.0)
                {
                    flags.Raise(FloatingPointStatusFlags.Inexact);
                }

                return 1.0 + x;
            }

            // x is now in the primary range, and no result from here is exact.
            flags.Raise(FloatingPointStatusFlags.Inexact);
            var square = x * x;
            var c = x - (square * (P1 + (square * (P2 + (square * (P3 + (square * (P4 + (square * P5)))))))));
            if (k == 0)
            {
                return 1.0 - (((x * c) / (c - 2.0)) - x);
            }

            var y = 1.0 - ((lo - ((x * c) / (2.0 - c))) - hi);
            if (k >= -1021)
            {
                return k == 1024 ? y * 2.0 * ToPowerOfTwo(1023) : y * ToPowerOfTwo(k);
            }

            // The result is near or below the smallest number held in full:
            // it is scaled down last, and underflows where that loses bits,
            // which scaling it up again shows.
            var held = y * ToPowerOfTwo(k + 1000);
            var small = held * TwoToMinus1000;
            if (small * ToPowerOfTwo(1000) != held)
            {
                flags.Raise(FloatingPointStatusFlags.Underflow);
            }

            return small;
        }

        // Two raised to a whole number, made of its bits.
        private static double ToPowerOfTwo(int exponent) => BitConverter.Int64BitsToDouble((long)(0x3ff + exponent) << 52);
    }
}
