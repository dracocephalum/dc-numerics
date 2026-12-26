// SPDX-License-Identifier: Apache-2.0 AND SunPro
// Part of Dracocephalum.Numerics. Ported from FreeBSD's lib/msun/src/s_erff.c,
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
public static partial class SpecialFunctions
{
    /// <summary>
    /// The error function and its complement in single precision, as the C
    /// library they are ported from works them out: a ratio of two polynomials
    /// chosen by the size of the argument, each fitted to its stretch, with an
    /// error below one unit in the last place.
    /// <see cref="SpecialFunctions"/> is what a caller uses.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The stretches, for the size of the argument: below 0.84375, erf is
    /// <c>x + x R(x*x)</c>; from there to 1.25 it is a constant near erf(1)
    /// and a ratio in <c>|x| - 1</c>; from there on erfc is
    /// <c>exp(-x*x - 0.5625 + R/S) / x</c> with the ratio in <c>1/(x*x)</c>,
    /// one fit up to 1/0.35 and another past it; past 4, erf is one to the
    /// last place, and past 11 erfc is nothing. Every step is taken in
    /// single precision, with polynomials fitted for it.
    /// </para>
    /// <para>
    /// The original raises a floating-point flag where a result is not exact
    /// or is too small to hold. The platform reads no such flag, so the
    /// routine tells what it is given each one the original raises. The tails call the library's own
    /// exponential, <see cref="ElementaryFunctions.ExponentialSingle"/>.
    /// </para>
    /// </remarks>
    private static class ErrorFunctionSingle
    {
        private const float Erx = 8.42697144e-01F; // 0x3f57bb00
        private const float Efx = 1.28379166e-01F; // 0x3e0375d4
        private const float Efx8 = 1.02703333e+00F; // 0x3f8375d4
        private const float Pp0 = 1.28379166e-01F; // 0x3e0375d4
        private const float Pp1 = -3.36030394e-01F; // 0xbeac0c2d
        private const float Pp2 = -1.86261395e-03F; // 0xbaf422f4
        private const float Qq1 = 3.12324315e-01F; // 0x3e9fe8f9
        private const float Qq2 = 2.16070414e-02F; // 0x3cb10140
        private const float Qq3 = -1.98859372e-03F; // 0xbb025311
        private const float Pa0 = 3.65041046e-06F; // 0x3674f993
        private const float Pa1 = 4.15109307e-01F; // 0x3ed48935
        private const float Pa2 = -2.09395722e-01F; // 0xbe566bd5
        private const float Pa3 = 8.67677554e-02F; // 0x3db1b34b
        private const float Qa1 = 4.95560974e-01F; // 0x3efdba2b
        private const float Qa2 = 3.71248513e-01F; // 0x3ebe1449
        private const float Qa3 = 3.92478965e-02F; // 0x3d20c267
        private const float Ra0 = -9.88156721e-03F; // 0xbc21e64c
        private const float Ra1 = -5.43658376e-01F; // 0xbf0b2d32
        private const float Ra2 = -1.66828310e+00F; // 0xbfd58a4d
        private const float Ra3 = -6.91554189e-01F; // 0xbf3109b2
        private const float Sa1 = 4.48581553e+00F; // 0x408f8bcd
        private const float Sa2 = 4.10799170e+00F; // 0x408374ab
        private const float Sa3 = 5.53855181e-01F; // 0x3f0dc974
        private const float Rb0 = -9.86496918e-03F; // 0xbc21a0ae
        private const float Rb1 = -5.48049808e-01F; // 0xbf0c4cfe
        private const float Rb2 = -1.84115684e+00F; // 0xbfebab07
        private const float Sb1 = 4.87132740e+00F; // 0x409be1ea
        private const float Sb2 = 3.04982710e+00F; // 0x4043305e
        private const float Sb3 = -7.61900663e-01F; // 0xbf430bec

        /// <summary>Gives the error function of a number.</summary>
        /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
        /// <param name="x">The number.</param>
        /// <param name="flags">Is told each flag the routine raises.</param>
        /// <returns>erf(x), between minus one and one; not a number where <paramref name="x"/> is not one.</returns>
        public static float Erf<TFlags>(float x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var hx = BitConverter.SingleToInt32Bits(x);
            var ix = hx & 0x7fffffff;
            if (ix >= 0x7f800000)
            {
                // Not a number stays one, and an infinity gives one of its sign.
                if (float.IsSignalingNaN(x))
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                var i = (int)((uint)hx >> 31) << 1;
                return (1 - i) + (1.0F / x);
            }

            // Of nothing the result is exact, and of no other number.
            if (x != 0.0F)
            {
                flags.Raise(FloatingPointStatusFlags.Inexact);
            }

            if (ix < 0x3f580000)
            {
                // |x| < 0.84375
                if (ix < 0x38800000)
                {
                    // |x| < 2**-14: the first term of the series alone. The
                    // smallest are scaled so that nothing is lost on the way.
                    if (ix >= 0x04000000)
                    {
                        return x + (Efx * x);
                    }

                    var scaled = Efx8 * x;
                    var sum = (8 * x) + scaled;
                    var least = sum / 8;

                    // Underflow is a result too small to hold in full that lost
                    // bits; in double precision both steps are exact to compare with.
                    if ((float.IsSubnormal(scaled) && (double)scaled != (double)Efx8 * x) || (float.IsSubnormal(least) && (double)least != (double)sum / 8))
                    {
                        flags.Raise(FloatingPointStatusFlags.Underflow);
                    }

                    return least;
                }

                var z = x * x;
                var r = Pp0 + (z * (Pp1 + (z * Pp2)));
                var s = 1.0F + (z * (Qq1 + (z * (Qq2 + (z * Qq3)))));
                var y = r / s;
                return x + (x * y);
            }

            if (ix < 0x3fa00000)
            {
                // 0.84375 <= |x| < 1.25
                var s = MathF.Abs(x) - 1.0F;
                var p = Pa0 + (s * (Pa1 + (s * (Pa2 + (s * Pa3)))));
                var q = 1.0F + (s * (Qa1 + (s * (Qa2 + (s * Qa3)))));
                return hx >= 0 ? Erx + (p / q) : -Erx - (p / q);
            }

            if (ix >= 0x40800000)
            {
                // |x| >= 4: one to the last place.
                return hx >= 0 ? 1.0F : -1.0F;
            }

            var tail = GetTail(MathF.Abs(x), ref flags, ix < 0x4036db8c);
            return hx >= 0 ? 1.0F - tail : tail - 1.0F;
        }

