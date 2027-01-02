namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>
/// The gamma function and its logarithm of Math.NET Numerics, a library
/// in wide use on the platform: what a program there has of the two
/// without this library. They are approximations, not rounded correctly.
/// It has no sine of its own, a program taking the platform's.
/// </summary>
/// <remarks>
/// Its logarithm is of gamma itself and not of gamma's size, so it gives
/// no number where gamma is below nothing, which is between every other
/// two whole numbers below nothing. Its time for numbers below nothing is
/// then of less work than the others', and is not to be read beside
/// theirs.
/// </remarks>
internal readonly struct MathNetFunctions : IFunctions
{
    /// <inheritdoc/>
    public static void Sin(ReadOnlySpan<double> x, Span<double> sines) =>
        throw new ShimException("this library has no sine of its own");

    /// <inheritdoc/>
    public static void Cos(ReadOnlySpan<double> x, Span<double> cosines) =>
        throw new ShimException("this library has no sine of its own");

    /// <inheritdoc/>
    public static void SinCos(ReadOnlySpan<double> x, Span<double> both) =>
        throw new ShimException("this library has no sine of its own");

    /// <inheritdoc/>
    public static void Gamma(ReadOnlySpan<double> x, Span<double> gammas)
    {
        for (var index = 0; index < x.Length; index++)
        {
            gammas[index] = MathNet.Numerics.SpecialFunctions.Gamma(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void LogGamma(ReadOnlySpan<double> x, Span<double> logarithms)
    {
        for (var index = 0; index < x.Length; index++)
        {
            logarithms[index] = MathNet.Numerics.SpecialFunctions.GammaLn(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void Erf(ReadOnlySpan<double> x, Span<double> results)
    {
        for (var index = 0; index < x.Length; index++)
        {
            results[index] = MathNet.Numerics.SpecialFunctions.Erf(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void Erfc(ReadOnlySpan<double> x, Span<double> results)
    {
        for (var index = 0; index < x.Length; index++)
        {
            results[index] = MathNet.Numerics.SpecialFunctions.Erfc(x[index]);
        }
    }
}
