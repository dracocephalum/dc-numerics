// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary32/log/logf.c (https://core-math.gitlabpages.inria.fr/), whose
// notice follows and is kept with it:
//
// Copyright (c) 2023-2026 Alexei Sibidanov and Paul Zimmermann.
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
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// The natural logarithm in single precision, rounded correctly: the
/// number a <see cref="float"/> can hold that is nearest the true value,
/// for every number. <see cref="ElementaryFunctionsF"/> is what a caller
/// uses.
/// </summary>
/// <remarks>
/// <para>
/// It is worked out in double precision and rounded once. A number is a
/// power of two times a number between one and two; that one is
/// multiplied by one over the 64th nearest it, from a table, which
/// leaves one and a little. The logarithm is then the power times the
/// logarithm of two, the logarithm of the 64th from a second table, and
/// a polynomial in the little.
/// </para>
/// <para>
/// A short polynomial gives the result with a bound on its error. Where
/// the two ends of the bound round to one number, that is the result;
/// where they do not, a longer polynomial is taken, and the parts are
/// added smallest first. Where the sum of that lies, as near as a double
/// can tell, midway between two numbers of single precision, what the
/// last addition lost says which side it is on. There are few enough
/// numbers of single precision for every one to have been tried, which
/// is how it is known that this settles each.
/// </para>
/// <para>
/// Each step is as the original writes it, none fused: with no exact way
/// behind it, the double worked out is to be the original's to the bit.
/// </para>
/// </remarks>
internal static class LogarithmF
{
    private const uint QuietNaN = 0x7fc00000u;

    // The logarithm of two.
    private const double LogOfTwo = 0.6931471805599453;

    // What the quick result's error is within.
    private const double QuickBound = 2.2572521629626863E-10;

    // The logarithm of two again, a little above it, which a whole number
    // below 256 in size multiplies with nothing lost.
    private const double LogOfTwoShort = 0.6931471805599472;

    // How far above it that is.
    private const double LogOfTwoExcess = 1.8641886737243033E-15;

    // Nearer one than this, the logarithm is the longer polynomial alone.
    private const float NextToOne = 0.0009765625f;

    // The quick polynomial, in the number less one.
    private static ReadOnlySpan<double> QuickTerms =>
    [
        1.0000000014444432, -0.5000150201101822, 0.3332912677830366,
    ];

    // The longer one, from the term of the square on.
    private static ReadOnlySpan<double> CloserTerms =>
    [
        -0.5, 0.3333333333337377, -0.25000000000064687, 0.1999999917184808,
        -0.16666665689564816, 0.14291141156288886, -0.12505426680916787,
    ];

    // One over each 64th from one to two, and so from one down to a half.
    private static ReadOnlySpan<double> Reciprocals =>
    [
        1.0, 0.9846153855323792, 0.969696968793869, 0.9552238807082176,
        0.9411764703691006, 0.9275362323969603, 0.9142857138067484, 0.9014084506779909,
        0.8888888880610466, 0.876712329685688, 0.8648648653179407, 0.8533333335071802,
        0.8421052638441324, 0.8311688303947449, 0.8205128200352192, 0.8101265821605921,
        0.8000000007450581, 0.7901234570890665, 0.7804878056049347, 0.7710843365639448,
        0.7619047611951828, 0.7529411762952805, 0.744186045601964, 0.7356321830302477,
        0.7272727265954018, 0.7191011235117912, 0.7111111115664244, 0.7032967042177916,
        0.6956521738320589, 0.6881720423698425, 0.6808510646224022, 0.673684211447835,
        0.666666666045785, 0.6597938146442175, 0.6530612241476774, 0.6464646458625793,
        0.6400000005960464, 0.6336633656173944, 0.627450980246067, 0.6213592234998941,
        0.615384615957737, 0.6095238104462624, 0.6037735845893621, 0.5981308408081532,
        0.5925925932824612, 0.5871559642255306, 0.5818181820213795, 0.5765765774995089,
        0.5714285708963871, 0.5663716811686754, 0.5614035092294216, 0.5565217398107052,
        0.551724137738347, 0.5470085479319096, 0.5423728805035353, 0.5378151256591082,
        0.533333333209157, 0.5289256200194359, 0.5245901644229889, 0.5203252024948597,
        0.5161290317773819, 0.5120000001043081, 0.5079365074634552, 0.5039370078593493,
        0.5,
    ];

