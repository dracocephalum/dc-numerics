// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary32/lgamma/lgammaf.c (https://core-math.gitlabpages.inria.fr/),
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

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// The logarithm of the gamma function in single precision, rounded
/// correctly: the number a <see cref="float"/> can hold that is nearest
/// the logarithm of the size of gamma, for every number; and the sign of
/// gamma with it. <see cref="SpecialFunctionsF"/> is what a caller uses.
/// </summary>
/// <remarks>
/// <para>
/// It is worked out in double precision and rounded once. Below a little
/// under two thirds in size it is a quotient of two products less the
/// logarithm of the number; from there to a little over three and a
/// third, a quotient of two products times the distances from one and
/// from two, where the function is nothing; past that, the number less a
/// half times its logarithm less one, and a series in one over the
/// number. Below nothing it is that of the number's size, less the
/// logarithm of the size times the sine of pi times it, but next to
/// three noughts the function has there, where it is a series about the
/// nought. The logarithm and the sine in it are the routine's own, in
/// double precision.
/// </para>
/// <para>
/// A double has 29 bits more than the result, which settles every number
/// but three that are so near half way between two numbers that the
/// double cannot tell which way they round: the routine keeps what each
/// of those gives in a table. There are few enough numbers of single
/// precision for every one to have been tried, which is how they are
/// known and the rest held.
/// </para>
/// <para>
/// Each step is as the original writes it, none fused: with no exact way
/// behind it, the double worked out is to be the original's to the bit.
/// </para>
/// </remarks>
internal static class LogGammaFunctionF
{
    // What the quotient of two products is scaled by, below the first border.
    private const double SmallScale = 4.246153550603663;

    // And between the two borders.
    private const double MiddleScale = 4.949273735344536;

    // The logarithm of two.
    private const double LogOfTwo = 0.6931471805599453;

    // Half the logarithm of two pi.
    private const double HalfLogOfTwoPi = 0.4189385332046727;

    // The logarithm of pi.
    private const double LogOfPi = 1.1447298858494002;

    // The first nought of the function below minus two, less nothing: its size, and what that leaves out.
    private const double FirstNoughtHigh = 2.4570247382208006;

    // What the size of the first nought leaves out.
    private const double FirstNoughtLow = 3.7075610815513266E-17;

    // The second nought, the same way.
    private const double SecondNoughtHigh = 2.7476826467274127;

    // What the size of the second nought leaves out, which is taken away.
    private const double SecondNoughtLow = 9.055340329338315E-17;

    // The third nought.
    private const double ThirdNoughtHigh = 3.14358088834998;

    // What the size of the third nought leaves out.
    private const double ThirdNoughtLow = 2.1818179852331714E-16;

    // The first border: below it in size, a quotient less the logarithm of the number.
    private const double SmallBelow = 0.66015625;

    // The second border: above it in size, the formula for a number far out.
    private const double FarAbove = 3.373096466064453;

    // The least number whose result may be past the largest number of single precision.
    private const double OverflowsFrom = 4.085003425410169E+36;

    // What such a number is multiplied by, so that the product and the sum go past the largest number where the result does.
    private const double OverflowSlope = 83.30038452148438;

    // And what is added.
    private const double OverflowBase = 1.0812689350146765E+31;

    // Past two to the 20th the series in one over the number adds nothing.
    private const double TwoToThe20 = 1048576.0;

    // Above this, two terms of that series are enough.
    private const double SeriesOfTwoAbove = 73.90081787109375;

    // Above this, four; below it, eight.
    private const double SeriesOfFourAbove = 10.666666984558105;

    // The sine of pi times a number, over a quarter less the square of its distance from a half: a series in that square.
    private static ReadOnlySpan<double> SineSeries =>
    [
        4.0, -3.7392088021786822, 1.2780132969493234, -0.22899788751887007,
        0.025330969591019943, -0.0019036696909283705, 0.00010351520901665411, -4.131827870010798E-06,
    ];

    // The series of the logarithm of one and a little.
    private static ReadOnlySpan<double> LogSeries =>
    [
        0.9999999999999756, -0.4999999999895039, 0.33333333159684553, -0.2499998558809608,
        0.19999326364239384, -0.16648082067582767, 0.13983949497072432, -0.09792103500684109,
    ];

