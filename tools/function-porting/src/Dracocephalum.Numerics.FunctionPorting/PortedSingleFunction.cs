namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// A function of one number in single precision that the library has
/// ported from an original that rounds correctly: its names and the
/// library's own to call. There are few enough numbers of single
/// precision for such a port to be held on every one of them.
/// </summary>
/// <param name="Name">The function's name in the library.</param>
/// <param name="OriginalName">Its name in the original, which is its folder among those of single precision; its source and its C function are that name and an <c>f</c>.</param>
/// <param name="Evaluate">Works the library's function out.</param>
internal sealed record PortedSingleFunction(string Name, string OriginalName, Func<float, float> Evaluate, Func<float, float>? EvaluateSecond = null)
{
    /// <summary>Gets every function of single precision ported, in the order they were.</summary>
    internal static IReadOnlyList<PortedSingleFunction> All { get; } =
    [
        new("Gamma", "tgamma", x => SpecialFunctionsF.Gamma(x)),
        new("LogGamma", "lgamma", x => SpecialFunctionsF.LogGamma(x)),
        new("Erf", "erf", x => SpecialFunctionsF.Erf(x)),
        new("Erfc", "erfc", x => SpecialFunctionsF.Erfc(x)),
        new("Sin", "sin", x => ElementaryFunctionsF.Sin(x)),
        new("Cos", "cos", x => ElementaryFunctionsF.Cos(x)),
        new("SinCos", "sincos", x => ElementaryFunctionsF.SinCos(x).Sin, x => ElementaryFunctionsF.SinCos(x).Cos),
        new("Tan", "tan", x => ElementaryFunctionsF.Tan(x)),
        new("Exp", "exp", x => ElementaryFunctionsF.Exp(x)),
        new("Log", "log", x => ElementaryFunctionsF.Log(x)),
    ];
}
