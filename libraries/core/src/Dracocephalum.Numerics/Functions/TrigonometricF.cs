// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary32/sin/sinf.c, cos/cosf.c, sincos/sincosf.c and tan/tanf.c
// (https://core-math.gitlabpages.inria.fr/), whose notices follow and are
// kept with it:
//
// sinf.c: Copyright (c) 2022-2025 Alexei Sibidanov.
// cosf.c: Copyright (c) 2022-2023 Alexei Sibidanov.
// sincosf.c: Copyright (c) 2024-2025 Alexei Sibidanov
// tanf.c: Copyright (c) 2022-2025 Alexei Sibidanov.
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

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// The sine, the cosine, the two at once and the tangent in single
/// precision, rounded correctly: the number a <see cref="float"/> can
/// hold that is nearest the true value, for every number.
/// <see cref="ElementaryFunctionsF"/> is what a caller uses.
/// </summary>
/// <remarks>
/// <para>
/// Each is worked out in double precision and rounded once. The number
/// is taken in sixteenths of a half turn: the whole sixteenths choose a
/// sine and a cosine from a table, and what is left, below half a
/// sixteenth, goes into two short polynomials. How the sixteenths are
/// found goes by the size of the number: a product with 32 over pi for a
/// small one, that constant in two parts up to two to the 26th, and past
/// it the number's 24 bits times 256 bits of one over pi, in whole
/// numbers. A very small number has a formula of its own in single
/// precision.
/// </para>
/// <para>
/// The tangent takes the number in quarter turns, by the same ways with
/// constants an eighth the size, and is a quotient of two short
/// polynomials of what is left, or one over it where the quarter turns
/// are odd.
/// </para>
/// <para>
/// A double has 29 bits more than the result, which settles every number
/// but a few that are so near half way between two numbers that the
/// double cannot tell which way they round: what each of those gives is
/// kept. There are few enough numbers of single precision for every one
/// to have been tried, which is how they are known and the rest held.
/// </para>
/// <para>
/// Each step is as the original writes it, none fused but those it
/// writes so: with no exact way behind it, the double worked out is to
/// be the original's to the bit.
/// </para>
/// </remarks>
internal static class TrigonometricF
{
    private const uint QuietNaN = 0x7fc00000u;

    // Thirty-two over pi: a number times it is the number in sixteenths of
    // a half turn.
    private const double SixteenthsOfAHalfTurnInOne = 5.092958178940651;

    // The same in two parts, the first short enough for its product with a
    // number of single precision to be exact.
    private const double SixteenthsHigh = 5.092958182096481;

    // The second part.
    private const double SixteenthsLow = -3.1558305786379073E-09;

    // Added to a whole number held as a double, it leaves that number in
    // the low bits.
    private const double RoundShift = 6755399441055744.0;

    // What a whole number of 64 bits is scaled by to lie between minus a half and a half.
    private const double TwoToTheMinus64 = 5.421010862427522E-20;

    // Minus a sixth, as single precision holds it.
    private const double MinusASixth = -0.1666666716337204;

    // One over pi in four whole numbers of 64 bits, the least first.
    private static ReadOnlySpan<ulong> OneOverPi =>
    [
        0xFE5163ABDEBBC562, 0xDB6295993C439041, 0xFC2757D1F534DDC0, 0xA2F9836E4E441529,
    ];

    // What is left of a number after its sixteenths of a half turn: the
    // terms of its sine, in odd degrees.
    private static ReadOnlySpan<double> SineTerms =>
    [
        0.19634954084936204, -0.0012616486279372187, 2.432025854080733E-06, -2.2318367225754577E-09,
    ];

    // And of one less its cosine, in even degrees.
    private static ReadOnlySpan<double> CosineTerms =>
    [
        0.019276571095877645, -6.193103220211784E-05, 7.958785981094399E-08, -5.4777514393633976E-11,
    ];

