// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary32/tgamma/tgammaf.c (https://core-math.gitlabpages.inria.fr/),
// whose notice follows and is kept with it:
//
// Copyright (c) 2023-2025 Alexei Sibidanov.
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

#nullable enable

using System;
using System.Runtime.CompilerServices;

namespace Dracocephalum.Numerics;

/// <content>The routine of one source file, nested in the class a caller uses.</content>
public static partial class SpecialFunctionsF
{
    /// <summary>
    /// The gamma function in single precision, rounded correctly: the
    /// number a <see cref="float"/> can hold that is nearest the true
    /// value, for every number. <see cref="SpecialFunctions"/> is what a
    /// caller uses.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It is worked out in double precision and rounded once: below two
    /// to the minus 18th, one over the number and two terms of a series;
    /// elsewhere a series about two and seven eighths of the number
    /// brought there by whole steps, times or over the product of the
    /// numbers it stepped across. A double has 29 bits more than the
    /// result, which settles every number but three: those are so near
    /// half way between two numbers that the double cannot tell which way
    /// they round, and the routine keeps what each gives in a table.
    /// There are few enough numbers of single precision for every one to
    /// have been tried, which is how the three are known and the rest
    /// held.
    /// </para>
    /// <para>
    /// Each step is as the original writes it, none fused: with no exact
    /// way behind it, the double worked out is to be the original's to
    /// the bit. Gamma of a whole number is read from a table of the
    /// products of whole numbers, which is this library's and not the
    /// original's, as in double precision.
    /// </para>
    /// </remarks>
    internal static class GammaFunctionF
    {
        // The three terms of the series of gamma less one over the number,
        // for a number next to nothing.
        private const double SmallConstant = 0.5772156649015329;
        private const double SmallFirst = 0.9890559953279725;
        private const double SmallSecond = 0.9074790760808863;

        // The least number whose gamma is past the largest number of single precision.
        private const float OverflowsFrom = 35.04010009765625F;

        // The numbers whose gamma the double cannot settle, by their bits. The
        // original keeps ten: the other seven are for the ways of rounding
        // that are not to nearest, which the platform has none of.
        private static ReadOnlySpan<uint> HardNumbers => [668894889U, 669013109U, 1105757905U];

        // What the gamma of each is, by its bits.
        private static ReadOnlySpan<uint> HardResults => [1460879667U, 1460802065U, 1889110453U];

        // The product of the whole numbers up to each from nothing to 34,
        // rounded once: gamma of the whole number one above. They are not
        // the original's, and were worked out in whole numbers of any
        // size; a test holds each to that.
        private static ReadOnlySpan<float> ProductsOfWholeNumbers =>
        [
            1.0F, 1.0F, 2.0F, 6.0F, 24.0F, 120.0F, 720.0F, 5040.0F, 40320.0F, 362880.0F, 3628800.0F,
            39916800.0F, 479001600.0F, 6.227021E+09F, 8.717829E+10F, 1.3076744E+12F, 2.092279E+13F,
            3.556874E+14F, 6.4023735E+15F, 1.21645105E+17F, 2.432902E+18F, 5.109094E+19F, 1.1240007E+21F,
            2.5852017E+22F, 6.204484E+23F, 1.551121E+25F, 4.0329146E+26F, 1.0888869E+28F, 3.0488835E+29F,
            8.841762E+30F, 2.6525285E+32F, 8.2228384E+33F, 2.6313083E+35F, 8.683318E+36F, 2.952328E+38F,
        ];

        // The series of gamma about two and seven eighths.
        private static ReadOnlySpan<double> Series =>
        [
            1.7877108988969403, 1.5591939012079508, 1.0510493266811867, 0.47065801829337245,
            0.18881863831977497, 0.058831548411746724, 0.017825943652294146, 0.004228758148929772,
            0.001097917853717287, 0.00019456568933897892, 5.197131759674315E-05, 4.914144140610218E-06,
            2.437173471710669E-06, -1.4461519623063317E-07, 1.8260131876052383E-07, -4.919948895618967E-08,
        ];

        /// <summary>Gives the gamma of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
        /// <typeparam name="TFlags">What is told the flags.</typeparam>
        /// <param name="x">The number.</param>
        /// <param name="flags">Is told each flag raised.</param>
        /// <returns>The number nearest gamma(x) that the type can hold.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static float Gamma<TFlags>(float x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var bits = BitConverter.SingleToUInt32Bits(x);
            var magnitude = bits << 1;
            if (magnitude >= 0xffu << 24 || magnitude < 0x6d000000u)
            {
                return GiveOfTinyOrNoOrdinaryNumber(x, bits, ref flags);
            }

