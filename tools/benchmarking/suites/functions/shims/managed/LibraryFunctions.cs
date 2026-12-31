namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>The library's functions, as the tree has them.</summary>
internal readonly struct LibraryFunctions : IFunctions
{
    /// <inheritdoc/>
    public static double Sin(double x) => ElementaryFunctions.Sin(x);

    /// <inheritdoc/>
    public static double Cos(double x) => ElementaryFunctions.Cos(x);

    /// <inheritdoc/>
    public static (double Sin, double Cos) SinCos(double x) => ElementaryFunctions.SinCos(x);
}