    // The sine of each sixteenth of a half turn, round a whole turn; the
    // cosine is the sine eight further on.
    private static ReadOnlySpan<double> SinesOfSixteenths =>
    [
        0.0, 0.19509032201612828, 0.3826834323650898, 0.5555702330196022,
        0.7071067811865476, 0.8314696123025452, 0.9238795325112867, 0.9807852804032304,
        1.0, 0.9807852804032304, 0.9238795325112867, 0.8314696123025452,
        0.7071067811865476, 0.5555702330196022, 0.3826834323650898, 0.19509032201612828,
        0.0, -0.19509032201612828, -0.3826834323650898, -0.5555702330196022,
        -0.7071067811865476, -0.8314696123025452, -0.9238795325112867, -0.9807852804032304,
        -1.0, -0.9807852804032304, -0.9238795325112867, -0.8314696123025452,
        -0.7071067811865476, -0.5555702330196022, -0.3826834323650898, -0.19509032201612828,
    ];

    // The tangent takes a number in quarter turns: two over pi in two
    // parts, the first short enough for its product with a number of
    // single precision to be exact.
    private const double QuartersHigh = 0.6366197727620602;

    // The second part.
    private const double QuartersLow = -3.944788223297384E-10;

    // A third, as single precision holds it.
    private const double AThird = 0.3333333432674408;

    // The tangent of what is left after the quarter turns is a quotient:
    // the terms above the line, in odd degrees.
    private static ReadOnlySpan<double> TangentNumerator =>
    [
        1.5707963267948966, -0.49720165641032027, 0.02683402276915988, -0.00017660096093977045,
    ];

    // And below it, in even degrees.
    private static ReadOnlySpan<double> TangentDenominator =>
    [
        1.0, -1.1389954387488281, 0.1421268437745497, -0.0031314039049681057,
    ];

    // The numbers of which the sine and the cosine worked out at once
    // cannot be settled, by the bits of their sizes; the sine of each
    // above nothing; and its cosine. They are the four the sine and the
    // cosine keep apart; the original keeps two more for the other ways
    // of rounding. Of the tangent it keeps eight, all for those ways:
    // rounding to nearest, the double settles every number.
    private static ReadOnlySpan<uint> PairHardNumbers => [0x46199998U, 0x5922AA80U, 0x5F18B878U, 0x6115CB11U];

    private static ReadOnlySpan<uint> PairHardSines => [0xBEB1FA5DU, 0xBF587522U, 0x3DAD60F7U, 0xBE7CC1E1U];

    private static ReadOnlySpan<uint> PairHardCosines => [0xBF70090BU, 0x3F08AEBFU, 0x3F7F14BBU, 0x3F78142FU];

    // The one number whose sine the double cannot settle, by the bits of
    // its size with the sign moved out, and what it gives above nothing,
    // by its bits. The original keeps three: the other two are for the
    // ways of rounding that are not to nearest, which the platform has
    // none of.
    private const uint SinHardSize = 0x8c333330u;
    private const uint SinHardResult = 0xBEB1FA5DU;

    // The numbers whose cosine the double cannot settle, by the bits of
    // their sizes, and what each gives, by its bits: all past two to the
    // 26th. The original keeps five, two of them for the other ways of
    // rounding.
    private static ReadOnlySpan<uint> CosHardNumbers => [0x5922AA80U, 0x5F18B878U, 0x6115CB11U];

    private static ReadOnlySpan<uint> CosHardResults => [0x3F08AEBFU, 0x3F7F14BBU, 0x3F78142FU];

    /// <summary>Gives the sine of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest sin(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float Sin<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        // The bits with the sign moved out, so that one comparison is of
        // the size.
        var bits = BitConverter.SingleToUInt32Bits(x);
        var size = bits << 1;
        if (size > 0x99000000u || size < 0x73000000u || size == SinHardSize)
        {
            return GiveSinOfNoOrdinaryNumber(x, bits, size, ref flags);
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        var z = size < 0x822d97c8u ? ReduceByOneProduct(x, out var sixteenths) : ReduceByTwoParts(x, out sixteenths);
        var z2 = z * z;
        var z4 = z2 * z2;
        var a = SineTerms;
        var b = CosineTerms;
        var aa = (a[0] + (z2 * a[1])) + (z4 * (a[2] + (z2 * a[3])));
        var bb = (b[0] + (z2 * b[1])) + (z4 * (b[2] + (z2 * b[3])));
        var table = SinesOfSixteenths;
        var s0 = table[sixteenths & 31];
        var c0 = table[(sixteenths + 8) & 31];
        return (float)((s0 + (aa * (z * c0))) - (bb * (z2 * s0)));
    }

