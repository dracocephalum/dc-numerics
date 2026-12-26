// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

namespace Dracocephalum.Numerics;

/// <summary>
/// Flags that are kept: each raised stays raised, as a processor's do,
/// until whoever holds them sets <see cref="Value"/> again.
/// </summary>
internal struct RaisedFloatingPointFlags : IFloatingPointFlagSink
{
    /// <summary>Gets or sets the flags raised so far.</summary>
    public FloatingPointFlags Value { get; set; }

    /// <inheritdoc/>
    public void Raise(FloatingPointFlags flags) => Value |= flags;
}
