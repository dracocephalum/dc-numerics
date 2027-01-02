// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary64/tgamma/tgamma.c and lgamma/lgamma.c
// (https://core-math.gitlabpages.inria.fr/), whose notices follow and are
// kept with it:
//
// tgamma.c: Copyright (c) 2024 Alexei Sibidanov <sibid@uvic.ca>.
// lgamma.c: Copyright (c) 2025 Alexei Sibidanov <sibid@uvic.ca>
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
using static Dracocephalum.Numerics.Functions.PairArithmetic;

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// The logarithm of a number above nothing, as two doubles or as three:
/// some hundred bits, or a hundred and fifty, which is what a function
/// rounded correctly works in before it rounds once. The gamma function
/// and its logarithm each write the first out in their source, the same
/// but for what the second does for a number too small to have an
/// exponent of its own, and share it here; the one in three doubles is
/// the second's, for its exact way. Neither is a function a caller has.
/// </summary>
/// <remarks>
/// The number is brought next to one by two reciprocals read from
/// tables, whose logarithms are read beside them, and what is left is a
/// short series. The two share the reciprocals, and each has the
/// logarithms to its own number of bits.
/// </remarks>
internal static class PairLogarithm
{
    // The logarithm of two, its leading bits alone, so that a whole multiple of it is exact.
    private const double LogOfTwoHigh = 0.6931471805437468;

    // What those leave out of the logarithm of two.
    private const double LogOfTwoLow = 1.619851018665656E-11;

    // The logarithm: for each of 32 stretches of the bits after the first, where its row of the two tables begins.
    private static ReadOnlySpan<int> LogIndexBase =>
    [
        301, 7189, 13383, 18923,
        23845, 28184, 31969, 35231,
        37996, 40288, 42129, 43542,
        44546, 45160, 45399, 45281,
        44821, 44032, 42929, 41522,
        39825, 37848, 35602, 33097,
        30341, 27345, 24115, 20661,
        16989, 13107, 9022, 4740,
    ];

    // And how that moves across the stretch.
    private static ReadOnlySpan<int> LogIndexSlope =>
    [
        27565, 24786, 22167, 19696,
        17361, 15150, 13054, 11064,
        9173, 7372, 5657, 4020,
        2457, 962, -468, -1838,
        -3151, -4412, -5622, -6786,
        -7905, -8982, -10020, -11020,
        -11985, -12916, -13816, -14685,
        -15526, -16339, -17126, -17889,
    ];

    // One over a number near each of 33 coarse steps between one and two.
    private static ReadOnlySpan<double> LogCoarseReciprocals =>
    [
        1.0, 0.97857666015625, 0.9575958251953125, 0.9370880126953125,
        0.9170074462890625, 0.8973541259765625, 0.8781280517578125, 0.85931396484375,
        0.8408966064453125, 0.8228759765625, 0.8052520751953125, 0.787994384765625,
        0.7711029052734375, 0.75457763671875, 0.7384185791015625, 0.72259521484375,
        0.7071075439453125, 0.69195556640625, 0.6771240234375, 0.6626129150390625,
        0.6484222412109375, 0.634521484375, 0.6209259033203125, 0.6076202392578125,
        0.5946044921875, 0.5818634033203125, 0.56939697265625, 0.55718994140625,
        0.545257568359375, 0.5335693359375, 0.5221405029296875, 0.510955810546875,
        0.5,
    ];

    // One over a number near each of 33 fine steps within a coarse one.
    private static ReadOnlySpan<double> LogFineReciprocals =>
    [
        1.0, 0.9993209838867188, 0.9986495971679688, 0.9979705810546875,
        0.9972991943359375, 0.9966201782226562, 0.9959487915039062, 0.995269775390625,
        0.994598388671875, 0.993927001953125, 0.993255615234375, 0.992584228515625,
        0.991912841796875, 0.991241455078125, 0.990570068359375, 0.989898681640625,
        0.989227294921875, 0.988555908203125, 0.9878921508789062, 0.9872207641601562,
        0.9865570068359375, 0.9858856201171875, 0.9852218627929688, 0.9845504760742188,
        0.98388671875, 0.9832229614257812, 0.9825515747070312, 0.9818878173828125,
        0.9812240600585938, 0.980560302734375, 0.9798965454101562, 0.9792327880859375,
        0.9785690307617188,
    ];

