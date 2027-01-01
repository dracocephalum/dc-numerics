// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using System.Runtime.CompilerServices;

namespace Dracocephalum.Numerics;

/// <summary>
/// The special functions of mathematics that the platform's own
/// <see cref="System.Math"/> does not have, of one number each: the error
/// function, its complement and the gamma function.
/// </summary>
/// <remarks>
/// <para>
/// The gamma function is rounded correctly in both precisions: the
/// number its type can hold that is nearest the true value, for every
/// number.
/// </para>
/// <para>
/// The error function and its complement are each the routine of a C
/// library in long and wide use, ported as it stands, so that a result is
/// what a program built with that library gets. Of a number in single
/// precision each is that library's own routine for single precision,
/// every step taken in it. A caller that
/// wants the nearest single-precision value takes the function in double
/// precision and converts its result, which is nearer than the routine
/// for single precision is.
/// </para>
/// <para>
/// A result is the same on every machine: where a routine needs an
/// elementary function it takes that of <see cref="ElementaryFunctions"/>,
/// and nothing of the system's library.
/// </para>
/// </remarks>
public static partial class SpecialFunctions
{
    /// <summary>Gives the error function of a number: twice the integral of <c>exp(-t*t)</c> from nothing to the number, over the square root of pi.</summary>
    /// <param name="x">The number.</param>
    /// <returns>erf(x), between minus one and one, with an error below one unit in the last place; not a number where <paramref name="x"/> is not one.</returns>
    public static double Erf(double x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ErrorFunctionDouble.Erf(x, ref none);
    }

    /// <summary>Gives the error function of a number in single precision, every step taken in single precision.</summary>
    /// <param name="x">The number.</param>
    /// <returns>erf(x), between minus one and one; not a number where <paramref name="x"/> is not one.</returns>
    public static float Erf(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ErrorFunctionSingle.Erf(x, ref none);
    }

    /// <summary>Gives the complement of the error function of a number, one less erf, which keeps its digits where erf is near one.</summary>
    /// <param name="x">The number.</param>
    /// <returns>erfc(x), between nothing and two, with an error below one unit in the last place; not a number where <paramref name="x"/> is not one.</returns>
    public static double Erfc(double x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ErrorFunctionDouble.Erfc(x, ref none);
    }

    /// <summary>Gives the complement of the error function of a number in single precision, every step taken in single precision.</summary>
    /// <param name="x">The number.</param>
    /// <returns>erfc(x), between nothing and two; not a number where <paramref name="x"/> is not one.</returns>
    public static float Erfc(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ErrorFunctionSingle.Erfc(x, ref none);
    }

    /// <summary>Gives the gamma function of a number, rounded correctly: the product of the whole numbers below a whole number, and what joins those for every other.</summary>
    /// <param name="x">The number.</param>
    /// <returns>
    /// The number nearest gamma(x) that the type can hold. Infinity for a
    /// number from a little over 171, and of its sign for nothing; not a
    /// number for a whole number below nothing, for the infinity below
    /// nothing, and where <paramref name="x"/> is not one.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static double Gamma(double x)
    {
        // Compiled in full at its first call, as every function of one
        // number rounded correctly is: docs/rules/porting-a-function.md.
        var none = default(NullFloatingPointStatusFlagSink);
        return GammaDouble.Gamma(x, ref none);
    }

    /// <summary>Gives the gamma function of a number in single precision, rounded correctly.</summary>
    /// <param name="x">The number.</param>
    /// <returns>
    /// The number nearest gamma(x) that the type can hold. Infinity for a
    /// number from a little over 35, and of its sign for nothing; not a
    /// number for a whole number below nothing, for the infinity below
    /// nothing, and where <paramref name="x"/> is not one.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static float Gamma(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return GammaSingle.Gamma(x, ref none);
    }

    /// <inheritdoc cref="Gamma{TFlags}(double, ref TFlags)"/>
    internal static float Gamma<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => GammaSingle.Gamma(x, ref flags);

    /// <summary>Gives the gamma function of a number, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number whose gamma a double does not hold in full; overflow where it is past the largest number; underflow where it is too small to hold in full; division by nothing for nothing; and invalid for a whole number below nothing, for the infinity below nothing and for a signaling value that is not a number.</param>
    /// <returns>gamma(x), as <see cref="Gamma(double)"/> gives it.</returns>
    internal static double Gamma<TFlags>(double x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => GammaDouble.Gamma(x, ref flags);

    /// <summary>Gives the error function of a number, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for a signaling value that is not a number.</param>
    /// <returns>erf(x), as <see cref="Erf(double)"/> gives it.</returns>
    internal static double Erf<TFlags>(double x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunctionDouble.Erf(x, ref flags);

    /// <inheritdoc cref="Erf{TFlags}(double, ref TFlags)"/>
    internal static float Erf<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunctionSingle.Erf(x, ref flags);

    /// <summary>Gives the complement of the error function of a number, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for a signaling value that is not a number.</param>
    /// <returns>erfc(x), as <see cref="Erfc(double)"/> gives it.</returns>
    internal static double Erfc<TFlags>(double x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunctionDouble.Erfc(x, ref flags);

    /// <inheritdoc cref="Erfc{TFlags}(double, ref TFlags)"/>
    internal static float Erfc<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunctionSingle.Erfc(x, ref flags);
}
