using System.Runtime.Intrinsics;

namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>
/// The platform's functions of a vector, two numbers at a time: written
/// in the platform itself and not the system's, so the same bits on
/// every machine, and not rounded correctly. A number left over at the
/// end is taken with itself beside it.
/// </summary>
internal readonly struct SystemVectorFunctions : IFunctions
{
    /// <inheritdoc/>
    public static void Sin(ReadOnlySpan<double> x, Span<double> sines)
    {
        var index = 0;
        for (; index + 2 <= x.Length; index += 2)
        {
            Vector128.Sin(Vector128.Create(x.Slice(index, 2))).CopyTo(sines.Slice(index, 2));
        }

        if (index < x.Length)
        {
            sines[index] = Vector128.Sin(Vector128.Create(x[index])).ToScalar();
        }
    }

    /// <inheritdoc/>
    public static void Cos(ReadOnlySpan<double> x, Span<double> cosines)
    {
        var index = 0;
        for (; index + 2 <= x.Length; index += 2)
        {
            Vector128.Cos(Vector128.Create(x.Slice(index, 2))).CopyTo(cosines.Slice(index, 2));
        }

        if (index < x.Length)
        {
            cosines[index] = Vector128.Cos(Vector128.Create(x[index])).ToScalar();
        }
    }

    /// <inheritdoc/>
    public static void SinCos(ReadOnlySpan<double> x, Span<double> both)
    {
        var index = 0;
        for (; index + 2 <= x.Length; index += 2)
        {
            var (sines, cosines) = Vector128.SinCos(Vector128.Create(x.Slice(index, 2)));
            both[2 * index] = sines.GetElement(0);
            both[(2 * index) + 1] = cosines.GetElement(0);
            both[(2 * index) + 2] = sines.GetElement(1);
            both[(2 * index) + 3] = cosines.GetElement(1);
        }

        if (index < x.Length)
        {
            var (sine, cosine) = Vector128.SinCos(Vector128.Create(x[index]));
            (both[2 * index], both[(2 * index) + 1]) = (sine.ToScalar(), cosine.ToScalar());
        }
    }

    /// <inheritdoc/>
    public static void Gamma(ReadOnlySpan<double> x, Span<double> gammas) =>
        throw new ShimException("the platform has no gamma function of a vector");

    /// <inheritdoc/>
    public static void LogGamma(ReadOnlySpan<double> x, Span<double> logarithms) =>
        throw new ShimException("the platform has no gamma function of a vector");

    /// <inheritdoc/>
    public static void Erf(ReadOnlySpan<double> x, Span<double> results) =>
        throw new ShimException("the platform has no error function of a vector");

    /// <inheritdoc/>
    public static void Erfc(ReadOnlySpan<double> x, Span<double> results) =>
        throw new ShimException("the platform has no error function of a vector");
}
