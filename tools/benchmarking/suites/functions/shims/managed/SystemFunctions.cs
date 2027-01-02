namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>The platform's functions, which are the system's own library's.</summary>
internal readonly struct SystemFunctions : IFunctions
{
    /// <inheritdoc/>
    public static void Sin(ReadOnlySpan<double> x, Span<double> sines)
    {
        for (var index = 0; index < x.Length; index++)
        {
            sines[index] = Math.Sin(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void Cos(ReadOnlySpan<double> x, Span<double> cosines)
    {
        for (var index = 0; index < x.Length; index++)
        {
            cosines[index] = Math.Cos(x[index]);
        }
    }

    /// <inheritdoc/>
    public static void SinCos(ReadOnlySpan<double> x, Span<double> both)
    {
        for (var index = 0; index < x.Length; index++)
        {
            (both[2 * index], both[(2 * index) + 1]) = Math.SinCos(x[index]);
        }
    }

    /// <inheritdoc/>
    /// <remarks>The platform has no gamma function, so this is the system's C library's, called as a program that wants one has to call it.</remarks>
    public static unsafe void Gamma(ReadOnlySpan<double> x, Span<double> gammas)
    {
        var gamma = SystemGamma.Function;
        for (var index = 0; index < x.Length; index++)
        {
            gammas[index] = gamma(x[index]);
        }
    }

    /// <inheritdoc/>
    /// <remarks>The system's C library's, as the gamma function is.</remarks>
    public static unsafe void LogGamma(ReadOnlySpan<double> x, Span<double> logarithms)
    {
        var logGamma = SystemGamma.LogFunction;
        for (var index = 0; index < x.Length; index++)
        {
            logarithms[index] = logGamma(x[index]);
        }
    }

    /// <inheritdoc/>
    /// <remarks>The system's C library's, as the gamma function is: the platform has no error function.</remarks>
    public static unsafe void Erf(ReadOnlySpan<double> x, Span<double> results)
    {
        var erf = SystemGamma.ErrorFunction;
        for (var index = 0; index < x.Length; index++)
        {
            results[index] = erf(x[index]);
        }
    }

    /// <inheritdoc/>
    /// <remarks>The system's C library's too.</remarks>
    public static unsafe void Erfc(ReadOnlySpan<double> x, Span<double> results)
    {
        var erfc = SystemGamma.ComplementOfErrorFunction;
        for (var index = 0; index < x.Length; index++)
        {
            results[index] = erfc(x[index]);
        }
    }
}
