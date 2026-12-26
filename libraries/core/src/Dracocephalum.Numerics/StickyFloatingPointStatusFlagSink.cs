// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

namespace Dracocephalum.Numerics;

/// <summary>
/// The sink that keeps the flags it is told, as a processor's status
/// flags are kept: sticky, each one raised staying raised until whoever
/// holds the sink sets <see cref="Value"/> again.
/// </summary>
internal struct StickyFloatingPointStatusFlagSink : IFloatingPointStatusFlagSink
{
    /// <summary>Gets or sets the flags raised so far.</summary>
    public FloatingPointStatusFlags Value { get; set; }

    /// <inheritdoc/>
    public void Raise(FloatingPointStatusFlags flags) => Value |= flags;
}