    /// <summary>Gives the cosine of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest cos(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float Cos<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        var bits = BitConverter.SingleToUInt32Bits(x);
        var size = bits << 1;
        if (size > 0x99000000u || size < 0x74000000u)
        {
            return GiveCosOfNoOrdinaryNumber(x, bits, size, ref flags);
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        var z = size < 0x82a41896u ? ReduceByOneProduct(x, out var sixteenths) : ReduceByTwoParts(x, out sixteenths);
        var z2 = z * z;
        var z4 = z2 * z2;
        var a = SineTerms;
        var b = CosineTerms;
        var aa = (a[0] + (z2 * a[1])) + (z4 * (a[2] + (z2 * a[3])));
        var bb = (b[0] + (z2 * b[1])) + (z4 * (b[2] + (z2 * b[3])));

        // The cosine of the whole sixteenths, and less their sine: the
        // sine eight and sixteen further on.
        var table = SinesOfSixteenths;
        var c0 = table[(sixteenths + 8) & 31];
        var s0 = table[(sixteenths + 16) & 31];
        return (float)((c0 + (aa * (z * s0))) - (bb * (z2 * c0)));
    }

    /// <summary>Gives the sine and the cosine of a number in single precision at once, each rounded correctly, and tells the flags raised.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The numbers nearest sin(x) and cos(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static (float Sin, float Cos) SinCos<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        var bits = BitConverter.SingleToUInt32Bits(x);
        var size = bits << 1;
        if (size > 0x99000000u || size < 0x73000000u || size == SinHardSize)
        {
            return GiveSinCosOfNoOrdinaryNumber(x, bits, size, ref flags);
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        var z = size < 0x822d97c8u ? ReduceByOneProduct(x, out var sixteenths) : ReduceByTwoParts(x, out sixteenths);
        var z2 = z * z;
        var z4 = z2 * z2;
        var a = SineTerms;
        var b = CosineTerms;
        var aa = (a[0] + (z2 * a[1])) + (z4 * (a[2] + (z2 * a[3])));
        var bb = (b[0] + (z2 * b[1])) + (z4 * (b[2] + (z2 * b[3])));
        aa *= z;
        bb *= z2;
        var table = SinesOfSixteenths;
        var s0 = table[sixteenths & 31];
        var c0 = table[(sixteenths + 8) & 31];
        return ((float)(s0 + ((aa * c0) - (bb * s0))), (float)(c0 - ((aa * s0) + (bb * c0))));
    }

    /// <summary>Gives the tangent of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest tan(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float Tan<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        var bits = BitConverter.SingleToUInt32Bits(x);
        var exponent = (int)((bits >> 23) & 0xff);
        if (exponent >= 127 + 28 || exponent < 115)
        {
            return GiveTanOfNoOrdinaryNumber(x, bits, exponent, ref flags);
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        var z = ReduceToQuarterTurns(x, out var quarters);
        return GiveTan(z, quarters);
    }

    // The tangent of what is left after the quarter turns: a quotient of
    // two polynomials where the quarter turns are even, and less one
    // over it where they are odd.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static float GiveTan(double z, int quarters)
    {
        var z2 = z * z;
        var z4 = z2 * z2;
        var cn = TangentNumerator;
        var cd = TangentDenominator;
        var n = cn[0] + (z2 * cn[1]);
        var n2 = cn[2] + (z2 * cn[3]);
        n += z4 * n2;
        var d = cd[0] + (z2 * cd[1]);
        var d2 = cd[2] + (z2 * cd[3]);
        d += z4 * d2;
        n *= z;

        // One and nothing, or nothing and one, by whether the quarter
        // turns are odd: a product, and no jump.
        double s0 = quarters & 1;
        var s1 = 1 - s0;
        return (float)(((n * s1) - (d * s0)) / ((n * s0) + (d * s1)));
    }

