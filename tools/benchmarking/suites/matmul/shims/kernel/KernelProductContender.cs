using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dracocephalum.Numerics.Kernels;

namespace Dracocephalum.Numerics.Benchmarking.Shims.Matmul;

/// <summary>
/// The kernel as a caller that holds a plan calls it: a case is planned
/// once and its workspace taken once, before it is timed, and what is
/// timed is the product, as a caller that keeps its plan pays for it.
/// </summary>
/// <param name="kernel">The kernel, made for the level the contender is of.</param>
internal unsafe struct KernelProductContender(Kernel kernel) : IProductContender
{
    private MatrixProductPlan _plan;
    private byte* _workspace;

    /// <inheritdoc/>
    public void Begin<T>(int rows, int columns, int shared, int leftStep, int rightStep)
        where T : unmanaged, INumber<T>
    {
        _plan = kernel.PlanMultiplyMatrices<T>(rows, columns, shared);
        var bytes = leftStep == 1 && rightStep == 1
            ? _plan.WorkspaceBytes
            : Kernel.GetWorkspaceBytes<T>(_plan, leftStep, rightStep, rows, columns, shared);
        _workspace = bytes > 0 ? (byte*)NativeMemory.AlignedAlloc((nuint)bytes, 64) : null;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Multiply<T>(T* left, int leftStep, long leftColumn, T* right, int rightStep, long rightColumn, T* product, int rows, int columns, int shared)
        where T : unmanaged, INumber<T>
    {
        // Matrices whose rows lie together by the call that takes them,
        // and sections by the one that takes how their rows lie.
        if (leftStep == 1 && rightStep == 1)
        {
            Kernel.MultiplyMatrices(_plan, left, leftColumn, right, rightColumn, product, rows, columns, shared, _workspace);
        }
        else
        {
            Kernel.MultiplyMatrices(_plan, left, leftStep, leftColumn, right, rightStep, rightColumn, product, rows, columns, shared, _workspace);
        }
    }

    /// <inheritdoc/>
    public readonly long GetLongestChain<T>(int rows, int columns, int shared)
        where T : unmanaged, INumber<T> =>
        kernel.GetLongestChain<T>(rows, columns, shared);

    /// <inheritdoc/>
    public void End()
    {
        NativeMemory.AlignedFree(_workspace);
        _workspace = null;
    }
}
