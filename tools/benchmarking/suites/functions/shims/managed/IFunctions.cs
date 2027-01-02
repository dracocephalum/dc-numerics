namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>
/// The functions of one number as one contender gives them, each of many
/// numbers: the loop over the numbers is the contender's, so that one
/// that takes several numbers at a time takes them so. A contender is a
/// type and never an object, so that a call in the loop that is timed is
/// the call a program makes, with nothing between.
/// </summary>
internal interface IFunctions
{
    /// <summary>Gives the sine of each number.</summary>
    /// <param name="x">The numbers, angles in radians.</param>
    /// <param name="sines">Is given the sine of each, in order.</param>
    static abstract void Sin(ReadOnlySpan<double> x, Span<double> sines);

    /// <summary>Gives the cosine of each number.</summary>
    /// <param name="x">The numbers, angles in radians.</param>
    /// <param name="cosines">Is given the cosine of each, in order.</param>
    static abstract void Cos(ReadOnlySpan<double> x, Span<double> cosines);

    /// <summary>Gives the sine and the cosine of each number, worked out at once.</summary>
    /// <param name="x">The numbers, angles in radians.</param>
    /// <param name="both">Is given the sine of each and then its cosine, in order: twice as many as the numbers.</param>
    static abstract void SinCos(ReadOnlySpan<double> x, Span<double> both);

    /// <summary>Gives the gamma function of each number.</summary>
    /// <param name="x">The numbers.</param>
    /// <param name="gammas">Is given the gamma of each, in order.</param>
    /// <exception cref="ShimException">The contender has no gamma function.</exception>
    static abstract void Gamma(ReadOnlySpan<double> x, Span<double> gammas);

    /// <summary>Gives the logarithm of the size of the gamma function of each number.</summary>
    /// <param name="x">The numbers.</param>
    /// <param name="logarithms">Is given the logarithm of each, in order.</param>
    /// <exception cref="ShimException">The contender has no such function.</exception>
    static abstract void LogGamma(ReadOnlySpan<double> x, Span<double> logarithms);

    /// <summary>Gives the error function of each number.</summary>
    /// <param name="x">The numbers.</param>
    /// <param name="results">Is given the error function of each, in order.</param>
    /// <exception cref="ShimException">The contender has no such function.</exception>
    static abstract void Erf(ReadOnlySpan<double> x, Span<double> results);

    /// <summary>Gives the complement of the error function of each number.</summary>
    /// <param name="x">The numbers.</param>
    /// <param name="results">Is given the complement of each, in order.</param>
    /// <exception cref="ShimException">The contender has no such function.</exception>
    static abstract void Erfc(ReadOnlySpan<double> x, Span<double> results);
}
