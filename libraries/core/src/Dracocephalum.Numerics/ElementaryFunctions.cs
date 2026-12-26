// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

namespace Dracocephalum.Numerics;

/// <summary>
/// The elementary functions of mathematics with the same result on every
/// machine: today the exponential. The platform's own
/// <see cref="System.Math"/> takes them from the system's library, so its
/// results may differ in the last place from one system to another.
/// </summary>
/// <remarks>
/// Each is the routine of a C library in long and wide use, ported as it
/// stands, so that a result is what a program built with that library
/// gets, to the bit. A function of a number in single precision is the
/// library's own routine for single precision. The functions of
/// <see cref="SpecialFunctions"/> are built on these and not on the
/// platform's.
/// </remarks>
public static partial class ElementaryFunctions
{
    /// <summary>Gives e raised to a number.</summary>
    /// <param name="x">The number.</param>
    /// <returns>exp(x), with an error below one unit in the last place; infinity where it is too large to hold, nothing where it is too small, and not a number where <paramref name="x"/> is not one.</returns>
    public static double Exp(double x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ExponentialDouble.Exp(x, ref none);
    }

    /// <summary>Gives e raised to a number in single precision, every step taken in single precision.</summary>
    /// <param name="x">The number.</param>
    /// <returns>exp(x); infinity where it is too large to hold, nothing where it is too small, and not a number where <paramref name="x"/> is not one.</returns>
    public static float Exp(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ExponentialSingle.Exp(x, ref none);
    }

    /// <summary>Gives e raised to a number, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, with overflow or underflow where the result is too large or too small to hold, and invalid for a signaling value that is not a number.</param>
    /// <returns>exp(x), as <see cref="Exp(double)"/> gives it.</returns>
    internal static double Exp<TFlags>(double x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ExponentialDouble.Exp(x, ref flags);

    /// <inheritdoc cref="Exp{TFlags}(double, ref TFlags)"/>
    internal static float Exp<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ExponentialSingle.Exp(x, ref flags);
}