        /// <summary>Gives the complement of the error function of a number, one less erf, worked out so that it keeps its digits where erf is near one.</summary>
        /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
        /// <param name="x">The number.</param>
        /// <param name="flags">Is told each flag the routine raises.</param>
        /// <returns>erfc(x), between nothing and two; not a number where <paramref name="x"/> is not one.</returns>
        public static float Erfc<TFlags>(float x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var hx = BitConverter.SingleToInt32Bits(x);
            var ix = hx & 0x7fffffff;
            if (ix >= 0x7f800000)
            {
                // Not a number stays one; plus infinity gives nothing and minus infinity two.
                if (float.IsSignalingNaN(x))
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return (float)((int)((uint)hx >> 31) << 1) + (1.0F / x);
            }

            // Of nothing the result is exact, and of no other number.
            if (x != 0.0F)
            {
                flags.Raise(FloatingPointStatusFlags.Inexact);
            }

            if (ix < 0x3f580000)
            {
                // |x| < 0.84375
                if (ix < 0x33800000)
                {
                    // |x| < 2**-24
                    return 1.0F - x;
                }

                var z = x * x;
                var r = Pp0 + (z * (Pp1 + (z * Pp2)));
                var s = 1.0F + (z * (Qq1 + (z * (Qq2 + (z * Qq3)))));
                var y = r / s;
                if (hx < 0x3e800000)
                {
                    // x < 1/4
                    return 1.0F - (x + (x * y));
                }

                r = x * y;
                r += x - 0.5F;
                return 0.5F - r;
            }

            if (ix < 0x3fa00000)
            {
                // 0.84375 <= |x| < 1.25
                var s = MathF.Abs(x) - 1.0F;
                var p = Pa0 + (s * (Pa1 + (s * (Pa2 + (s * Pa3)))));
                var q = 1.0F + (s * (Qa1 + (s * (Qa2 + (s * Qa3)))));
                if (hx >= 0)
                {
                    var below = 1.0F - Erx;
                    return below - (p / q);
                }

                var above = Erx + (p / q);
                return 1.0F + above;
            }

            if (ix < 0x41300000)
            {
                // |x| < 11
                var isNear = ix < 0x4036db8c;
                if (!isNear && hx < 0 && ix >= 0x40a00000)
                {
                    // x < -5: two to the last place.
                    return 2.0F;
                }

                var tail = GetTail(MathF.Abs(x), ref flags, isNear);
                if (hx <= 0)
                {
                    return 2.0F - tail;
                }

                if (float.IsSubnormal(tail) || tail == 0.0F)
                {
                    flags.Raise(FloatingPointStatusFlags.Underflow);
                }

                return tail;
            }

            // Past 11 either way: nothing, too small to hold, or two.
            if (hx > 0)
            {
                flags.Raise(FloatingPointStatusFlags.Underflow);
                return 0.0F;
            }

            return 2.0F;
        }

        // erfc of a number that is not negative, from 1.25 on: the one fit
        // below 1/0.35 and the other from there. The exponential is taken in
        // two parts, of the number cut to its upper bits and of what is left,
        // so that the square loses nothing.
        private static float GetTail<TFlags>(float x, ref TFlags flags, bool isNear)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var s = 1.0F / (x * x);
            float r;
            float d;
            if (isNear)
            {
                r = Ra0 + (s * (Ra1 + (s * (Ra2 + (s * Ra3)))));
                d = 1.0F + (s * (Sa1 + (s * (Sa2 + (s * Sa3)))));
            }
            else
            {
                r = Rb0 + (s * (Rb1 + (s * Rb2)));
                d = 1.0F + (s * (Sb1 + (s * (Sb2 + (s * Sb3)))));
            }

            var z = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(x) & unchecked((int)0xffffe000));
            return ElementaryFunctions.ExponentialSingle.Exp((-z * z) - 0.5625F, ref flags) * ElementaryFunctions.ExponentialSingle.Exp(((z - x) * (z + x)) + (r / d), ref flags) / x;
        }
    }
}
