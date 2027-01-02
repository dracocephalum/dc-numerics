// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary64/sin/sin.c, tgamma/tgamma.c, lgamma/lgamma.c, erf/erf.c and
// erfc/erfc.c (https://core-math.gitlabpages.inria.fr/), whose notices
// follow and are kept with it:
//
// sin.c: Copyright (c) 2026 Paul Zimmermann and Alexei Sibidanov
// tgamma.c: Copyright (c) 2024 Alexei Sibidanov <sibid@uvic.ca>.
// lgamma.c: Copyright (c) 2025 Alexei Sibidanov <sibid@uvic.ca>
// erf.c: Copyright (c) 2023-2025 Paul Zimmermann
// erfc.c: Copyright (c) 2022-2026 Alexei Sibidanov, Paul Zimmermann, Tom Hubrecht and
// Claude-Pierre Jeannerod.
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
/// The arithmetic of a number held as two doubles, a high one that is the
/// number rounded and a low one that is what the rounding left out: twice
/// the bits of a <see cref="double"/>, which is what a function rounded
/// correctly works in before it rounds once. The functions ported from the
/// CORE-MATH project share these, which the original writes out in each
/// of its source files.
/// </summary>
/// <remarks>
/// Each is written into its caller, and each step is in the order the
/// original writes it: the low parts are exact only in that order.
/// </remarks>
internal static class PairArithmetic
{
    /// <summary>Gives the sum of two doubles and what the sum left out, where the first is no smaller in size than the second.</summary>
    /// <param name="x">The larger in size.</param>
    /// <param name="y">The smaller in size.</param>
    /// <param name="error">What the sum left out, exactly.</param>
    /// <returns>The sum, rounded.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double AddQuickly(double x, double y, out double error)
    {
        var s = x + y;
        var z = s - x;
        error = y - z;
        return s;
    }

    /// <summary>Gives the sum of two doubles and what the sum left out, whichever is the larger in size.</summary>
    /// <param name="x">The first.</param>
    /// <param name="y">The second.</param>
    /// <param name="error">What the sum left out, exactly.</param>
    /// <returns>The sum, rounded.</returns>
    /// <remarks>It is not the original's, which has only the sum of a larger and a smaller: it is the sum in six steps, long known, and takes twice as many.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Add(double x, double y, out double error)
    {
        var s = x + y;
        var second = s - x;
        error = (x - (s - second)) + (y - second);
        return s;
    }

    /// <summary>Gives the product of two doubles and what the product left out, exactly.</summary>
    /// <param name="x">The first.</param>
    /// <param name="y">The second.</param>
    /// <param name="low">What the product left out.</param>
    /// <returns>The product, rounded.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Multiply(double x, double y, out double low)
    {
        var high = x * y;
        low = Math.FusedMultiplyAdd(x, y, -high);
        return high;
    }

    /// <summary>Gives the product of two numbers each held as two doubles, less the product of the two low parts, each cross product added in its turn.</summary>
    /// <param name="xh">The high part of the first.</param>
    /// <param name="xl">The low part of the first.</param>
    /// <param name="yh">The high part of the second.</param>
    /// <param name="yl">The low part of the second.</param>
    /// <param name="low">The low part of the product.</param>
    /// <returns>The high part of the product.</returns>
    /// <remarks>
    /// <see cref="MultiplyPairs"/> adds the two cross products to each
    /// other first, which gives other bits: a port takes the one its
    /// original writes.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double MultiplyPairsInTurn(double xh, double xl, double yh, double yl, out double low)
    {
        var high = xh * yh;
        low = Math.FusedMultiplyAdd(xh, yh, -high);
        low = Math.FusedMultiplyAdd(xh, yl, low);
        low = Math.FusedMultiplyAdd(xl, yh, low);
        return high;
    }

    /// <summary>Gives the sum of two numbers each held as two doubles, where the first's high part is no smaller in size than the second's.</summary>
    /// <param name="xh">The high part of the first.</param>
    /// <param name="xl">The low part of the first.</param>
    /// <param name="yh">The high part of the second.</param>
    /// <param name="yl">The low part of the second.</param>
    /// <param name="low">The low part of the sum.</param>
    /// <returns>The high part of the sum.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double AddPairs(double xh, double xl, double yh, double yl, out double low)
    {
        var high = AddQuickly(xh, yh, out var error);
        low = (xl + yl) + error;
        return high;
    }

    /// <summary>Gives the product of two numbers each held as two doubles.</summary>
    /// <param name="xh">The high part of the first.</param>
    /// <param name="xl">The low part of the first.</param>
    /// <param name="ch">The high part of the second.</param>
    /// <param name="cl">The low part of the second.</param>
    /// <param name="low">The low part of the product: what the product of the high parts left out, and the two products of a high part and a low one.</param>
    /// <returns>The high part of the product.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double MultiplyPairs(double xh, double xl, double ch, double cl, out double low)
    {
        var high = xh * ch;

        // The sum of the two cross products is one fused step, as a C
        // compiler makes of it; the other gives what the product above
        // left out, exactly.
        low = Math.FusedMultiplyAdd(xh, cl, xl * ch) + Math.FusedMultiplyAdd(xh, ch, -high);
        return high;
    }

