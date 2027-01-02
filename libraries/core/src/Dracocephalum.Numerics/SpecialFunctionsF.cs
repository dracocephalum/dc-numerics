// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using System.Runtime.CompilerServices;
using Dracocephalum.Numerics.Functions;

namespace Dracocephalum.Numerics;

/// <summary>
/// The special functions of mathematics of a number in single precision,
/// which the platform's own <see cref="System.MathF"/> does not have: the
/// error function, its complement and the gamma function.
/// <see cref="SpecialFunctions"/> has those of a number in double
/// precision.
/// </summary>
/// <remarks>
/// <para>
/// They are a class of their own, as the platform's <see cref="System.MathF"/>
/// is beside <see cref="System.Math"/>, so that the precision is said by
/// the class and never by the kind of number given. Were the two in one
/// class, the gamma function of 170 given as a whole number would be
/// that of single precision, which is past the largest number it holds.
/// </para>
/// <para>
/// The gamma function is rounded correctly: the number of single
/// precision nearest the true value, for every number. The error
/// function and its complement are each the routine of a C library in
/// long and wide use for single precision, ported as it stands, every
/// step taken in single precision. A caller that wants the nearest
/// single-precision value of those two takes the function in double
/// precision and converts its result, which is nearer than the routine
/// for single precision is.
/// </para>
/// </remarks>
public static partial class SpecialFunctionsF
{
    /// <summary>Gives the error function of a number in single precision, every step taken in single precision.</summary>
    /// <param name="x">The number.</param>
    /// <returns>erf(x), between minus one and one; not a number where <paramref name="x"/> is not one.</returns>
    public static float Erf(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ErrorFunctionF.Erf(x, ref none);
    }

    /// <summary>Gives the complement of the error function of a number in single precision, every step taken in single precision.</summary>
    /// <param name="x">The number.</param>
    /// <returns>erfc(x), between nothing and two; not a number where <paramref name="x"/> is not one.</returns>
    public static float Erfc(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return ErrorFunctionF.Erfc(x, ref none);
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
        // Compiled in full at its first call, as every function of one
        // number rounded correctly is: docs/rules/porting-a-function.md.
        var none = default(NullFloatingPointStatusFlagSink);
        return GammaFunctionF.Gamma(x, ref none);
    }

    /// <summary>Gives the logarithm of the size of the gamma function of a number in single precision, rounded correctly.</summary>
    /// <param name="x">The number.</param>
    /// <returns>
    /// The number nearest the logarithm of the size of gamma(x) that the
    /// type can hold. Infinity for nothing and for a whole number below
    /// it, where gamma has no number to give, and for a number so large
    /// that the logarithm is past the largest number; not a number where
    /// <paramref name="x"/> is not one.
    /// </returns>
    /// <remarks>Gamma is below nothing between some whole numbers below nothing, and its size alone has a logarithm: <see cref="LogGammaWithSign(float)"/> gives the sign too.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static float LogGamma(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        return LogGammaFunctionF.LogGamma(x, out _, ref none);
    }

    /// <summary>Gives the logarithm of the size of the gamma function of a number in single precision, rounded correctly, and the sign of gamma.</summary>
    /// <param name="x">The number.</param>
    /// <returns>What <see cref="LogGamma(float)"/> gives; and one where gamma(x) is above nothing, or one below nothing where it is below. The sign is one where <paramref name="x"/> is not a number or is a whole number below nothing, and that of <paramref name="x"/> where it is nothing.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static (float LogGamma, int Sign) LogGammaWithSign(float x)
    {
        var none = default(NullFloatingPointStatusFlagSink);
        var result = LogGammaFunctionF.LogGamma(x, out var sign, ref none);
        return (result, sign);
    }

    /// <summary>Gives the logarithm of the size of the gamma function of a number in single precision, rounded correctly, with the sign of gamma, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="sign">One where gamma is above nothing, and one below nothing where it is below.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but one and two, where the logarithm is nothing; overflow where it is past the largest number; division by nothing for nothing and for a whole number below it; and invalid for a signaling value that is not a number.</param>
    /// <returns>The logarithm, as <see cref="LogGamma(float)"/> gives it.</returns>
    internal static float LogGamma<TFlags>(float x, out int sign, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => LogGammaFunctionF.LogGamma(x, out sign, ref flags);

    /// <summary>Gives the error function of a number in single precision, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for a signaling value that is not a number.</param>
    /// <returns>erf(x), as <see cref="Erf(float)"/> gives it.</returns>
    internal static float Erf<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunctionF.Erf(x, ref flags);

    /// <summary>Gives the complement of the error function of a number in single precision, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number but nothing, underflow where the result is too small to hold in full, and invalid for a signaling value that is not a number.</param>
    /// <returns>erfc(x), as <see cref="Erfc(float)"/> gives it.</returns>
    internal static float Erfc<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => ErrorFunctionF.Erfc(x, ref flags);

    /// <summary>Gives the gamma function of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised: inexact for every number whose gamma the type does not hold in full; overflow where it is past the largest number; underflow where it is too small to hold in full; division by nothing for nothing; and invalid for a whole number below nothing, for the infinity below nothing and for a signaling value that is not a number.</param>
    /// <returns>gamma(x), as <see cref="Gamma(float)"/> gives it.</returns>
    internal static float Gamma<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink => GammaFunctionF.Gamma(x, ref flags);
}
