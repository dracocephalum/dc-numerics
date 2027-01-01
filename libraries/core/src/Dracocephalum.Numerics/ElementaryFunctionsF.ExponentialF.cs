// SPDX-License-Identifier: Apache-2.0 AND SunPro
// Part of Dracocephalum.Numerics. Ported from FreeBSD's lib/msun/src/e_expf.c,
// the conversion to single precision by Ian Lance Taylor of Cygnus Support, whose
// notice follows and is kept with it:
//
// ====================================================
// Copyright (C) 1993 by Sun Microsystems, Inc. All rights reserved.
//
// Developed at SunPro, a Sun Microsystems, Inc. business.
// Permission to use, copy, modify, and distribute this
// software is freely granted, provided that this notice
// is preserved.
// ====================================================

#nullable enable

using System;

namespace Dracocephalum.Numerics;

/// <content>The routine of one source file, nested in the class a caller uses.</content>
public static partial class ElementaryFunctionsF
{
    /// <summary>
    /// The exponential in single precision, as the C library it is ported
    /// from works it out: the routine of <see cref="ElementaryFunctions.Exponential"/> with
    /// every step taken in single precision and a polynomial fitted for it.
    /// <see cref="ElementaryFunctions"/> is what a caller uses.
    /// </summary>
    /// <remarks>
    /// The original raises a floating-point flag where a result is not exact,
    /// too large or too small to hold. The platform reads no such flag, so the
    /// routine tells what it is given each one the original raises.
    /// </remarks>
    internal static class ExponentialF
    {
        private const float OverflowThreshold = 8.8721679688e+01F; // 0x42b17180
        private const float UnderflowThreshold = -1.0397208405e+02F; // 0xc2cff1b5
        private const float Ln2High = 6.9314575195e-01F; // 0x3f317200
        private const float Ln2Low = 1.4286067653e-06F; // 0x35bfbe8e
        private const float InverseLn2 = 1.4426950216e+00F; // 0x3fb8aa3b
        private const float P1 = 1.6666625440e-1F; // 0xaaaa8f.0p-26
        private const float P2 = -2.7667332906e-3F; // -0xb55215.0p-32
        private const float TwoToMinus100 = 7.8886090522e-31F; // 2**-100 = 0x0d800000

        /// <summary>Gives e raised to a number, and says what it raises.</summary>
        /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
        /// <param name="x">The number.</param>
        /// <param name="flags">Is told each flag the routine raises.</param>
        /// <returns>exp(x); infinity where it is too large to hold, nothing where it is too small, and not a number where <paramref name="x"/> is not one.</returns>
        public static float Exp<TFlags>(float x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var bits = BitConverter.SingleToInt32Bits(x);
            var isNegative = bits < 0;
            var hx = (uint)bits & 0x7fffffff;
            var hi = 0.0F;
            var lo = 0.0F;
            var k = 0;

            if (hx >= 0x42b17218)
            {
                // |x| >= 88.721...
                if (hx >= 0x7f800000)
                {
                    if (hx > 0x7f800000)
                    {
                        // Not a number stays one, and a signaling one is made quiet.
                        if (float.IsSignalingNaN(x))
                        {
                            flags.Raise(FloatingPointStatusFlags.Invalid);
                        }

                        return x + x;
                    }

                    // Plus infinity gives itself and minus infinity nothing.
                    return isNegative ? 0.0F : x;
                }

                if (x > OverflowThreshold)
                {
                    flags.Raise(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact);
                    return float.PositiveInfinity;
                }

                if (x < UnderflowThreshold)
                {
                    flags.Raise(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact);
                    return 0.0F;
                }
            }

            if (hx > 0x3eb17218)
            {
                // |x| > 0.5 ln2
                if (hx < 0x3F851592)
                {
                    // |x| < 1.5 ln2
                    hi = isNegative ? x + Ln2High : x - Ln2High;
                    lo = isNegative ? -Ln2Low : Ln2Low;
                    k = isNegative ? -1 : 1;
                }
                else
                {
                    k = (int)((InverseLn2 * x) + (isNegative ? -0.5F : 0.5F));
                    float t = k;
                    hi = x - (t * Ln2High);
                    lo = t * Ln2Low;
                }

                x = hi - lo;
            }
            else if (hx < 0x39000000)
            {
                // |x| < 2**-14: one and the number, which is exact for nothing alone.
                if (x != 0.0F)
                {
                    flags.Raise(FloatingPointStatusFlags.Inexact);
                }

                return 1.0F + x;
            }

            // x is now in the primary range, and no result from here is exact.
            flags.Raise(FloatingPointStatusFlags.Inexact);
            var square = x * x;
            var c = x - (square * (P1 + (square * P2)));
            if (k == 0)
            {
                return 1.0F - (((x * c) / (c - 2.0F)) - x);
            }

            var y = 1.0F - ((lo - ((x * c) / (2.0F - c))) - hi);
            if (k >= -125)
            {
                return k == 128 ? y * 2.0F * ToPowerOfTwo(127) : y * ToPowerOfTwo(k);
            }

            // The result is near or below the smallest number held in full:
            // it is scaled down last, and underflows where that loses bits,
            // which scaling it up again shows.
            var held = y * ToPowerOfTwo(k + 100);
            var small = held * TwoToMinus100;
            if (small * ToPowerOfTwo(100) != held)
            {
                flags.Raise(FloatingPointStatusFlags.Underflow);
            }

            return small;
        }

        // Two raised to a whole number, made of its bits.
        private static float ToPowerOfTwo(int exponent) => BitConverter.Int32BitsToSingle((0x7f + exponent) << 23);
    }
}
