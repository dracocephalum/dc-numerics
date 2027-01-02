using System.Runtime.InteropServices;

namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>
/// The gamma function of the system's C library and its logarithm,
/// which the platform has no functions for: found once in whichever
/// library the system keeps its functions of one number in, and called
/// with nothing between.
/// </summary>
internal static unsafe class SystemGamma
{
    /// <summary>Gets the function.</summary>
    /// <exception cref="ShimException">No library of the system's that is known here has one.</exception>
    internal static delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double> Function { get; } = Find("tgamma");

    /// <summary>Gets the logarithm of the gamma function.</summary>
    /// <exception cref="ShimException">No library of the system's that is known here has one.</exception>
    internal static delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double> LogFunction { get; } = Find("lgamma");

    /// <summary>Gets the error function, which the platform has none of either and the same library has.</summary>
    /// <exception cref="ShimException">No library of the system's that is known here has one.</exception>
    internal static delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double> ErrorFunction { get; } = Find("erf");

    /// <summary>Gets the complement of the error function.</summary>
    /// <exception cref="ShimException">No library of the system's that is known here has one.</exception>
    internal static delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double> ComplementOfErrorFunction { get; } = Find("erfc");

    // The library is the C runtime's on Windows, the mathematics
    // library on Linux and FreeBSD, and the system's one library on
    // macOS.
    private static delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double> Find(string name)
    {
        foreach (var library in (string[])["ucrtbase", "libm.so.6", "libm.so.5", "libSystem.B.dylib", "libm"])
        {
            if (NativeLibrary.TryLoad(library, out var handle) && NativeLibrary.TryGetExport(handle, name, out var address))
            {
                return (delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double>)address;
            }
        }

        throw new ShimException($"the system's C library has no {name} where this shim looks for one");
    }
}