    /// <summary>Gives the sum of two numbers each held as two doubles, whichever high part is the larger in size.</summary>
    /// <param name="xh">The high part of the first.</param>
    /// <param name="xl">The low part of the first.</param>
    /// <param name="yh">The high part of the second.</param>
    /// <param name="yl">The low part of the second.</param>
    /// <param name="low">The low part of the sum.</param>
    /// <returns>The high part of the sum.</returns>
    /// <remarks>The original looks which is the larger and adds them that way round. The sum in six steps gives the same two doubles with no jump on what a number decides.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double AddPairsOfAnySize(double xh, double xl, double yh, double yl, out double low)
    {
        var high = Add(xh, yh, out var error);
        low = (xl + yl) + error;
        return high;
    }

    /// <summary>Gives the product of a double and a number held as two doubles.</summary>
    /// <param name="x">The double.</param>
    /// <param name="ch">The high part of the number.</param>
    /// <param name="cl">The low part of the number.</param>
    /// <param name="low">The low part of the product: what the product with the high part left out, and the product with the low one.</param>
    /// <returns>The high part of the product.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double MultiplyPairByDouble(double x, double ch, double cl, out double low)
    {
        var high = ch * x;

        // The product with the low part goes into the sum in one fused
        // step, as a C compiler makes of it.
        low = Math.FusedMultiplyAdd(cl, x, Math.FusedMultiplyAdd(ch, x, -high));
        return high;
    }

    /// <summary>Gives the product of two numbers each held as two doubles, with the product of the two low parts, as a high part and a low one that do not overlap.</summary>
    /// <param name="xh">The high part of the first.</param>
    /// <param name="xl">The low part of the first.</param>
    /// <param name="yh">The high part of the second.</param>
    /// <param name="yl">The low part of the second.</param>
    /// <param name="low">The low part of the product.</param>
    /// <returns>The high part of the product.</returns>
    /// <remarks>It is the exact way's, and each step is as the original writes it, none fused that is not so there.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double MultiplyPairsInFull(double xh, double xl, double yh, double yl, out double low)
    {
        var high = xh * yh;
        var leftOut = Math.FusedMultiplyAdd(xh, yh, -high);
        var lows = xl * yl;
        var first = lows + (xh * yl);
        var second = first + (xl * yh);
        var third = leftOut + second;
        return AddQuickly(high, third, out low);
    }

    /// <summary>Gives a polynomial of a double, each of whose terms is held as two doubles.</summary>
    /// <param name="x">The double.</param>
    /// <param name="terms">The terms from the constant one up, the high part of each and then its low part.</param>
    /// <param name="low">On the way in, what is added to the last term; on the way out, the low part of the polynomial.</param>
    /// <returns>The high part of the polynomial.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double EvaluatePairs(double x, ReadOnlySpan<double> terms, ref double low)
    {
        var i = (terms.Length / 2) - 1;
        var high = AddQuickly(terms[2 * i], low, out var carried);
        carried += terms[(2 * i) + 1];
        while (--i >= 0)
        {
            high = MultiplyPairByDouble(x, high, carried, out carried);
            high = AddPairsOfAnySize(terms[2 * i], terms[(2 * i) + 1], high, carried, out carried);
        }

        low = carried;
        return high;
    }

    /// <summary>Gives a polynomial of a double, each of whose terms is held as two doubles, where each term is larger in size than what is added to it.</summary>
    /// <param name="x">The double.</param>
    /// <param name="terms">The terms from the constant one up, the high part of each and then its low part.</param>
    /// <param name="low">On the way in, what is added to the last term; on the way out, the low part of the polynomial.</param>
    /// <returns>The high part of the polynomial.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double EvaluatePairsOfLargerTerms(double x, ReadOnlySpan<double> terms, ref double low)
    {
        var i = (terms.Length / 2) - 1;
        var high = AddQuickly(terms[2 * i], low, out var carried);
        carried += terms[(2 * i) + 1];
        while (--i >= 0)
        {
            high = MultiplyPairByDouble(x, high, carried, out carried);
            high = AddPairs(terms[2 * i], terms[(2 * i) + 1], high, carried, out carried);
        }

        low = carried;
        return high;
    }

    /// <summary>Gives a polynomial of a number held as two doubles, each of whose terms is held as two doubles, where each term is larger in size than what is added to it.</summary>
    /// <param name="xh">The high part of the number.</param>
    /// <param name="xl">The low part of the number.</param>
    /// <param name="terms">The terms from the constant one up, the high part of each and then its low part.</param>
    /// <param name="low">On the way in, what is added to the last term; on the way out, the low part of the polynomial.</param>
    /// <returns>The high part of the polynomial.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double EvaluatePairsAtPair(double xh, double xl, ReadOnlySpan<double> terms, ref double low)
    {
        var i = (terms.Length / 2) - 1;
        var high = AddQuickly(terms[2 * i], low, out var carried);
        carried += terms[(2 * i) + 1];
        while (--i >= 0)
        {
            high = MultiplyPairs(xh, xl, high, carried, out carried);
            high = AddPairs(terms[2 * i], terms[(2 * i) + 1], high, carried, out carried);
        }

        low = carried;
        return high;
    }
}