    // The tangent of a very small number, of one from two to the 28th,
    // of an infinity and of what is no number.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveTanOfNoOrdinaryNumber<TFlags>(float x, uint bits, int exponent, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (exponent < 115)
        {
            if (x == 0)
            {
                return x;
            }

            // Below two to the minus 26th the tangent is the number and
            // so little more that it is the number or the one above it
            // in size; below two to the minus 126th it is too small to
            // hold in full. Up to two to the minus 13th it is the number
            // and a third of its cube. Both are worked out in single
            // precision.
            if (exponent < 102)
            {
                flags.Raise(exponent < 1
                    ? FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact
                    : FloatingPointStatusFlags.Inexact);
                return MathF.FusedMultiplyAdd(x, MathF.Abs(x), x);
            }

            flags.Raise(FloatingPointStatusFlags.Inexact);
            var x2 = x * x;
            return MathF.FusedMultiplyAdd(x, (float)AThird * x2, x);
        }

        if (exponent == 0xff)
        {
            if (bits << 9 != 0)
            {
                if ((bits & 0x00400000u) == 0)
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return x + x;
            }

            flags.Raise(FloatingPointStatusFlags.Invalid);
            return BitConverter.UInt32BitsToSingle(QuietNaN);
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        var z = ReduceLarge(bits, 127, out var quarters);
        return GiveTan(z, quarters);
    }

    // The sine and the cosine at once of a very small number, of one
    // past two to the 26th, of an infinity and of what is no number; and
    // of the numbers the double cannot settle.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static (float Sin, float Cos) GiveSinCosOfNoOrdinaryNumber<TFlags>(float x, uint bits, uint size, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (size < 0x73000000u)
        {
            if (size == 0)
            {
                return (x, 1.0f);
            }

            // As each alone, but that the cosine has a formula of its own
            // here from two to the minus 25th up.
            if (size < 0x66000000u)
            {
                flags.Raise(size < 0x01000000u
                    ? FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact
                    : FloatingPointStatusFlags.Inexact);
                return (MathF.FusedMultiplyAdd(-x, MathF.Abs(x), x), 1.0f - MathF.ScaleB(1.0f, -25));
            }

            flags.Raise(FloatingPointStatusFlags.Inexact);
            return ((((float)MinusASixth * x) * (x * x)) + x, ((-0.5f * x) * x) + 1.0f);
        }

        if (size >= 0xffu << 24)
        {
            if (size << 8 != 0)
            {
                if ((bits & 0x00400000u) == 0)
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return (x + x, x + x);
            }

            flags.Raise(FloatingPointStatusFlags.Invalid);
            return (BitConverter.UInt32BitsToSingle(QuietNaN), BitConverter.UInt32BitsToSingle(QuietNaN));
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        int hard;
        if (size <= 0x99000000u)
        {
            // The one number below two to the 26th that is kept apart,
            // which is the first of the table.
            return (BitConverter.UInt32BitsToSingle(PairHardSines[0] ^ (bits & 0x80000000u)), BitConverter.UInt32BitsToSingle(PairHardCosines[0]));
        }

        var z = ReduceLarge(bits, 124, out var sixteenths);
        var z2 = z * z;
        var z4 = z2 * z2;
        var a = SineTerms;
        var b = CosineTerms;
        var aa = (a[0] + (z2 * a[1])) + (z4 * (a[2] + (z2 * a[3])));
        var bb = (b[0] + (z2 * b[1])) + (z4 * (b[2] + (z2 * b[3])));
        bb *= z;
        var table = SinesOfSixteenths;
        var s0 = table[sixteenths & 31];
        var c0 = table[(sixteenths + 8) & 31];
        var s = s0 + (z * ((aa * c0) - (bb * s0)));
        var cosine = c0 - (z * ((aa * s0) + (bb * c0)));

        // The cosine so near half way between two numbers that the
        // double may not tell which way it rounds: the two results of
        // one of those in the table, if any.
        if (((BitConverter.DoubleToUInt64Bits(cosine) + 6) & (~0UL >> 36)) <= 12)
        {
            hard = PairHardNumbers.IndexOf(bits & (~0u >> 1));
            if (hard >= 0)
            {
                return (BitConverter.UInt32BitsToSingle(PairHardSines[hard] ^ (bits & 0x80000000u)), BitConverter.UInt32BitsToSingle(PairHardCosines[hard]));
            }
        }

        return ((float)s, (float)cosine);
    }