    // Less the logarithm of each coarse reciprocal: its low part and then its high one.
    private static ReadOnlySpan<double> LogCoarse =>
    [
        0.0, 0.0,
        1.1805475025881996E-11, 0.021656150638591498,
        -9.620459248759583E-12, 0.043329484411515296,
        2.2381913049988747E-12, 0.06497807084815577,
        -5.79458410707672E-13, 0.08663968648761511,
        -2.6624789748145337E-11, 0.10830470558721572,
        -2.2292260740422744E-11, 0.1299628511769697,
        9.843703839717895E-12, 0.15162092336686328,
        -1.7761531107138346E-11, 0.1732865677913651,
        1.4251836448079743E-11, 0.19494978641159832,
        2.887893963022136E-11, 0.21659991366323084,
        1.8461633870186113E-11, 0.23826431506313384,
        1.1859820251841252E-11, 0.2599334444385022,
        8.834820147665131E-12, 0.28159710782347247,
        -7.726273340607149E-12, 0.30324443482095376,
        1.117916252476488E-11, 0.32490608241641894,
        -1.98409739147048E-11, 0.3465725115966052,
        -2.4593969522959916E-11, 0.36823353584622964,
        2.576514930906998E-11, 0.38990082719828933,
        -7.87506100249456E-12, 0.41156429785769433,
        4.488887551075488E-12, 0.43321318802190945,
        -1.4609868709141755E-12, 0.45488413207931444,
        -5.6702471219541234E-12, 0.4765435224981047,
        -2.580584990045347E-11, 0.4982051986735314,
        -2.2628853941503407E-11, 0.5198588134953752,
        2.8774315834786872E-11, 0.541519560967572,
        4.147037585794395E-12, 0.5631774208741263,
        6.48990635341273E-12, 0.5848490892676637,
        1.3701873260374077E-11, 0.6064969934523106,
        1.8042386061707884E-11, 0.6281662523979321,
        2.619607956389178E-11, 0.6498185645905323,
        7.639207107015401E-12, 0.6714721689349972,
        1.619851018665656E-11, 0.6931471805437468,
    ];

    // Less the logarithm of each fine reciprocal: its low part and then its high one.
    private static ReadOnlySpan<double> LogFine =>
    [
        0.0, 0.0,
        1.709805765329567E-11, 0.0006792467320337892,
        -2.231943549566878E-11, 0.0013513154699467123,
        -3.638348190962335E-12, 0.0020314810099080205,
        2.740056000223127E-12, 0.0027044594171456993,
        9.168597520525822E-12, 0.003385546267963946,
        2.4540440936088917E-11, 0.0040594368474558,
        1.5009171463582344E-11, 0.004741447512060404,
        1.2613662256246141E-11, 0.005416252766735852,
        -2.792506862060493E-11, 0.006091513729188591,
        -1.4668297352289026E-11, 0.0067672309232875705,
        -2.905110310849348E-11, 0.00744340504752472,
        2.336697837618598E-11, 0.00812003662576899,
        5.45172079262684E-12, 0.008797126414719969,
        1.4158898442100886E-11, 0.009474674938246608,
        -2.6915924741535216E-11, 0.010152682894840837,
        -1.8288002708318293E-11, 0.010831150808371603,
        2.4381726776653702E-11, 0.011510079319123179,
        -2.7556004673636035E-11, 0.012181746249552816,
        2.7786481367291052E-11, 0.012861592636909336,
        -1.7960528873510352E-11, 0.013534168247133493,
        -2.580948445313029E-11, 0.014214935072232038,
        1.0140750530812659E-11, 0.014888421748764813,
        -1.0241168790061936E-11, 0.01557011145632714,
        1.8309433726799584E-11, 0.016244511760305613,
        -1.42875891813086E-11, 0.01691936724819243,
        -1.1656619771583104E-11, 0.017602443287614733,
        1.1096525510425294E-12, 0.018278216070029885,
        3.2313014206992063E-12, 0.018954445840790868,
        -2.711381937257544E-11, 0.019631133240181953,
        5.923832621821805E-12, 0.020308278792072088,
        2.4830589227130413E-11, 0.020985883194953203,
    ];

