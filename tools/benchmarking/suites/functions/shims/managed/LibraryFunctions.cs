namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>The library's functions, as the tree has them.</summary>
internal readonly struct LibraryFunctions : IFunctions
{
    /// <inheritdoc/>
    public static void Sin(ReadOnlySpan<double> x, Span<double> sines)
    {
        for (var index = 0; index < x.Length; index++)
        {
            sines[index] = ElementaryFunctions.Sin(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void Cos(ReadOnlySpan<double> x, Span<double> cosines)
    {
        for (var index = 0; index < x.Length; index++)
        {
            cosines[index] = ElementaryFunctions.Cos(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void SinCos(ReadOnlySpan<double> x, Span<double> both)
    {
        for (var index = 0; index < x.Length; index++)
        {
            (both[2 * index], both[(2 * index) + 1]) = ElementaryFunctions.SinCos(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void Gamma(ReadOnlySpan<double> x, Span<double> gammas)
    {
        for (var index = 0; index < x.Length; index++)
        {
            gammas[index] = SpecialFunctions.Gamma(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void LogGamma(ReadOnlySpan<double> x, Span<double> logarithms)
    {
        for (var index = 0; index < x.Length; index++)
        {
            logarithms[index] = SpecialFunctions.LogGamma(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void Erf(ReadOnlySpan<double> x, Span<double> results)
    {
        for (var index = 0; index < x.Length; index++)
        {
            results[index] = SpecialFunctions.Erf(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void Erfc(ReadOnlySpan<double> x, Span<double> results)
    {
        for (var index = 0; index < x.Length; index++)
        {
            results[index] = SpecialFunctions.Erfc(x[index]);
        }
    }
}
