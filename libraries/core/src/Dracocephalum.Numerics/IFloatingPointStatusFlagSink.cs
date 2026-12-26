// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

namespace Dracocephalum.Numerics;

/// <summary>
/// What a function tells the flags it raises. A function takes one as a
/// struct given by its type, so that the compiler writes the function
/// once for each kind: for one that ignores flags, the telling is
/// written out of the function altogether and costs nothing.
/// </summary>
internal interface IFloatingPointStatusFlagSink
{
    /// <summary>Notes that an operation raised flags.</summary>
    /// <param name="flags">The flags raised, one or several.</param>
    void Raise(FloatingPointStatusFlags flags);
}
