namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>
/// The gamma function and its logarithm of Math.NET Numerics, a library
/// in wide use on the platform: what a program there has of the two
/// without this library. They are approximations, not rounded correctly.
/// It has no sine of its own, a program taking the platform's.
/// </summary>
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
}