    // The series of the logarithm of one and a little, from the square on.
    private static ReadOnlySpan<double> LogSeries =>
    [
        -0.4999999999999975, 0.3333333333330846, -0.2500000406974906, 0.20000154654086305,
    ];

    // The logarithm of two in three parts, the first with few enough bits that a whole multiple of it is exact.
    private const double ExactLogOfTwoHigh = 0.6931471805598903;

    // Its second part.
    private const double ExactLogOfTwoMiddle = 5.49792301870721E-14;

    // Its third part.
    private const double ExactLogOfTwoLow = 1.1612227229362532E-26;

    // Less the logarithm of each coarse reciprocal, in three doubles: the lowest first.
    private static ReadOnlySpan<double> ExactLogCoarse =>
    [
        0.0, 0.0, 0.0,
        3.631929162536462E-29, 2.0941757827716038E-13, 0.021656150650187556,
        2.2598598029406585E-30, 1.5660879529939535E-13, 0.04332948440173823,
        4.1769576015476015E-29, 1.9182822600978607E-13, 0.06497807085020213,
        3.125925969906054E-29, 1.0266261562202417E-13, 0.08663968648693299,
        7.31390738409895E-30, 2.0530395415604762E-13, 0.10830470556038563,
        1.994040004111065E-29, 2.177331284572296E-13, 0.1299628511544597,
        2.594441775177296E-29, 6.663579565891687E-14, 0.15162092337664035,
        3.479485950410588E-29, 2.009892528769876E-13, 0.17328656777340257,
        2.77942884873107E-29, 1.5466857059935615E-13, 0.1949497864256955,
        3.0860856080722057E-29, 2.4828489308877232E-15, 0.2165999136921073,
        2.2113750409948636E-30, 4.436615928431593E-14, 0.2382643150815511,
        6.731128983411544E-30, 3.638912879318423E-14, 0.2599334444503256,
        4.446039276577361E-29, 1.9462048082231264E-13, 0.28159710783211267,
        4.7411841807855634E-30, 4.431624462740781E-15, 0.30324443481322305,
        2.965320667894069E-29, 3.785242804650824E-14, 0.32490608242756025,
        4.754925796688543E-29, 1.6790952429962386E-13, 0.3465725115765963,
        1.5634267231987984E-29, 1.8976110035237755E-13, 0.3682335358214459,
        3.4994051078322086E-29, 7.19239839847586E-14, 0.38990082722398256,
        4.05640541367031E-29, 8.301763801856114E-14, 0.41156429784973625,
        1.890356188539675E-30, 1.6878771765407881E-13, 0.43321318802622955,
        3.0267797085988697E-29, 1.3062885718844884E-13, 0.4548841320777228,
        1.2992782280660457E-29, 1.4094764126678257E-14, 0.4765435224924204,
        1.3129329630988603E-29, 1.147491000749832E-13, 0.4982051986476108,
        3.936541185274357E-29, 1.0851360281979966E-13, 0.5198588134726378,
        2.3866240117401116E-29, 1.2523272893963328E-13, 0.5415195609962211,
        2.1496551095060266E-29, 5.431142781621759E-14, 0.563177420878219,
        1.5002017591055101E-29, 1.2344344100223237E-13, 0.5848490892740301,
        3.438517882799412E-29, 5.945273378015337E-14, 0.606496993465953,
        6.436459592372268E-30, 7.986570169255212E-14, 0.6281662524158946,
        4.592126310488655E-30, 4.810688792009239E-14, 0.6498185646166803,
        8.407218677377686E-30, 1.3587581738874287E-13, 0.6714721689425005,
        1.94704509238075E-31, 5.497923018708371E-14, 0.6931471805598903,
    ];