    // The logarithm of one and each sixteenth.
    private static ReadOnlySpan<double> LogOfSteps =>
    [
        9.372730068330667E-18, 0.06062462181643487, 0.11778303565638353, 0.17185025692665928,
        0.2231435513142097, 0.2719337154836418, 0.3184537311185346, 0.3629054936893685,
        0.40546510810816444, 0.4462871026284195, 0.48550781578170077, 0.5232481437645479,
        0.5596157879354228, 0.5947071077466928, 0.6286086594223742, 0.661398482245365,
    ];

    // One over one and each sixteenth.
    private static ReadOnlySpan<double> StepReciprocals =>
    [
        1.0, 0.9411764705882353, 0.8888888888888888, 0.8421052631578947,
        0.8, 0.7619047619047619, 0.7272727272727273, 0.6956521739130435,
        0.6666666666666666, 0.64, 0.6153846153846154, 0.5925925925925926,
        0.5714285714285714, 0.5517241379310345, 0.5333333333333333, 0.5161290322580645,
    ];

    // Below the first border: the noughts of the product above the line.
    private static ReadOnlySpan<double> SmallNumeratorNoughts =>
    [
        -21.02242974712385, -5.2778355372066486, 1.0000000000070894, -2.5841418677193797,
        -1.6593264187887429, -1.291958597504499, -1.1075438471412518, -1.0223486918257203,
    ];

    // And of the product below it.
    private static ReadOnlySpan<double> SmallDenominatorNoughts =>
    [
        -41.71231062445876, -8.19318858118602, -3.5633472115484848, -2.1293437187570254,
        -1.491491016168074, -1.2138533890414456, -1.0760801136819742, -1.0134457501866234,
    ];

    // The series in one over the number far out, of two terms.
    private static ReadOnlySpan<double> FarSeriesOfTwo =>
    [
        0.08333333332119137, -0.002777571142708969,
    ];

    // Of four.
    private static ReadOnlySpan<double> FarSeriesOfFour =>
    [
        0.08333333333290953, -0.0027777773522524095, 0.0007935128869641844, -0.0005771890268644819,
    ];

    // Of eight.
    private static ReadOnlySpan<double> FarSeriesOfEight =>
    [
        0.08333333333309598, -0.002777777717605562, 0.0007936447627791816, -0.0005949176485969618,
        0.0008316045241367893, -0.0017144163881980096, 0.003738059988828462, -0.00511695529630956,
    ];

    // Between the borders: the noughts of the product above the line.
    private static ReadOnlySpan<double> MiddleNumeratorNoughts =>
    [
        -44.80915068895768, -9.412835290371454, -3.443662014713007, -1.4777007076373339,
        -0.6141091163391442, -0.23157674609865453, -0.048874810545154704,
    ];

    // And of the product below it.
    private static ReadOnlySpan<double> MiddleDenominatorNoughts =>
    [
        -82.27591560063709, -14.56281571764002, -5.201990312146981, -2.293271883973741,
        -1.0742628098109357, -0.44083977020065385, -0.15523770855500355, -0.027342864372157546,
    ];

    // The series about the first nought below minus two.
    private static ReadOnlySpan<double> FirstNoughtSeries =>
    [
        1.5156034480216574, 4.858320951634164, 1.411291143065722, 8.721782533183026,
        5.8004160810161975, 24.828757532203195, 23.995763760665245,
    ];

    // About the second.
    private static ReadOnlySpan<double> SecondNoughtSeries =>
    [
        -1.9143501856115988, 9.57518947570967, -20.095134916873302, 62.627282710722085,
        -194.766146075866, 646.9063894581668, -2194.0017863504936, 7596.5102418865035,
    ];

    // About the third.
    private static ReadOnlySpan<double> ThirdNoughtSeries =>
    [
        7.781884658131351, 25.831338372388036, 112.26898629717154, 588.8907416229549,
        3277.1937988413574, 19024.282530470795, 113553.17206745526,
    ];

    // The numbers whose result the double cannot settle, by their bits. The
    // original keeps 27: the other 24 are for the ways of rounding that
    // are not to nearest, which the platform has none of.
    private static ReadOnlySpan<uint> HardNumbers => [998003626U, 2007783028U, 2966876874U];

    // What the result of each is, by its bits.
    private static ReadOnlySpan<uint> HardResults => [1085396577U, 2060396467U, 1101149529U];

