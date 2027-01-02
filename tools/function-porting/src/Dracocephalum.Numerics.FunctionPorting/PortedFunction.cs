namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// A function the library has ported from an original that rounds
/// correctly: its names, how many numbers it takes and gives, and the
/// library's own to call.
/// </summary>
/// <param name="Name">The function's name in the library.</param>
/// <param name="OriginalName">Its name in the original, which is its folder there and, after <c>cr_</c>, its C function.</param>
/// <param name="InputCount">How many numbers it takes.</param>
/// <param name="OutputCount">How many numbers it gives.</param>
/// <param name="Evaluate">Works the library's function out.</param>
internal sealed record PortedFunction(string Name, string OriginalName, int InputCount, int OutputCount, PortedFunction.Evaluation Evaluate)
{
    /// <summary>Works a function out.</summary>
    /// <param name="inputs">The numbers it takes.</param>
    /// <param name="outputs">Is given the numbers it gives.</param>
    internal delegate void Evaluation(ReadOnlySpan<double> inputs, Span<double> outputs);

    /// <summary>Gets every function ported, in the order they were.</summary>
    internal static IReadOnlyList<PortedFunction> All { get; } =
    [
        new("Sin", "sin", 1, 1, (inputs, outputs) => outputs[0] = ElementaryFunctions.Sin(inputs[0])),
        new("Cos", "cos", 1, 1, (inputs, outputs) => outputs[0] = ElementaryFunctions.Cos(inputs[0])),
        new("SinCos", "sincos", 1, 2, (inputs, outputs) => (outputs[0], outputs[1]) = ElementaryFunctions.SinCos(inputs[0])),
        new("Gamma", "tgamma", 1, 1, (inputs, outputs) => outputs[0] = SpecialFunctions.Gamma(inputs[0])),
        new("LogGamma", "lgamma", 1, 1, (inputs, outputs) => outputs[0] = SpecialFunctions.LogGamma(inputs[0])),
        new("Erf", "erf", 1, 1, (inputs, outputs) => outputs[0] = SpecialFunctions.Erf(inputs[0])),
        new("Erfc", "erfc", 1, 1, (inputs, outputs) => outputs[0] = SpecialFunctions.Erfc(inputs[0])),
    ];
}
