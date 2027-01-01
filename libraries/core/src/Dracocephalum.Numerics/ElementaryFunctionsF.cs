// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using Dracocephalum.Numerics.Functions;

namespace Dracocephalum.Numerics;

/// <summary>
/// The elementary functions of mathematics of a number in single
/// precision, with the same result on every machine: today the
/// exponential. <see cref="ElementaryFunctions"/> has those of a number
/// in double precision.
/// </summary>
/// <remarks>
/// <para>
/// They are a class of their own, as the platform's <see cref="System.MathF"/>
/// is beside <see cref="System.Math"/>, so that the precision is said by
/// the class and never by the kind of number given. Were the two in one
/// class, a whole number given as such would be taken as a number of
/// single precision, and its result would have the digits of one.
/// </para>
/// <para>
/// The exponential is the routine of a C library in long and wide use
/// for single precision, ported as it stands, every step taken in single
/// precision.
/// </para>
/// </remarks>
public static partial class ElementaryFunctionsF
{
    /// <summary>Gives e raised to a number in single precision, every step taken in single precision.</summary>
    /// <param name="x">The number.</param>
    /// <returns>exp(x); infinity where it is too large to hold, nothing where it is too small, and not a number where <paramref name="x"/> is not one.</returns>
    public static float Exp(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ExponentialF.Exp(x, ref none);
    }

    /// <summary>Gives e raised to a number in single precision, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, with overflow or underflow where the result is too large or too small to hold, and invalid for a signaling value that is not a number.</param>
    /// <returns>exp(x), as <see cref="Exp(float)"/> gives it.</returns>
    internal static float Exp<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ExponentialF.Exp(x, ref flags);
}
