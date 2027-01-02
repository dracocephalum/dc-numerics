// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary32/exp/expf.c (https://core-math.gitlabpages.inria.fr/), whose
// notice follows and is kept with it:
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

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// The exponential in single precision, rounded correctly: the number a
/// <see cref="float"/> can hold that is nearest the true value, for every
/// number. <see cref="ElementaryFunctionsF"/> is what a caller uses.
/// </summary>
/// <remarks>
/// <para>
/// It is worked out in double precision and rounded once. The number over
/// the logarithm of two is split into a whole number of 64ths and what is
/// left of it: two to the 64ths is read from a table, its whole part
/// going into the power, and two to what is left is a polynomial.
/// </para>
/// <para>
/// A short polynomial gives the result with a bound on its error. Where
/// the two ends of the bound round to one number, that is the result;
/// where they do not, what is left is worked out again from one over the
/// logarithm of two in two parts, with a longer polynomial, which
/// settles every number. There are few enough numbers of single
/// precision for every one to have been tried, which is how that is
/// known.
/// </para>
/// <para>
/// Each step is as the original writes it, none fused: with no exact way
/// behind it, the double worked out is to be the original's to the bit.
/// </para>
/// </remarks>
internal static class ExponentialF
{
    // One over the logarithm of two.
    private const double OneOverLogOfTwo = 1.4426950408889634;

    // So large that a number added to it is rounded to a whole number of
    // 64ths, which the bits of the sum then hold as a whole number.
    private const double RoundsTo64ths = 105553116266496.0;

    // The share of the quick result its error is within.
    private const double QuickBound = 1.45E-10;

    // One over the logarithm of two again, in two parts.
    private const double OneOverLogOfTwoHigh = 1.442695040255785;

    // Its low part.
    private const double OneOverLogOfTwoLow = 6.331784189566044E-10;

    // From this down the result is too small to hold in full.
    private const float UnderflowsFrom = -87.3365478515625f;

    // The smallest number of single precision.
    private const double SmallestSingle = 1.401298464324817E-45;

    // Below the numbers whose result is that smallest number or nothing,
    // the result falls along a line: what is added to the number.
    private const double LineShift = 103.27892990343184;

    // And its slope.
    private const double LineSlope = 1.0108231726433641E-45;

    // What the line is kept above: a quarter of the smallest number,
    // which rounds to nothing.
    private const double LineFloor = 3.503246160812043E-46;

    // Two to what is left, quickly: the terms of a polynomial of degree three.
    private static ReadOnlySpan<double> QuickTerms =>
    [
        1.0, 0.6931471805202393, 0.2402288551437867, 0.05550459682799693,
    ];

    // The same less one and over what is left, of degree five, for the
    // numbers the quick one cannot settle.
    private static ReadOnlySpan<double> CloserTerms =>
    [
        0.6931471805599453, 0.24022650695910072, 0.05550410866402609, 0.009618129107500536,
        0.001333362331326638, 0.00015403602972146417,
    ];

    // Two to each 64th, as the bits of a double.
    private static ReadOnlySpan<ulong> PowersOfTwoBy64ths =>
    [
        0x3FF0000000000000, 0x3FF02C9A3E778061, 0x3FF059B0D3158574, 0x3FF0874518759BC8,
        0x3FF0B5586CF9890F, 0x3FF0E3EC32D3D1A2, 0x3FF11301D0125B51, 0x3FF1429AAEA92DE0,
        0x3FF172B83C7D517B, 0x3FF1A35BEB6FCB75, 0x3FF1D4873168B9AA, 0x3FF2063B88628CD6,
        0x3FF2387A6E756238, 0x3FF26B4565E27CDD, 0x3FF29E9DF51FDEE1, 0x3FF2D285A6E4030B,
        0x3FF306FE0A31B715, 0x3FF33C08B26416FF, 0x3FF371A7373AA9CB, 0x3FF3A7DB34E59FF7,
        0x3FF3DEA64C123422, 0x3FF4160A21F72E2A, 0x3FF44E086061892D, 0x3FF486A2B5C13CD0,
        0x3FF4BFDAD5362A27, 0x3FF4F9B2769D2CA7, 0x3FF5342B569D4F82, 0x3FF56F4736B527DA,
        0x3FF5AB07DD485429, 0x3FF5E76F15AD2148, 0x3FF6247EB03A5585, 0x3FF6623882552225,
        0x3FF6A09E667F3BCD, 0x3FF6DFB23C651A2F, 0x3FF71F75E8EC5F74, 0x3FF75FEB564267C9,
        0x3FF7A11473EB0187, 0x3FF7E2F336CF4E62, 0x3FF82589994CCE13, 0x3FF868D99B4492ED,
        0x3FF8ACE5422AA0DB, 0x3FF8F1AE99157736, 0x3FF93737B0CDC5E5, 0x3FF97D829FDE4E50,
        0x3FF9C49182A3F090, 0x3FFA0C667B5DE565, 0x3FFA5503B23E255D, 0x3FFA9E6B5579FDBF,
        0x3FFAE89F995AD3AD, 0x3FFB33A2B84F15FB, 0x3FFB7F76F2FB5E47, 0x3FFBCC1E904BC1D2,
        0x3FFC199BDD85529C, 0x3FFC67F12E57D14B, 0x3FFCB720DCEF9069, 0x3FFD072D4A07897C,
        0x3FFD5818DCFBA487, 0x3FFDA9E603DB3285, 0x3FFDFC97337B9B5F, 0x3FFE502EE78B3FF6,
        0x3FFEA4AFA2A490DA, 0x3FFEFA1BEE615A27, 0x3FFF50765B6E4540, 0x3FFFA7C1819E90D8,
    ];