    // Less the logarithm of each fine reciprocal, in three doubles: the lowest first.
    private static ReadOnlySpan<double> ExactLogFine =>
    [
        0.0, 0.0, 0.0,
        3.235803058596668E-29, 4.5031995053266677E-14, 0.0006792467490868148,
        4.0670182827322255E-29, 1.9055837321119352E-13, 0.0013513154474367184,
        1.2679584433279982E-29, 2.270042915726098E-13, 0.002031481006042668,
        3.189791038972655E-29, 1.1571894904342463E-14, 0.0027044594198741834,
        1.401862743337263E-29, 7.365050279653966E-14, 0.003385546277058893,
        4.3520586956352686E-29, 2.1145766366308582E-13, 0.004059436871784783,
        4.076976046100068E-29, 2.5088843290295976E-15, 0.004741447527067066,
        6.091084835257411E-30, 1.0811010686837793E-13, 0.005416252779241404,
        3.492819732455552E-29, 4.189345891261241E-14, 0.006091513701221629,
        4.127408454073453E-29, 1.1099155152105853E-13, 0.006767230908508282,
        4.134475766912839E-29, 5.2727348240223586E-14, 0.00744340501842089,
        3.7399652272710014E-29, 1.7486348097631163E-13, 0.008120036648961104,
        2.9585027653035443E-29, 2.2212625743250315E-13, 0.008797126419949564,
        3.1285454289688137E-29, 6.173056462049871E-14, 0.009474674952343776,
        4.46616902486834E-29, 1.415426362094E-13, 0.01015268286778337,
        3.4358733316370244E-29, 1.2926500258350503E-13, 0.010831150789954336,
        2.2428693945691508E-29, 5.2743504227872215E-14, 0.011510079343452162,
        4.5706085709959194E-29, 1.8358373043827692E-13, 0.012181746221813228,
        1.945219607319051E-29, 4.6892963216740145E-14, 0.012861592664648924,
        5.760286522039024E-31, 1.9914865049789936E-15, 0.013534168229170973,
        3.5386399061077456E-29, 1.1111454739816318E-13, 0.014214935046311439,
        2.64134422197228E-29, 1.3630881131044852E-13, 0.014888421758769255,
        3.1140126750143016E-29, 2.1802028032673822E-13, 0.015570111445867951,
        5.033545809471978E-29, 1.1953969134102053E-13, 0.016244511778495507,
        7.86540137262246E-30, 3.6952371615020743E-14, 0.016919367233867888,
        2.380625606809352E-30, 1.66811351464963E-13, 0.017602443275791302,
        3.317413768628623E-29, 2.0015784926960108E-13, 0.01827821607093938,
        2.6110825194808474E-30, 4.806996449395728E-14, 0.0189544458439741,
        2.160046182979622E-29, 1.7102168061240755E-13, 0.01963113321289711,
        7.308706692955563E-30, 1.2117060297771795E-14, 0.020308278797983803,
        1.228890698366805E-29, 4.685860381811971E-14, 0.020985883219736934,
        2.223639156862798E-29, 1.9494834532892496E-13, 0.021663947100478254,
    ];

    // The series of the logarithm of one and a little, over the little: each term a high part and a low one.
    private static ReadOnlySpan<double> ExactLogSeries =>
    [
        1.0, 4.9086000877204215E-36,
        -0.5, 2.4435592135551845E-30,
        0.3333333333333333, 1.8503717075875656E-17,
        -0.25, -2.0062798904959609E-22,
        0.2, -1.105743672876824E-17,
        -0.16666666666666222, -2.115592810301991E-18,
        0.1428571428566262, -5.34817649119905E-18,
        -0.12500003652775224, 8.19918290175534E-18,
        0.11111294767790256, 3.9233912358975886E-18,
    ];

