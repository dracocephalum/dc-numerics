// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

namespace Dracocephalum.Numerics;

/// <summary>
/// The sink of a caller that reads no flag: what a function is given
/// where only its value is wanted, as a logger that writes nowhere is
/// given where nothing is logged. Raising does nothing, so a function
/// written for it has no trace of flags left in it.
/// </summary>
internal readonly struct NullFloatingPointStatusFlagSink : IFloatingPointStatusFlagSink
{
    /// <inheritdoc/>
    public void Raise(FloatingPointStatusFlags flags)
    {
    }
}
