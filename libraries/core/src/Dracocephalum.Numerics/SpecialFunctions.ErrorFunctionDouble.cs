// SPDX-License-Identifier: Apache-2.0 AND SunPro
// Part of Dracocephalum.Numerics. Ported from FreeBSD's lib/msun/src/s_erf.c,
// whose notice follows and is kept with it:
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
    /// The error function and its complement in double precision, as the C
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
    /// one fit up to 1/0.35 and another past it; past 6, erf is one to the
    /// last place, and past 28 erfc is nothing.
    /// </para>
    /// <para>
    /// The original raises a floating-point flag where a result is not exact
    /// or is too small to hold. The platform reads no such flag, so the
    /// routine tells what it is given each one the original raises. The tails call the library's own
    /// exponential, <see cref="ElementaryFunctions.ExponentialDouble"/>.
    /// </para>
    /// </remarks>
    private static class ErrorFunctionDouble
    {
        private const double Erx = 8.45062911510467529297e-01; // 0x3FEB0AC1, 0x60000000
        private const double Efx = 1.28379167095512586316e-01; // 0x3FC06EBA, 0x8214DB69
        private const double Efx8 = 1.02703333676410069053e+00; // 0x3FF06EBA, 0x8214DB69
        private const double Pp0 = 1.28379167095512558561e-01; // 0x3FC06EBA, 0x8214DB68
        private const double Pp1 = -3.25042107247001499370e-01; // 0xBFD4CD7D, 0x691CB913
        private const double Pp2 = -2.84817495755985104766e-02; // 0xBF9D2A51, 0xDBD7194F
        private const double Pp3 = -5.77027029648944159157e-03; // 0xBF77A291, 0x236668E4
        private const double Pp4 = -2.37630166566501626084e-05; // 0xBEF8EAD6, 0x120016AC
        private const double Qq1 = 3.97917223959155352819e-01; // 0x3FD97779, 0xCDDADC09
        private const double Qq2 = 6.50222499887672944485e-02; // 0x3FB0A54C, 0x5536CEBA
        private const double Qq3 = 5.08130628187576562776e-03; // 0x3F74D022, 0xC4D36B0F
        private const double Qq4 = 1.32494738004321644526e-04; // 0x3F215DC9, 0x221C1A10
        private const double Qq5 = -3.96022827877536812320e-06; // 0xBED09C43, 0x42A26120
        private const double Pa0 = -2.36211856075265944077e-03; // 0xBF6359B8, 0xBEF77538
        private const double Pa1 = 4.14856118683748331666e-01; // 0x3FDA8D00, 0xAD92B34D
        private const double Pa2 = -3.72207876035701323847e-01; // 0xBFD7D240, 0xFBB8C3F1
        private const double Pa3 = 3.18346619901161753674e-01; // 0x3FD45FCA, 0x805120E4
        private const double Pa4 = -1.10894694282396677476e-01; // 0xBFBC6398, 0x3D3E28EC
        private const double Pa5 = 3.54783043256182359371e-02; // 0x3FA22A36, 0x599795EB
        private const double Pa6 = -2.16637559486879084300e-03; // 0xBF61BF38, 0x0A96073F
        private const double Qa1 = 1.06420880400844228286e-01; // 0x3FBB3E66, 0x18EEE323
        private const double Qa2 = 5.40397917702171048937e-01; // 0x3FE14AF0, 0x92EB6F33
        private const double Qa3 = 7.18286544141962662868e-02; // 0x3FB2635C, 0xD99FE9A7
        private const double Qa4 = 1.26171219808761642112e-01; // 0x3FC02660, 0xE763351F
        private const double Qa5 = 1.36370839120290507362e-02; // 0x3F8BEDC2, 0x6B51DD1C
        private const double Qa6 = 1.19844998467991074170e-02; // 0x3F888B54, 0x5735151D
        private const double Ra0 = -9.86494403484714822705e-03; // 0xBF843412, 0x600D6435
        private const double Ra1 = -6.93858572707181764372e-01; // 0xBFE63416, 0xE4BA7360
        private const double Ra2 = -1.05586262253232909814e+01; // 0xC0251E04, 0x41B0E726
        private const double Ra3 = -6.23753324503260060396e+01; // 0xC04F300A, 0xE4CBA38D
        private const double Ra4 = -1.62396669462573470355e+02; // 0xC0644CB1, 0x84282266
        private const double Ra5 = -1.84605092906711035994e+02; // 0xC067135C, 0xEBCCABB2
        private const double Ra6 = -8.12874355063065934246e+01; // 0xC0545265, 0x57E4D2F2
        private const double Ra7 = -9.81432934416914548592e+00; // 0xC023A0EF, 0xC69AC25C
        private const double Sa1 = 1.96512716674392571292e+01; // 0x4033A6B9, 0xBD707687
        private const double Sa2 = 1.37657754143519042600e+02; // 0x4061350C, 0x526AE721
        private const double Sa3 = 4.34565877475229228821e+02; // 0x407B290D, 0xD58A1A71
        private const double Sa4 = 6.45387271733267880336e+02; // 0x40842B19, 0x21EC2868
        private const double Sa5 = 4.29008140027567833386e+02; // 0x407AD021, 0x57700314
        private const double Sa6 = 1.08635005541779435134e+02; // 0x405B28A3, 0xEE48AE2C
        private const double Sa7 = 6.57024977031928170135e+00; // 0x401A47EF, 0x8E484A93
        private const double Sa8 = -6.04244152148580987438e-02; // 0xBFAEEFF2, 0xEE749A62
        private const double Rb0 = -9.86494292470009928597e-03; // 0xBF843412, 0x39E86F4A
        private const double Rb1 = -7.99283237680523006574e-01; // 0xBFE993BA, 0x70C285DE
        private const double Rb2 = -1.77579549177547519889e+01; // 0xC031C209, 0x555F995A
        private const double Rb3 = -1.60636384855821916062e+02; // 0xC064145D, 0x43C5ED98
        private const double Rb4 = -6.37566443368389627722e+02; // 0xC083EC88, 0x1375F228
        private const double Rb5 = -1.02509513161107724954e+03; // 0xC0900461, 0x6A2E5992
        private const double Rb6 = -4.83519191608651397019e+02; // 0xC07E384E, 0x9BDC383F
        private const double Sb1 = 3.03380607434824582924e+01; // 0x403E568B, 0x261D5190
        private const double Sb2 = 3.25792512996573918826e+02; // 0x40745CAE, 0x221B9F0A
        private const double Sb3 = 1.53672958608443695994e+03; // 0x409802EB, 0x189D5118
        private const double Sb4 = 3.19985821950859553908e+03; // 0x40A8FFB7, 0x688C246A
        private const double Sb5 = 2.55305040643316442583e+03; // 0x40A3F219, 0xCEDF3BE6
        private const double Sb6 = 4.74528541206955367215e+02; // 0x407DA874, 0xE79FE763
        private const double Sb7 = -2.24409524465858183362e+01; // 0xC03670E2, 0x42712D62

        /// <summary>Gives the error function of a number.</summary>
        /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
        /// <param name="x">The number.</param>
        /// <param name="flags">Is told each flag the routine raises.</param>
        /// <returns>erf(x), between minus one and one; not a number where <paramref name="x"/> is not one.</returns>
        public static double Erf<TFlags>(double x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var hx = GetHighWord(x);
            var ix = hx & 0x7fffffff;
            if (ix >= 0x7ff00000)
            {
                // Not a number stays one, and an infinity gives one of its sign.
                if (double.IsSignalingNaN(x))
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                var i = (int)((uint)hx >> 31) << 1;
                return (1 - i) + (1.0 / x);
            }

            // Of nothing the result is exact, and of no other number.
            if (x != 0.0)
            {
                flags.Raise(FloatingPointStatusFlags.Inexact);
            }

            if (ix < 0x3feb0000)
            {
                // |x| < 0.84375
                if (ix < 0x3e300000)
                {
                    // |x| < 2**-28: the first term of the series alone. The
                    // smallest are scaled so that nothing is lost on the way.
                    if (ix >= 0x00800000)
                    {
                        return x + (Efx * x);
                    }

                    var scaled = Efx8 * x;
                    var sum = (8 * x) + scaled;
                    var least = sum / 8;
                    if ((double.IsSubnormal(scaled) && IsLossyProduct(Efx8, x, scaled)) || (double.IsSubnormal(least) && least * 8 != sum))
                    {
                        flags.Raise(FloatingPointStatusFlags.Underflow);
                    }

                    return least;
                }

                var z = x * x;
                var r = Pp0 + (z * (Pp1 + (z * (Pp2 + (z * (Pp3 + (z * Pp4)))))));
                var s = 1.0 + (z * (Qq1 + (z * (Qq2 + (z * (Qq3 + (z * (Qq4 + (z * Qq5)))))))));
                var y = r / s;
                return x + (x * y);
            }

            if (ix < 0x3ff40000)
            {
                // 0.84375 <= |x| < 1.25
                var s = Math.Abs(x) - 1.0;
                var p = Pa0 + (s * (Pa1 + (s * (Pa2 + (s * (Pa3 + (s * (Pa4 + (s * (Pa5 + (s * Pa6)))))))))));
                var q = 1.0 + (s * (Qa1 + (s * (Qa2 + (s * (Qa3 + (s * (Qa4 + (s * (Qa5 + (s * Qa6)))))))))));
                return hx >= 0 ? Erx + (p / q) : -Erx - (p / q);
            }

            if (ix >= 0x40180000)
            {
                // |x| >= 6: one to the last place.
                return hx >= 0 ? 1.0 : -1.0;
            }

            var tail = GetTail(Math.Abs(x), ref flags, ix < 0x4006DB6E);
            return hx >= 0 ? 1.0 - tail : tail - 1.0;
        }

        /// <summary>Gives the complement of the error function of a number, one less erf, worked out so that it keeps its digits where erf is near one.</summary>
        /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
        /// <param name="x">The number.</param>
        /// <param name="flags">Is told each flag the routine raises.</param>
        /// <returns>erfc(x), between nothing and two; not a number where <paramref name="x"/> is not one.</returns>
        public static double Erfc<TFlags>(double x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var hx = GetHighWord(x);
            var ix = hx & 0x7fffffff;
            if (ix >= 0x7ff00000)
            {
                // Not a number stays one; plus infinity gives nothing and minus infinity two.
                if (double.IsSignalingNaN(x))
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return (double)((int)((uint)hx >> 31) << 1) + (1.0 / x);
            }

            // Of nothing the result is exact, and of no other number.
            if (x != 0.0)
            {
                flags.Raise(FloatingPointStatusFlags.Inexact);
            }

            if (ix < 0x3feb0000)
            {
                // |x| < 0.84375
                if (ix < 0x3c700000)
                {
                    // |x| < 2**-56
                    return 1.0 - x;
                }

                var z = x * x;
                var r = Pp0 + (z * (Pp1 + (z * (Pp2 + (z * (Pp3 + (z * Pp4)))))));
                var s = 1.0 + (z * (Qq1 + (z * (Qq2 + (z * (Qq3 + (z * (Qq4 + (z * Qq5)))))))));
                var y = r / s;
                if (hx < 0x3fd00000)
                {
                    // x < 1/4
                    return 1.0 - (x + (x * y));
                }

                r = x * y;
                r += x - 0.5;
                return 0.5 - r;
            }

            if (ix < 0x3ff40000)
            {
                // 0.84375 <= |x| < 1.25
                var s = Math.Abs(x) - 1.0;
                var p = Pa0 + (s * (Pa1 + (s * (Pa2 + (s * (Pa3 + (s * (Pa4 + (s * (Pa5 + (s * Pa6)))))))))));
                var q = 1.0 + (s * (Qa1 + (s * (Qa2 + (s * (Qa3 + (s * (Qa4 + (s * (Qa5 + (s * Qa6)))))))))));
                if (hx >= 0)
                {
                    var below = 1.0 - Erx;
                    return below - (p / q);
                }

                var above = Erx + (p / q);
                return 1.0 + above;
            }

            if (ix < 0x403c0000)
            {
                // |x| < 28
                var isNear = ix < 0x4006DB6D;
                if (!isNear && hx < 0 && ix >= 0x40180000)
                {
                    // x < -6: two to the last place.
                    return 2.0;
                }

                var tail = GetTail(Math.Abs(x), ref flags, isNear);
                if (hx <= 0)
                {
                    return 2.0 - tail;
                }

                if (double.IsSubnormal(tail) || tail == 0.0)
                {
                    flags.Raise(FloatingPointStatusFlags.Underflow);
                }

                return tail;
            }

            // Past 28 either way: nothing, too small to hold, or two.
            if (hx > 0)
            {
                flags.Raise(FloatingPointStatusFlags.Underflow);
                return 0.0;
            }

            return 2.0;
        }

        // erfc of a number that is not negative, from 1.25 on: the one fit
        // below 1/0.35 and the other from there. The exponential is taken in
        // two parts, of the number cut to its upper half and of what is left,
        // so that the square loses nothing.
        private static double GetTail<TFlags>(double x, ref TFlags flags, bool isNear)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var s = 1.0 / (x * x);
            double r;
            double d;
            if (isNear)
            {
                r = Ra0 + (s * (Ra1 + (s * (Ra2 + (s * (Ra3 + (s * (Ra4 + (s * (Ra5 + (s * (Ra6 + (s * Ra7)))))))))))));
                d = 1.0 + (s * (Sa1 + (s * (Sa2 + (s * (Sa3 + (s * (Sa4 + (s * (Sa5 + (s * (Sa6 + (s * (Sa7 + (s * Sa8)))))))))))))));
            }
            else
            {
                r = Rb0 + (s * (Rb1 + (s * (Rb2 + (s * (Rb3 + (s * (Rb4 + (s * (Rb5 + (s * Rb6)))))))))));
                d = 1.0 + (s * (Sb1 + (s * (Sb2 + (s * (Sb3 + (s * (Sb4 + (s * (Sb5 + (s * (Sb6 + (s * Sb7)))))))))))));
            }

            var z = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(x) & unchecked((long)0xFFFFFFFF00000000UL));
            return ElementaryFunctions.ExponentialDouble.Exp((-z * z) - 0.5625, ref flags) * ElementaryFunctions.ExponentialDouble.Exp(((z - x) * (z + x)) + (r / d), ref flags) / x;
        }

        // Whether a product too small to hold in full lost bits, which is what
        // underflow is. Both are scaled up to where nothing is too small: the
        // product there is exact or it is not, and the small one is the same
        // number or it is not.
        private static bool IsLossyProduct(double factor, double tiny, double product)
        {
            const double Up = 1.60693804425899027554e+60; // 2**200
            var scaled = tiny * Up;
            var wide = factor * scaled;
            return Math.FusedMultiplyAdd(factor, scaled, -wide) != 0.0 || product * Up != wide;
        }

        // The upper 32 bits of a number: its sign, its exponent and the top of its fraction.
        private static int GetHighWord(double x) => (int)(BitConverter.DoubleToInt64Bits(x) >> 32);
    }
}
