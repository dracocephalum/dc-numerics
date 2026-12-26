// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

namespace Dracocephalum.Numerics;

/// <summary>
/// The flags of a caller that reads none: what a function is given where
/// only its value is wanted. Raising does nothing, so a function written
/// for it has no trace of flags left in it.
/// </summary>
internal readonly struct NoFloatingPointFlags : IFloatingPointFlagSink
{
    /// <inheritdoc/>
    public void Raise(FloatingPointFlags flags)
    {
    }
}
