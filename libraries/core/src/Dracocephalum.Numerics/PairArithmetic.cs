// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary64/sin/sin.c (https://core-math.gitlabpages.inria.fr/), whose
// notice follows and is kept with it:
//
// Copyright (c) 2026 Paul Zimmermann and Alexei Sibidanov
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
}
