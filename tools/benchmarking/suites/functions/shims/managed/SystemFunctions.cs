namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>The platform's functions, which are the system's own library's.</summary>
internal readonly struct SystemFunctions : IFunctions
{
    /// <inheritdoc/>
    public static double Sin(double x) => Math.Sin(x);

    /// <inheritdoc/>
    public static double Cos(double x) => Math.Cos(x);

    /// <inheritdoc/>
    public static (double Sin, double Cos) SinCos(double x) => Math.SinCos(x);
}
