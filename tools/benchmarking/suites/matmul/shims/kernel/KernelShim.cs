namespace Dracocephalum.Numerics.Benchmarking.Shims.Matmul;

/// <summary>
/// The shim of the suite <c>matmul</c> for the library's kernel, called
/// as a caller that holds a plan calls it. The data of a product, its
/// timing and the checksums are <see cref="ProductShim"/>'s; what is
/// here is the level.
/// </summary>
/// <remarks>
/// The level is the contender's, which the suite's file names on the
/// command line.
/// </remarks>
internal static class KernelShim
{
    /// <summary>Takes cases until it is told to quit or its input ends.</summary>
    /// <param name="input">Where the driver's lines come from.</param>
    /// <param name="output">Where the answers go.</param>
    /// <param name="accuracy">The level the kernel is to work by.</param>
    /// <returns>Zero.</returns>
    public static int Run(TextReader input, TextWriter output, ArithmeticAccuracy accuracy) =>
        ProductShim.Run(input, output, new KernelProductContender(new Kernel(new KernelOptions(accuracy))));
}
