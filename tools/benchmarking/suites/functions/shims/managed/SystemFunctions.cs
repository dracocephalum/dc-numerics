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
}