    /// <summary>Gives the logarithm of the size of gamma of a number in single precision, rounded correctly, with the sign of gamma, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="sign">One where gamma is above nothing, and one below nothing where it is below.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest the logarithm that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float LogGamma<TFlags>(float x, out int sign, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        var floor = MathF.Floor(x);
        var size = MathF.Abs(x);
        var bits = BitConverter.SingleToUInt32Bits(size);
        if (bits >= 0xffu << 23 || (floor == x && (x <= 0.0f || x == 1.0f || x == 2.0f)))
        {
            return GiveOfNoOrdinaryNumber(x, bits, out sign, ref flags);
        }

        // Gamma is below nothing between a whole number below nothing
        // that is odd and the one above it.
        sign = floor >= 0 ? 1 : 1 - (((int)floor & 1) << 1);
        double z = size;
        double s = x;
        double f;
        if (z < SmallBelow)
        {
            f = (((SmallScale * s) * MultiplyEight(s, SmallNumeratorNoughts)) / MultiplyEight(s, SmallDenominatorNoughts)) - GiveLog(z);
        }
        else if (z > FarAbove)
        {
            if (x >= (float)OverflowsFrom)
            {
                // A product and a sum that go past the largest number
                // where the result does.
                var past = MathF.FusedMultiplyAdd(x, (float)OverflowSlope, (float)OverflowBase);
                flags.Raise(float.IsInfinity(past)
                    ? FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact
                    : FloatingPointStatusFlags.Inexact);
                return past;
            }

            var lz = GiveLog(z);
            f = ((z - 0.5) * (lz - 1)) + HalfLogOfTwoPi;
            if (z < TwoToThe20)
            {
                var iz = 1.0 / z;
                var iz2 = iz * iz;
                if (size > 1198.0f)
                {
                    f += iz * (1.0 / 12.0);
                }
                else if (z > SeriesOfTwoAbove)
                {
                    var c = FarSeriesOfTwo;
                    f += iz * (c[0] + (iz2 * c[1]));
                }
                else if (z > SeriesOfFourAbove)
                {
                    var c = FarSeriesOfFour;
                    var iz4 = iz2 * iz2;
                    f += iz * ((c[0] + (iz2 * c[1])) + (iz4 * (c[2] + (iz2 * c[3]))));
                }
                else
                {
                    var c = FarSeriesOfEight;
                    var iz4 = iz2 * iz2;
                    var iz8 = iz4 * iz4;
                    var p = ((c[0] + (iz2 * c[1])) + (iz4 * (c[2] + (iz2 * c[3])))) + (iz8 * ((c[4] + (iz2 * c[5])) + (iz4 * (c[6] + (iz2 * c[7])))));
                    f += iz * p;
                }
            }

            if (x < 0.0f)
            {
                f = LogOfPi - f - lz;
                f -= GiveLog(GiveSineOfPiTimes(x - floor));
            }
        }
        else
        {
            f = ((((z - 1) * (z - 2)) * MiddleScale) * MultiplySeven(z, MiddleNumeratorNoughts)) / MultiplyEight(z, MiddleDenominatorNoughts);
            if (x < 0.0f)
            {
                if (bits < 0x40301b93u && bits > 0x402f95c2u)
                {
                    // Next to the second nought below minus two: a series
                    // about it, of the distance from it.
                    var c = SecondNoughtSeries;
                    var h = (s + SecondNoughtHigh) - SecondNoughtLow;
                    var h2 = h * h;
                    var h4 = h2 * h2;
                    f = h * ((c[0] + (h * c[1])) + (h2 * (c[2] + (h * c[3]))) + (h4 * ((c[4] + (h * c[5])) + (h2 * (c[6] + (h * c[7]))))));
                }
                else if (bits > 0x401ceccbu && bits < 0x401d95cau)
                {
                    // Next to the first.
                    var c = FirstNoughtSeries;
                    var h = (s + FirstNoughtHigh) + FirstNoughtLow;
                    var h2 = h * h;
                    var h4 = h2 * h2;
                    f = h * ((c[0] + (h * c[1])) + (h2 * (c[2] + (h * c[3]))) + (h4 * ((c[4] + (h * c[5])) + (h2 * c[6]))));
                }
                else if (bits > 0x40492009u && bits < 0x404940efu)
                {
                    // Next to the third.
                    var c = ThirdNoughtSeries;
                    var h = (s + ThirdNoughtHigh) + ThirdNoughtLow;
                    var h2 = h * h;
                    var h4 = h2 * h2;
                    f = h * ((c[0] + (h * c[1])) + (h2 * (c[2] + (h * c[3]))) + (h4 * ((c[4] + (h * c[5])) + (h2 * c[6]))));
                }
                else
                {
                    f = LogOfPi - f;
                    f -= GiveLog(GiveSineOfPiTimes(x - floor) * z);
                }
            }
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);
        var result = (float)f;