    // What is left of a number below two to the 28th after its whole
    // quarter turns, as a share of one, and the quarter turns.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ReduceToQuarterTurns(double x, out int quarters)
    {
        var low = QuartersLow * x;
        var high = QuartersHigh * x;
        var whole = Math.Round(high, MidpointRounding.ToEven);
        quarters = unchecked((int)(long)whole);
        return (high - whole) + low;
    }

    // The sine of a very small number, of one past two to the 26th, of
    // an infinity and of what is no number; and of the one number the
    // double cannot settle.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveSinOfNoOrdinaryNumber<TFlags>(float x, uint bits, uint size, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (size < 0x73000000u)
        {
            if (size == 0)
            {
                return x;
            }

            // Below two to the minus 25th the sine is the number less so
            // little that it is the number or the one below it in size;
            // below two to the minus 126th it is too small to hold in
            // full. Up to two to the minus 12th it is the number less a
            // sixth of its cube. Both are worked out in single precision.
            if (size < 0x66000000u)
            {
                flags.Raise(size < 0x01000000u
                    ? FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact
                    : FloatingPointStatusFlags.Inexact);
                return MathF.FusedMultiplyAdd(-x, MathF.Abs(x), x);
            }

            flags.Raise(FloatingPointStatusFlags.Inexact);
            return (((float)MinusASixth * x) * (x * x)) + x;
        }

        if (size >= 0xffu << 24)
        {
            if (size << 8 != 0)
            {
                if ((bits & 0x00400000u) == 0)
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return x + x;
            }

            flags.Raise(FloatingPointStatusFlags.Invalid);
            return BitConverter.UInt32BitsToSingle(QuietNaN);
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        if (size == SinHardSize)
        {
            // The sine is odd: the sign of the number is the result's.
            return BitConverter.UInt32BitsToSingle(SinHardResult ^ (bits & 0x80000000u));
        }

        var z = ReduceLarge(bits, 124, out var sixteenths);
        var z2 = z * z;
        var z4 = z2 * z2;
        var a = SineTerms;
        var b = CosineTerms;
        var aa = (a[0] + (z2 * a[1])) + (z4 * (a[2] + (z2 * a[3])));
        var bb = (b[0] + (z2 * b[1])) + (z4 * (b[2] + (z2 * b[3])));
        var table = SinesOfSixteenths;
        var s0 = table[sixteenths & 31];
        var c0 = table[(sixteenths + 8) & 31];
        return (float)(s0 + (z * ((aa * c0) - (bb * (z * s0)))));
    }

    // The cosine of a very small number, of one past two to the 26th, of
    // an infinity and of what is no number; and of the numbers the
    // double cannot settle.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveCosOfNoOrdinaryNumber<TFlags>(float x, uint bits, uint size, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (size < 0x74000000u)
        {
            // One less half the square, which rounds as the cosine does:
            // written so that no half of the number is taken, which
            // would be too small to hold in full.
            if (size != 0)
            {
                flags.Raise(FloatingPointStatusFlags.Inexact);
            }

            return 0.5f * MathF.FusedMultiplyAdd(x, -x, 2.0f);
        }