    /// <summary>Gives e raised to a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest exp(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float Exp<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        // The bits with the sign moved out, so that one comparison is of
        // the size.
        var bits = BitConverter.SingleToUInt32Bits(x);
        var size = bits << 1;
        if (size > 0x8562e42eu || size < 0x6f93813eu)
        {
            return GiveExpOfAFarOrSmallNumber(x, bits, size, ref flags);
        }

        return GiveExpInRange(x, ref flags);
    }

    // The exponential of a number neither so small that the result is one
    // and a little, nor so far out that it is an infinity or next to nothing.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static float GiveExpInRange<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        flags.Raise(x <= UnderflowsFrom
            ? FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact
            : FloatingPointStatusFlags.Inexact);

        // The number over the logarithm of two, and that rounded to a
        // whole number of 64ths: the sum's bits hold the whole number,
        // and what is left is the first less the second.
        double z = x;
        var a = OneOverLogOfTwo * z;
        var sum = a + RoundsTo64ths;
        var sumBits = BitConverter.DoubleToUInt64Bits(sum);
        var rounded = RoundsTo64ths - sum;
        var h = a + rounded;

        // Two to the 64ths: the table's, with the whole part added to
        // its power, which goes round where that is below nothing.
        var scale = BitConverter.UInt64BitsToDouble(unchecked(PowersOfTwoBy64ths[(int)(sumBits & 0x3f)] + ((sumBits >> 6) << 52)));
        var h2 = h * h;
        var b = QuickTerms;
        var r = ((b[0] + (h * b[1])) + (h2 * (b[2] + (h * b[3])))) * scale;
        var upper = (float)r;
        var lower = (float)(r - (r * QuickBound));
        return upper == lower ? upper : WorkOutExpAgain(z, rounded, scale);
    }

    // The exponential where the quick result's two ends round apart: what
    // is left is worked out from one over the logarithm of two in two
    // parts, and a longer polynomial is added to the table's number.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float WorkOutExpAgain(double z, double rounded, double scale)
    {
        var c = CloserTerms;
        var h = ((OneOverLogOfTwoHigh * z) + rounded) + (OneOverLogOfTwoLow * z);
        var h2 = h * h;
        var w = scale * h;
        return (float)(scale + (w * ((c[0] + (h * c[1])) + (h2 * ((c[2] + (h * c[3])) + (h2 * (c[4] + (h * c[5]))))))));
    }

    // The exponential of a number so small that the result is one and a
    // little, of an infinity and of what is no number, and of a number
    // far out: above, the result is too large to hold; below, it is too
    // small to hold in full, and further down it is the smallest number
    // or nothing.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveExpOfAFarOrSmallNumber<TFlags>(float x, uint bits, uint size, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        double z = x;
        if (size < 0x6f93813eu)
        {
            // Below 0x1.93813ep-16 in size: the first terms of the series.
            if (size != 0)
            {
                flags.Raise(FloatingPointStatusFlags.Inexact);
            }

            return (float)(1.0 + (z * (1 + (z * 0.5))));
        }

        if (size >= 0xffu << 24)
        {
            if (size > 0xffu << 24)
            {
                // What is no number stays so, and a signaling one is made quiet.
                if ((bits & 0x00400000u) == 0)
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return x + x;
            }

            return (bits >> 31) == 0 ? float.PositiveInfinity : 0.0f;
        }

        if (bits > 0xc2ce8ec0u)
        {
            // Below -0x1.9d1d8p+6 the result is the smallest number or
            // nothing, which a line through where the one becomes the
            // other gives when rounded.
            flags.Raise(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact);
            var y = SmallestSingle + ((z + LineShift) * LineSlope);
            return (float)Math.Max(y, LineFloor);
        }

        if ((bits >> 31) == 0)
        {
            // Above 0x1.62e42ep+6.
            flags.Raise(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact);
            return float.PositiveInfinity;
        }

        // Between the two below nothing, the result is too small to hold
        // in full and is worked out as any other.
        return GiveExpInRange(x, ref flags);
    }
}