        // So near half way between two numbers that the double may not
        // tell which way it rounds: one of those in the table, if any.
        return ((BitConverter.DoubleToUInt64Bits(f) + 5) & 0xfffffff) <= 31 ? FindHardCase(x, result) : result;
    }

    // Infinity and what is no number; a whole number at or below
    // nothing, where gamma has none; and one and two, where the
    // logarithm is nothing.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveOfNoOrdinaryNumber<TFlags>(float x, uint bits, out int sign, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        sign = 1;
        if (bits >= 0xffu << 23)
        {
            if (bits == 0xffu << 23)
            {
                return x * x;
            }

            if (bits < 0x7fc00000u)
            {
                flags.Raise(FloatingPointStatusFlags.Invalid);
            }

            return x + x;
        }

        if (x <= 0.0f)
        {
            // Nothing has the sign it is written with; a whole number
            // below nothing has one, as the original has it.
            if (bits == 0)
            {
                sign = 1 - (2 * (int)(BitConverter.SingleToUInt32Bits(x) >> 31));
            }

            flags.Raise(FloatingPointStatusFlags.DivideByZero);
            return float.PositiveInfinity;
        }

        return 0.0f;
    }

    // The product of a number's distances from seven numbers.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double MultiplySeven(double x, ReadOnlySpan<double> c) =>
        (((x - c[0]) * (x - c[1])) * ((x - c[2]) * (x - c[3]))) * (((x - c[4]) * (x - c[5])) * (x - c[6]));

    // The product of a number's distances from eight numbers.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double MultiplyEight(double x, ReadOnlySpan<double> c) =>
        (((x - c[0]) * (x - c[1])) * ((x - c[2]) * (x - c[3]))) * (((x - c[4]) * (x - c[5])) * ((x - c[6]) * (x - c[7])));

    // The sine of pi times a number between nothing and one, over four:
    // a quarter less the square of its distance from a half, times a
    // series in that square.
    private static double GiveSineOfPiTimes(double x)
    {
        var c = SineSeries;
        x -= 0.5;
        var x2 = x * x;
        var x4 = x2 * x2;
        var x8 = x4 * x4;
        return (0.25 - x2) * ((c[0] + (x2 * c[1])) + (x4 * (c[2] + (x2 * c[3]))) + (x8 * ((c[4] + (x2 * c[5])) + (x4 * (c[6] + (x2 * c[7]))))));
    }

    // The logarithm of a number above nothing, in double precision: the
    // number is brought next to one by one over a sixteenth read from a
    // table, whose logarithm is read beside it, and what is left is a
    // series.
    private static double GiveLog(double x)
    {
        var bits = BitConverter.DoubleToUInt64Bits(x);
        var e = (int)(bits >> 52) - 0x3ff;
        var c = LogSeries;
        var i = (int)((bits >> 48) & 0xf);
        var fraction = BitConverter.UInt64BitsToDouble((bits & (~0UL >> 12)) | (0x3ffUL << 52));
        var z = (StepReciprocals[i] * fraction) - 1;
        var z2 = z * z;
        var z4 = z2 * z2;
        return (e * LogOfTwo) + LogOfSteps[i] + (z * ((c[0] + (z * c[1])) + (z2 * (c[2] + (z * c[3]))) + (z4 * ((c[4] + (z * c[5])) + (z2 * (c[6] + (z * c[7])))))));
    }

    // The result for one of the numbers the double cannot settle; what
    // was worked out for any other.
    private static float FindHardCase(float x, float worked)
    {
        var index = HardNumbers.IndexOf(BitConverter.SingleToUInt32Bits(x));
        return index < 0 ? worked : BitConverter.UInt32BitsToSingle(HardResults[index]);
    }
}