        if (size >= 0xffu << 24)
        {
            if (size << 8 != 0)
            {
                if ((bits & 0x00400000u) == 0)
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return x + x;
            }

            flags.Raise(FloatingPointStatusFlags.Invalid);
            return BitConverter.UInt32BitsToSingle(QuietNaN);
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        var z = ReduceLarge(bits, 124, out var sixteenths);
        var z2 = z * z;
        var z4 = z2 * z2;
        var a = SineTerms;
        var b = CosineTerms;
        var aa = (a[0] + (z2 * a[1])) + (z4 * (a[2] + (z2 * a[3])));
        var bb = (b[0] + (z2 * b[1])) + (z4 * (b[2] + (z2 * b[3])));
        var table = SinesOfSixteenths;
        var c0 = table[(sixteenths + 8) & 31];
        var s0 = table[(sixteenths + 16) & 31];
        var r = c0 + (z * ((aa * s0) - (bb * (z * c0))));

        // So near half way between two numbers that the double may not
        // tell which way it rounds: one of those in the table, if any.
        if (((BitConverter.DoubleToUInt64Bits(r) + 6) & (~0UL >> 36)) <= 12)
        {
            var hard = CosHardNumbers.IndexOf(bits & (~0u >> 1));
            if (hard >= 0)
            {
                return BitConverter.UInt32BitsToSingle(CosHardResults[hard]);
            }
        }

        return (float)r;
    }

    // What is left of a small number after its whole sixteenths of a half
    // turn, as a share of a sixteenth, and the sixteenths: one product.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ReduceByOneProduct(double x, out int sixteenths)
    {
        var product = SixteenthsOfAHalfTurnInOne * x;
        var whole = Math.Round(product, MidpointRounding.ToEven);
        sixteenths = unchecked((int)BitConverter.DoubleToUInt64Bits(RoundShift + whole));
        return product - whole;
    }

    // The same of a number up to two to the 26th: the constant in two
    // parts, the product with the first exact.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ReduceByTwoParts(double x, out int sixteenths)
    {
        var low = SixteenthsLow * x;
        var high = SixteenthsHigh * x;
        var whole = Math.Round(high, MidpointRounding.ToEven);
        sixteenths = unchecked((int)BitConverter.DoubleToUInt64Bits(RoundShift + whole));
        return (high - whole) + low;
    }

    // The same of a number past two to the 26th, by its bits: its 24
    // bits times 256 bits of one over pi, of which the bits that are
    // whole turns fall away. Where the point lies says what the whole
    // part counts: at 124 sixteenths of a half turn, at 127 quarter
    // turns.
    private static double ReduceLarge(uint bits, int point, out int sixteenths)
    {
        var words = OneOverPi;
        var exponent = (int)((bits >> 23) & 0xff);
        ulong mantissa = (bits & (~0u >> 9)) | (1u << 23);

        // Four products of 128 bits, each taking in what the one below
        // it carries up.
        var carried = Math.BigMul(mantissa, words[0], out _);
        var high1 = Math.BigMul(mantissa, words[1], out var low1);
        low1 += carried;
        high1 += low1 < carried ? 1UL : 0UL;
        var high2 = Math.BigMul(mantissa, words[2], out var low2);
        low2 += high1;
        high2 += low2 < high1 ? 1UL : 0UL;
        var high3 = Math.BigMul(mantissa, words[3], out var low3);
        low3 += high2;
        high3 += low3 < high2 ? 1UL : 0UL;

        // Where the point lies in them goes by the size of the number:
        // the 32 bits above it are the sixteenths, the 64 below it what
        // is left.
        var shift = exponent - point - 23;
        int whole;
        long rest;
        if (shift < 64)
        {
            whole = unchecked((int)((high3 << shift) | (low3 >> (64 - shift))));
            rest = unchecked((long)((low3 << shift) | (low2 >> (64 - shift))));
        }
        else if (shift == 64)
        {
            whole = unchecked((int)low3);
            rest = unchecked((long)low2);
        }
        else
        {
            whole = unchecked((int)((low3 << (shift - 64)) | (low2 >> (128 - shift))));
            rest = unchecked((long)((low2 << (shift - 64)) | (low1 >> (128 - shift))));
        }

        // What is left is taken to the nearer side, and the sign of the
        // number put on both.
        var sign = unchecked((int)bits) >> 31;
        whole = unchecked(whole - (int)(rest >> 63));
        var z = (rest ^ sign) * TwoToTheMinus64;
        sixteenths = unchecked((whole ^ sign) - sign);
        return z;
    }
}
