using System.Numerics;
using System.Runtime.CompilerServices;
using Fortrania.Runtime;

namespace Dracocephalum.Numerics.Benchmarking.Shims.Matmul;

/// <summary>
/// The kernel as translated Fortran calls it: through a context of the
/// Fortran runtime, which keeps the plan of the last shape asked for and
/// takes the workspace from its own heap. What is timed is that call, so
/// that it shows what such a caller adds to the kernel's own time.
/// </summary>
/// <param name="context">The context, made for the level the contender is of.</param>
/// <param name="kernel">A kernel of the same level, which says what that level promises: the context's own is not a caller's to ask.</param>
internal readonly unsafe struct FortraniaProductContender(FortranContext context, Kernel kernel) : IProductContender
{
    /// <inheritdoc/>
    public void Begin<T>(int rows, int columns, int shared, int leftStep, int rightStep)
        where T : unmanaged, INumber<T>
    {
        // Nothing: a context plans as it is first asked, inside what is timed.
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Multiply<T>(T* left, int leftStep, long leftColumn, T* right, int rightStep, long rightColumn, T* product, int rows, int columns, int shared)
        where T : unmanaged, INumber<T>
    {
        // Whole arrays by the call that takes them, and sections by the
        // one that takes how their rows lie, as translated code asks.
        if (leftStep == 1 && rightStep == 1)
        {
            context.MultiplyMatrices(left, leftColumn, right, rightColumn, product, rows, columns, shared);
        }
        else
        {
            context.MultiplyMatrices(left, leftStep, leftColumn, right, rightStep, rightColumn, product, rows, columns, shared);
        }
    }

    /// <inheritdoc/>
    public long GetLongestChain<T>(int rows, int columns, int shared)
        where T : unmanaged, INumber<T> =>
        kernel.GetLongestChain<T>(rows, columns, shared);

    /// <inheritdoc/>
    public void End()
    {
        // Nothing: the context keeps what it took, as it does for a program.
    }
}