    // Less the logarithm of each of those.
    private static ReadOnlySpan<double> LogsOf64ths =>
    [
        -3.5E-14, 0.01550418560460768, 0.030771659598041262, 0.04580953591484388,
        0.060624622049230484, 0.07522342068457975, 0.08961215921352109, 0.10379679371071239,
        0.11778303658767103, 0.13157635674094637, 0.14518200932059394, 0.15860502997287676,
        0.17185025611171698, 0.18492233942529956, 0.19782574391196148, 0.2105647692528338,
        0.2231435503828522, 0.23556607093438212, 0.2478361629732237, 0.25995752545552514,
        0.27193371641492936, 0.28376817336344023, 0.29546421411616175, 0.3070250364881339,
        0.3184537320498222, 0.32975328648884833, 0.34092658633027395, 0.3519764218474708,
        0.36290549380574877, 0.37371641072487166, 0.3844116977461438, 0.39499380687295393,
        0.40546510903945193, 0.41582789482353383, 0.426084395834734, 0.4362367677062056,
        0.4462871016970619, 0.456237434616602, 0.46608973015739485, 0.47584590454978676,
        0.4855078148503432, 0.4950772652844173, 0.5045560112762293, 0.5139457516260683,
        0.5232481426003596, 0.53246479729783, 0.5415972820834634, 0.5506471163519167,
        0.5596157888667103, 0.5685047357891911, 0.5773153642198814, 0.5860490437811823,
        0.5947071080959038, 0.6032908497500271, 0.6118015426775647, 0.6202404104794182,
        0.6286086596551698, 0.6369074618877882, 0.6451379604422272, 0.6533012734679021,
        0.6613984831766526, 0.6694306537388675, 0.6773988245230937, 0.6853040031279882,
        0.6931471805599103,
    ];

    /// <summary>Gives the natural logarithm of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags; one that ignores them leaves nothing of them in the routine.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest log(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float Log<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        var bits = BitConverter.SingleToUInt32Bits(x);
        if (bits < (1u << 23) || bits >= 0x7f800000u)
        {
            return GiveLogOfNoOrdinaryNumber(x, bits, ref flags);
        }

        return GiveLogOfBits(x, bits, ref flags);
    }

    // The logarithm of a number above nothing by its bits, which for a
    // number too small to hold in full are those it would have were
    // there powers that far down.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static float GiveLogOfBits<TFlags>(float x, uint bits, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (bits == 127u << 23)
        {
            // The logarithm of one is nothing, with nothing lost.
            return 0.0f;
        }

        // The power of two, the 64th nearest the rest, and the rest
        // times one over that 64th, less one.
        flags.Raise(FloatingPointStatusFlags.Inexact);
        var m = bits & ((1u << 23) - 1);
        var j = (int)((m + (1u << 16)) >> 17);
        var e = (unchecked((int)bits) >> 23) - 127;
        var rest = BitConverter.UInt64BitsToDouble(((ulong)m | (1023UL << 23)) << 29);
        var z = (rest * Reciprocals[j]) - 1;
        var z2 = z * z;
        var b = QuickTerms;
        var r = (((e * LogOfTwo) + LogsOf64ths[j]) + (z * b[0])) + (z2 * (b[1] + (z * b[2])));
        var upper = (float)r;
        var lower = (float)(r + QuickBound);
        return upper == lower ? upper : WorkOutLogAgain(x, z, z2, e, j);
    }

    // The logarithm where the quick result's two ends round apart.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float WorkOutLogAgain(float x, double z, double z2, int e, int j)
    {
        var c = CloserTerms;
        var f = z2 * ((c[0] + (z * c[1])) + (z2 * ((c[2] + (z * c[3])) + (z2 * ((c[4] + (z * c[5])) + (z2 * c[6]))))));
        if (MathF.Abs(x - 1.0f) < NextToOne)
        {
            // The power and the 64th are nothing here, and the rest is all.
            return (float)(z + f);
        }

        f -= LogOfTwoExcess * e;
        f += z;
        f += LogsOf64ths[j] - LogsOf64ths[0];
        var el = e * LogOfTwoShort;
        var r = el + f;
        if ((BitConverter.DoubleToUInt64Bits(r) & ((1u << 28) - 1u)) == 0)
        {
            // The sum is midway between two numbers of single precision,
            // or is one of them: what the addition lost, made large
            // enough to be seen, moves it to its side.
            var lost = (el - r) + f;
            r += lost * 64.0;
        }

        return (float)r;
    }

    // The logarithm of nothing, of a number below nothing, of an infinity
    // and of what is no number; and of a number too small to hold in
    // full, whose bits are first made those of a number held in full.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveLogOfNoOrdinaryNumber<TFlags>(float x, uint bits, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (bits << 1 == 0)
        {
            // Nothing, with either sign: the infinity below nothing.
            flags.Raise(FloatingPointStatusFlags.DivideByZero);
            return float.NegativeInfinity;
        }

        if (bits == 0x7f800000u)
        {
            return x;
        }

        if (bits << 1 > 0xff000000u)
        {
            // What is no number stays so, and a signaling one is made quiet.
            if ((bits & 0x00400000u) == 0)
            {
                flags.Raise(FloatingPointStatusFlags.Invalid);
            }

            return x + x;
        }

        if (bits >= 0x7f800000u)
        {
            // Below nothing there is no logarithm.
            flags.Raise(FloatingPointStatusFlags.Invalid);
            return BitConverter.UInt32BitsToSingle(QuietNaN);
        }

        // Too small to hold in full: the bits are moved up until the
        // leading one is where a number held in full has it, and the
        // power goes down by as much, below what the bits can say.
        var shift = BitOperations.LeadingZeroCount(bits) - 8;
        bits <<= shift;
        bits = unchecked(bits - ((uint)shift << 23));
        return GiveLogOfBits(x, bits, ref flags);
    }
}
