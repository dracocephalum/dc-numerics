// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using System.Runtime.CompilerServices;
using Dracocephalum.Numerics.Functions;

namespace Dracocephalum.Numerics;

/// <summary>
/// The elementary functions of mathematics of a number in single
/// precision, each rounded correctly and so with the same result on
/// every machine. <see cref="ElementaryFunctions"/> has those of a
/// number in double precision.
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
/// Each is worked out in double precision and rounded once, as the
/// routine it is ported from does, and is held to that routine on every
/// number of single precision there is.
/// </para>
/// </remarks>
public static partial class ElementaryFunctionsF
{
    /// <summary>Gives the sine of a number in single precision, rounded correctly.</summary>
    /// <param name="x">The number, an angle in radians.</param>
    /// <returns>The number nearest sin(x) that the type can hold; not a number where <paramref name="x"/> is an infinity or is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static float Sin(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return TrigonometricF.Sin(x, ref none);
    }

    /// <summary>Gives the cosine of a number in single precision, rounded correctly.</summary>
    /// <param name="x">The number, an angle in radians.</param>
    /// <returns>The number nearest cos(x) that the type can hold; not a number where <paramref name="x"/> is an infinity or is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static float Cos(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return TrigonometricF.Cos(x, ref none);
    }

    /// <summary>Gives e raised to a number in single precision, rounded correctly.</summary>
    /// <param name="x">The number.</param>
    /// <returns>The number nearest exp(x) that the type can hold; infinity where it is too large to hold, nothing where it is too small, and not a number where <paramref name="x"/> is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static float Exp(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ExponentialF.Exp(x, ref none);
    }

    /// <summary>Gives the natural logarithm of a number in single precision, rounded correctly.</summary>
    /// <param name="x">The number.</param>
    /// <returns>The number nearest log(x) that the type can hold; the infinity below nothing where <paramref name="x"/> is nothing, and not a number where it is below nothing or is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static float Log(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return LogarithmF.Log(x, ref none);
    }

    /// <summary>Gives the sine and the cosine of a number in single precision at once, each rounded correctly, for less than the two apart.</summary>
    /// <param name="x">The number, an angle in radians.</param>
    /// <returns>What <see cref="Sin(float)"/> and <see cref="Cos(float)"/> give of it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static (float Sin, float Cos) SinCos(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return TrigonometricF.SinCos(x, ref none);
    }

    /// <summary>Gives the tangent of a number in single precision, rounded correctly.</summary>
    /// <param name="x">The number, an angle in radians.</param>
    /// <returns>The number nearest tan(x) that the type can hold; not a number where <paramref name="x"/> is an infinity or is not one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static float Tan(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return TrigonometricF.Tan(x, ref none);
    }

    /// <summary>Gives the sine and the cosine of a number in single precision at once, and tells the flags raised.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag either raises.</param>
    /// <returns>The two, as <see cref="SinCos(float)"/> gives them.</returns>
    internal static (float Sin, float Cos) SinCos<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => TrigonometricF.SinCos(x, ref flags);

    /// <summary>Gives the tangent of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for an infinity and for a signaling value that is not a number.</param>
    /// <returns>tan(x), as <see cref="Tan(float)"/> gives it.</returns>
    internal static float Tan<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => TrigonometricF.Tan(x, ref flags);

    /// <summary>Gives the sine of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for an infinity and for a signaling value that is not a number.</param>
    /// <returns>sin(x), as <see cref="Sin(float)"/> gives it.</returns>
    internal static float Sin<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => TrigonometricF.Sin(x, ref flags);

    /// <summary>Gives the cosine of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number, an angle in radians.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, and invalid for an infinity and for a signaling value that is not a number.</param>
    /// <returns>cos(x), as <see cref="Cos(float)"/> gives it.</returns>
    internal static float Cos<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => TrigonometricF.Cos(x, ref flags);

    /// <summary>Gives the natural logarithm of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number above nothing but one, division by nothing for nothing, and invalid for a number below nothing and for a signaling value that is not a number.</param>
    /// <returns>log(x), as <see cref="Log(float)"/> gives it.</returns>
    internal static float Log<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => LogarithmF.Log(x, ref flags);

    /// <summary>Gives e raised to a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, with overflow or underflow where the result is too large or too small to hold, and invalid for a signaling value that is not a number.</param>
    /// <returns>exp(x), as <see cref="Exp(float)"/> gives it.</returns>
    internal static float Exp<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ExponentialF.Exp(x, ref flags);
}