            var floor = MathF.Floor(x);
            if (x >= OverflowsFrom)
            {
                flags.Raise(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact);
                return float.PositiveInfinity;
            }

            if (floor == x)
            {
                return GiveOfWhole(x, ref flags);
            }

            if (x < -42.0f)
            {
                // Below minus 42 the size of gamma is under two to the
                // minus 151st: nothing, with the sign gamma has there.
                flags.Raise(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact);
                return ((int)floor & 1) == 0 ? 0.0f : -0.0f;
            }

            // The series about two and seven eighths, of the number
            // brought there by whole steps.
            double z = x;
            var c = Series;
            var m = z - 2.875;
            var steps = Math.Round(m);
            var step = Math.CopySign(1.0, steps);
            var d = m - steps;
            var d2 = d * d;
            var d4 = d2 * d2;
            var d8 = d4 * d4;
            var f = (c[0] + (d * c[1])) + (d2 * (c[2] + (d * c[3]))) + (d4 * ((c[4] + (d * c[5])) + (d2 * (c[6] + (d * c[7])))))
                + (d8 * ((c[8] + (d * c[9])) + (d2 * (c[10] + (d * c[11]))) + (d4 * ((c[12] + (d * c[13])) + (d2 * (c[14] + (d * c[15])))))));
            var count = (int)Math.Abs(steps);
            var w = 1.0;
            if (count != 0)
            {
                z -= 0.5 + (step * 0.5);
                w = z;
                for (var j = count - 1; j != 0; j--)
                {
                    z -= step;
                    w *= z;
                }
            }

            if (steps <= -0.5)
            {
                w = 1 / w;
            }

            f *= w;
            var result = (float)f;

            // Too small to hold in full where it has no exponent of its own.
            flags.Raise(BitConverter.SingleToUInt32Bits(result) << 1 < 0x01000000u
                ? FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact
                : FloatingPointStatusFlags.Inexact);

            // So near half way between two numbers that the double may
            // not tell which way it rounds: one of the three, if any.
            return ((BitConverter.DoubleToUInt64Bits(f) + 2) & 0xfffffff) < 8 ? FindHardCase(bits, result) : result;
        }

        // Next to nothing gamma is one over the number and a little;
        // infinity above nothing is its own gamma, the one below has
        // none, and a signaling value says so too.
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
        private static float GiveOfTinyOrNoOrdinaryNumber<TFlags>(float x, uint bits, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            var magnitude = bits << 1;
            if (magnitude >= 0xffu << 24)
            {
                if (magnitude == 0xffu << 24)
                {
                    if (bits >> 31 == 0)
                    {
                        return x;
                    }

                    flags.Raise(FloatingPointStatusFlags.Invalid);
                    return BitConverter.UInt32BitsToSingle(0x7fc00000);
                }

                if (magnitude < 0xff800000u)
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return x + x;
            }

            double z = x;
            var d = ((SmallFirst - (SmallSecond * z)) * z) - SmallConstant;
            var f = (1.0 / z) + d;
            var result = (float)f;
            flags.Raise(x == 0
                ? FloatingPointStatusFlags.DivideByZero
                : float.IsInfinity(result)
                    ? FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact
                    : FloatingPointStatusFlags.Inexact);
            return ((BitConverter.DoubleToUInt64Bits(f) + 2) & 0xfffffff) < 4 ? FindHardCase(bits, result) : result;
        }

        // Gamma of a whole number above nothing is the product of the whole
        // numbers below it, read from the table. Nothing has the infinity
        // of its sign, and a whole number below nothing has no gamma.
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
        private static float GiveOfWhole<TFlags>(float x, ref TFlags flags)
            where TFlags : struct, IFloatingPointStatusFlagSink
        {
            if (x < 0.0f)
            {
                flags.Raise(FloatingPointStatusFlags.Invalid);
                return BitConverter.UInt32BitsToSingle(0x7fc00000);
            }

            // A whole number here is from one to 35, since nothing was
            // given before with the numbers next to it, and gamma of a
            // larger is past the largest number. The product of the whole
            // numbers up to 13 is the last the type holds in full.
            var whole = (int)x;
            if (whole > 14)
            {
                flags.Raise(FloatingPointStatusFlags.Inexact);
            }

            return ProductsOfWholeNumbers[whole - 1];
        }

        // The gamma of one of the three numbers the double cannot settle;
        // what was worked out for any other.
        private static float FindHardCase(uint bits, float worked)
        {
            var index = HardNumbers.IndexOf(bits);
            return index < 0 ? worked : BitConverter.UInt32BitsToSingle(HardResults[index]);
        }
    }
}