    /// <summary>Gives the logarithm of a number above nothing, as three doubles.</summary>
    /// <param name="x">The number, which is above nothing and is one.</param>
    /// <returns>The logarithm rounded, what that leaves out, and what is left out of that.</returns>
    internal static (double High, double Middle, double Low) GiveInThree(double x)
    {
        var bits = BitConverter.DoubleToUInt64Bits(x);
        var biased = (int)(bits >> 52);
        if (biased == 0)
        {
            var shift = BitOperations.LeadingZeroCount(bits);
            bits <<= shift - 11;
            biased -= shift - 12;
        }

        var exponent = biased - 0x3ff;
        bits &= ~0UL >> 12;
        double ed = exponent;
        var i = (int)(bits >> (52 - 5));
        var d = (long)(bits & (~0UL >> 17));
        var j = unchecked(bits + ((ulong)LogIndexBase[i] << 33) + (ulong)(LogIndexSlope[i] * (d >> 16))) >> (52 - 10);
        var fraction = BitConverter.UInt64BitsToDouble(bits | (0x3ffUL << 52));
        var coarse = (int)(j >> 5);
        var fine = (int)(j & 0x1f);
        var r = LogCoarseReciprocals[coarse] * LogFineReciprocals[fine];
        var o = r * fraction;
        var dxl = Math.FusedMultiplyAdd(r, fraction, -o);
        var dxh = o - 1;
        dxh = AddQuickly(dxh, dxl, out dxl);
        var series = ExactLogSeries;
        var fl = dxh * (series[12] + (dxh * (series[14] + (dxh * series[16]))));
        var fh = EvaluatePairsAtPair(dxh, dxl, series[..12], ref fl);
        fh = MultiplyPairs(dxh, dxl, fh, fl, out fl);
        var coarseLog = ExactLogCoarse;
        var fineLog = ExactLogFine;
        var s2 = coarseLog[(3 * coarse) + 2] + fineLog[(3 * fine) + 2];
        var s1 = coarseLog[(3 * coarse) + 1] + fineLog[(3 * fine) + 1];
        var s0 = coarseLog[3 * coarse] + fineLog[3 * fine];
        var high = ExactLogOfTwoHigh * ed;
        var middle = ExactLogOfTwoMiddle * ed;
        var low = ExactLogOfTwoLow * ed;
        high += s2;
        middle = AddPairsOfAnySize(middle, low, s1, s0, out low);
        middle = AddPairsOfAnySize(middle, low, fh, fl, out low);
        high = AddQuickly(high, middle, out middle);
        middle = AddQuickly(middle, low, out low);
        return (high, middle, low);
    }

    /// <summary>Gives the logarithm of a number above nothing, as two doubles.</summary>
    /// <param name="x">The number, which is above nothing and is one.</param>
    /// <returns>The logarithm rounded, and what that leaves out.</returns>
    internal static (double High, double Low) Give(double x)
    {
        var bits = BitConverter.DoubleToUInt64Bits(x);
        var biased = (int)(bits >> 52);
        if (biased == 0)
        {
            // A number too small to have an exponent of its own: its
            // bits are moved up to where those of another lie.
            var shift = BitOperations.LeadingZeroCount(bits);
            bits <<= shift - 11;
            biased -= shift - 12;
        }

        var exponent = biased - 0x3ff;
        bits &= ~0UL >> 12;
        var i = (int)(bits >> (52 - 5));
        var d = (long)(bits & (~0UL >> 17));
        var j = unchecked(bits + ((ulong)LogIndexBase[i] << 33) + (ulong)(LogIndexSlope[i] * (d >> 16))) >> (52 - 10);
        var fraction = BitConverter.UInt64BitsToDouble(bits | (0x3ffUL << 52));
        var coarse = (int)(j >> 5);
        var fine = (int)(j & 0x1f);
        var r = LogCoarseReciprocals[coarse] * LogFineReciprocals[fine];
        var o = r * fraction;
        var dxl = Math.FusedMultiplyAdd(r, fraction, -o);
        var dxh = o - 1;
        var series = LogSeries;
        var dx = Math.FusedMultiplyAdd(r, fraction, -1);
        var dx2 = dx * dx;
        var f = dx2 * Math.FusedMultiplyAdd(dx2, Math.FusedMultiplyAdd(dx, series[3], series[2]), Math.FusedMultiplyAdd(dx, series[1], series[0]));
        var coarseLog = LogCoarse;
        var fineLog = LogFine;
        var lt = Math.FusedMultiplyAdd(exponent, LogOfTwoHigh, coarseLog[(2 * coarse) + 1] + fineLog[(2 * fine) + 1]);
        var high = lt + dxh;
        var low = (lt - high) + dxh;
        low += Math.FusedMultiplyAdd(LogOfTwoLow, exponent, coarseLog[2 * coarse] + fineLog[2 * fine]) + dxl;
        low += f;
        return (high, low);
    }
}
