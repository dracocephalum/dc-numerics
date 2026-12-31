namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>
/// The functions of one number as one contender gives them. A contender
/// is a type and never an object, so that a call in the loop that is
/// timed is the call a program makes, with nothing between.
/// </summary>
internal interface IFunctions
{
    /// <summary>Gives the sine of a number.</summary>
    /// <param name="x">The number, an angle in radians.</param>
    /// <returns>The sine.</returns>
    static abstract double Sin(double x);

    /// <summary>Gives the cosine of a number.</summary>
    /// <param name="x">The number, an angle in radians.</param>
    /// <returns>The cosine.</returns>
    static abstract double Cos(double x);

    /// <summary>Gives the sine and the cosine of a number at once.</summary>
    /// <param name="x">The number, an angle in radians.</param>
    /// <returns>The sine and the cosine.</returns>
    static abstract (double Sin, double Cos) SinCos(double x);
}
