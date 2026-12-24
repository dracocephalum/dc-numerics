using System.Numerics;
using System.Runtime.InteropServices;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// Holds a routine's results to another's as the library promises them:
/// the same to the bit, but for the sign of a value that is no number,
/// which a processor chooses and the library does not.
/// </summary>
internal static class ResultBits
{
    /// <summary>Says whether two runs of results are the same to the bit, a value that is no number matching one that differs from it by its sign alone.</summary>
    /// <typeparam name="T">The type of a result.</typeparam>
    /// <param name="actual">The results held.</param>
    /// <param name="expected">What they are held to.</param>
    /// <returns><see langword="true"/> where they are the same.</returns>
    public static bool AreSame<T>(ReadOnlySpan<T> actual, ReadOnlySpan<T> expected)
        where T : unmanaged, INumber<T>
    {
        if (actual.Length != expected.Length)
        {
            return false;
        }

        // Nearly always every byte is the same, and nothing more is asked.
        if (MemoryMarshal.AsBytes(actual).SequenceEqual(MemoryMarshal.AsBytes(expected)))
        {
            return true;
        }

        for (var index = 0; index < actual.Length; index++)
        {
            if (!IsSame(actual[index], expected[index]))
            {
                return false;
            }
        }

        return true;
    }

    // One result: every bit, or, of two that are no numbers, every bit
    // but the sign, which the absolute value clears and nothing else.
    private static bool IsSame<T>(T actual, T expected)
        where T : unmanaged, INumber<T>
    {
        if (HasSameBytes(actual, expected))
        {
            return true;
        }

        return T.IsNaN(actual) && T.IsNaN(expected) && HasSameBytes(T.Abs(actual), T.Abs(expected));
    }

    private static bool HasSameBytes<T>(T left, T right)
        where T : unmanaged =>
        MemoryMarshal.AsBytes(new ReadOnlySpan<T>(in left)).SequenceEqual(MemoryMarshal.AsBytes(new ReadOnlySpan<T>(in right)));
}
