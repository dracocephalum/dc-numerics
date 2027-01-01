// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

#if CHECKED
using System;
using System.Runtime.CompilerServices;

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// How many times the functions rounded correctly have taken their slow,
/// exact way on this thread. A function's quick ways are to settle nearly
/// every number, and the exact way what is left, about one in a thousand;
/// a change that sent a kind of number to the exact way would still give
/// the right bits and take several times as long, which no test of the
/// bits shows. This is what shows it: the tests of each function hold
/// the count to a share of the numbers, and the porting tool draws how
/// the share lies over the sizes of a number.
/// </summary>
/// <remarks>
/// <para>
/// It is a count for each thread, so that two that run side by side do
/// not count into each other, and it is added to only where the exact way
/// begins, where one more step is nothing beside the hundred it takes.
/// </para>
/// <para>
/// It is in a checked build alone: a build told <c>-p:Checked=false</c>
/// has neither this class nor a call of it.
/// </para>
/// </remarks>
internal static class ExactWayCount
{
    [ThreadStatic]
    private static long count;

    /// <summary>Gets how many times the exact way has been taken on this thread since the thread began.</summary>
    public static long OnThisThread => count;

    /// <summary>Counts one more.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Add() => count++;
}
#endif
