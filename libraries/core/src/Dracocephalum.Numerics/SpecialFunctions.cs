// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using System.Runtime.CompilerServices;
using Dracocephalum.Numerics.Functions;

namespace Dracocephalum.Numerics;

/// <summary>
/// The special functions of mathematics of a number in double precision,
/// which the platform's own <see cref="System.Math"/> does not have: the
/// error function, its complement, the gamma function and its logarithm.
/// <see cref="SpecialFunctionsF"/> has those of a number in single
/// precision.
/// </summary>
/// <remarks>
/// <para>
/// The gamma function and its logarithm are rounded correctly: the
/// number the type can hold that is nearest the true value, for every
/// number.
/// </para>
/// <para>
/// The error function and its complement are each the routine of a C
/// library in long and wide use, ported as it stands, so that a result is
/// what a program built with that library gets.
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
        return ErrorFunction.Erf(x, ref none);
    }

    /// <summary>Gives the complement of the error function of a number, one less erf, which keeps its digits where erf is near one.</summary>
    /// <param name="x">The number.</param>
    /// <returns>erfc(x), between nothing and two, with an error below one unit in the last place; not a number where <paramref name="x"/> is not one.</returns>
    public static double Erfc(double x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ErrorFunction.Erfc(x, ref none);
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
        return GammaFunction.Gamma(x, ref none);
    }

    /// <summary>Gives the logarithm of the size of the gamma function of a number, rounded correctly.</summary>
    /// <param name="x">The number.</param>
    /// <returns>
    /// The number nearest the logarithm of the size of gamma(x) that the
    /// type can hold. Infinity for nothing and for a whole number below
    /// it, where gamma has no number to give, and for a number so large
    /// that the logarithm is past the largest number; not a number where
    /// <paramref name="x"/> is not one.
    /// </returns>
    /// <remarks>Gamma is below nothing between some whole numbers below nothing, and its size alone has a logarithm: <see cref="LogGammaWithSign(double)"/> gives the sign too.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static double LogGamma(double x)
    {
        // Compiled in full at its first call, as every function of one
        // number rounded correctly is: docs/rules/porting-a-function.md.
        var none = default(NullFloatingPointStatusFlagSink);
        return LogGammaFunction.LogGamma(x, out _, ref none);
    }

    /// <summary>Gives the logarithm of the size of the gamma function of a number, rounded correctly, and the sign of gamma.</summary>
    /// <param name="x">The number.</param>
    /// <returns>What <see cref="LogGamma(double)"/> gives; and one where gamma(x) is above nothing, or one below nothing where it is below. The sign is one where <paramref name="x"/> is not a number or is a whole number below nothing, and that of <paramref name="x"/> where it is nothing.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static (double LogGamma, int Sign) LogGammaWithSign(double x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        var result = LogGammaFunction.LogGamma(x, out var sign, ref none);
        return (result, sign);
    }

    /// <summary>Gives the logarithm of the size of the gamma function of a number, rounded correctly, with the sign of gamma, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="sign">One where gamma is above nothing, and one below nothing where it is below.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but one and two, where the logarithm is nothing; overflow where it is past the largest number; division by nothing for nothing and for a whole number below it; and invalid for a signaling value that is not a number.</param>
    /// <returns>The logarithm, as <see cref="LogGamma(double)"/> gives it.</returns>
    internal static double LogGamma<TFlags>(double x, out int sign, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => LogGammaFunction.LogGamma(x, out sign, ref flags);

    /// <summary>Gives the gamma function of a number, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number whose gamma a double does not hold in full; overflow where it is past the largest number; underflow where it is too small to hold in full; division by nothing for nothing; and invalid for a whole number below nothing, for the infinity below nothing and for a signaling value that is not a number.</param>
    /// <returns>gamma(x), as <see cref="Gamma(double)"/> gives it.</returns>
    internal static double Gamma<TFlags>(double x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => GammaFunction.Gamma(x, ref flags);

    /// <summary>Gives the error function of a number, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for a signaling value that is not a number.</param>
    /// <returns>erf(x), as <see cref="Erf(double)"/> gives it.</returns>
    internal static double Erf<TFlags>(double x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunction.Erf(x, ref flags);

    /// <summary>Gives the complement of the error function of a number, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for a signaling value that is not a number.</param>
    /// <returns>erfc(x), as <see cref="Erfc(double)"/> gives it.</returns>
    internal static double Erfc<TFlags>(double x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunction.Erfc(x, ref flags);
}
