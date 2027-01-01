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

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// The library's own whole number of 128 bits that is not below nothing,
/// which stands in this library in place of the platform's type of the
/// same name, <see cref="System.UInt128"/>: what a function rounded
/// correctly works in where two doubles are not enough, the slow and
/// exact way of the functions ported from the CORE-MATH project, which
/// the original writes in a type of its compiler's.
/// </summary>
/// <remarks>
/// <para>
/// It has the platform's name so that the platform's is not come by
/// unawares: inside this library the name is this type, and an operation
/// it has none of does not compile. Each operation of the platform's is
/// a call that is not written into its caller, some twenty of them in
/// one sine, and a call the platform compiles quickly and without
/// optimization until a program has run a while. Every operation here is
/// written into its caller, so the exact way is one method, compiled in
/// full at its first call.
/// </para>
/// <para>
/// It is no whole replacement. It has what the exact way asks for, in
/// two halves, and nothing else: no conversion, no text, none of the
/// platform's interfaces. It is never to be made public, where it would
/// be mistaken for the platform's by a caller that names both
/// namespaces. Nothing here depends on the order a machine keeps its
/// bytes in.
/// </para>
/// </remarks>
internal readonly struct UInt128
{
    /// <summary>Initializes a new instance of the <see cref="UInt128"/> struct from its two halves.</summary>
    /// <param name="high">The high 64 bits.</param>
    /// <param name="low">The low 64 bits.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UInt128(ulong high, ulong low)
    {
        High = high;
        Low = low;
    }

    /// <summary>Gets the high 64 bits.</summary>
    public ulong High { get; }

    /// <summary>Gets the low 64 bits.</summary>
    public ulong Low { get; }

    /// <summary>Adds two numbers, keeping the low 128 bits of the sum.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>The sum.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt128 operator +(UInt128 left, UInt128 right)
    {
        var low = left.Low + right.Low;
        return new(left.High + right.High + (low < left.Low ? 1UL : 0UL), low);
    }

    /// <summary>Adds a number of 64 bits to one of 128, keeping the low 128 bits of the sum.</summary>
    /// <param name="left">The number of 128 bits.</param>
    /// <param name="right">The number of 64 bits.</param>
    /// <returns>The sum.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt128 operator +(UInt128 left, ulong right)
    {
        var low = left.Low + right;
        return new(left.High + (low < right ? 1UL : 0UL), low);
    }

    /// <summary>Takes one number from another, keeping the low 128 bits of what is left.</summary>
    /// <param name="left">The number taken from.</param>
    /// <param name="right">The number taken.</param>
    /// <returns>What is left.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt128 operator -(UInt128 left, UInt128 right) =>
        new(left.High - right.High - (left.Low < right.Low ? 1UL : 0UL), left.Low - right.Low);

    /// <summary>Multiplies a number of 128 bits by one of 64, keeping the low 128 bits of the product.</summary>
    /// <param name="left">The number of 128 bits.</param>
    /// <param name="right">The number of 64 bits.</param>
    /// <returns>The product.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt128 operator *(UInt128 left, ulong right)
    {
        var high = Math.BigMul(left.Low, right, out var low);
        return new(high + (left.High * right), low);
    }

    /// <summary>Tells whether one number is below another.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>Whether the first is the smaller.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(UInt128 left, UInt128 right) =>
        left.High < right.High || (left.High == right.High && left.Low < right.Low);

    /// <summary>Tells whether one number is above another.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>Whether the first is the larger.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(UInt128 left, UInt128 right) => right < left;

    /// <summary>Tells whether one number is no larger than another.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>Whether the first is the smaller or the same.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(UInt128 left, UInt128 right) => !(right < left);

    /// <summary>Tells whether one number is no smaller than another.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>Whether the first is the larger or the same.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(UInt128 left, UInt128 right) => !(left < right);

    /// <summary>Gives the high 128 bits of the product of two numbers, less what their low halves alone would add.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>The high half of the product, as the original works it out.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt128 MultiplyHigh(UInt128 left, UInt128 right)
    {
        var top = Math.BigMul(left.High, right.High, out var bottom);
        var first = Math.BigMul(left.High, right.Low, out _);
        var second = Math.BigMul(left.Low, right.High, out _);
        var low = bottom + first;
        top += low < bottom ? 1UL : 0UL;
        var sum = low + second;
        top += sum < low ? 1UL : 0UL;
        return new(top, sum);
    }

    /// <summary>Moves the bits up by a count below 64, those moved out at the top lost.</summary>
    /// <param name="count">How far, from 1 to 63.</param>
    /// <returns>The number moved.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UInt128 ShiftLeft(int count) => new((High << count) | (Low >> (64 - count)), Low << count);

    /// <summary>Moves the bits down by a count and gives the result as a number of 64 bits, what is above them left out.</summary>
    /// <param name="count">How far, from 1 to 127.</param>
    /// <returns>The 64 bits that begin at that place.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong ShiftRightToUInt64(int count) => count >= 64 ? High >> (count - 64) : (High << (64 - count)) | (Low >> count);
}
