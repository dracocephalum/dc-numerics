// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using System;

namespace Dracocephalum.Numerics;

/// <summary>
/// The status flags of IEEE 754 arithmetic, one for each of its five
/// exceptions: what a processor notes of an operation whose result is not
/// what the operation asks for in exact arithmetic. A flag once raised
/// stays raised until it is cleared, whatever is worked out after.
/// </summary>
/// <remarks>
/// The platform gives no way to read the processor's own flags, so a
/// function of this library says what it raises to whoever asks, through
/// an <see cref="IFloatingPointStatusFlagSink"/>. It is not public yet: nothing
/// outside the library reads a flag.
/// </remarks>
[Flags]
internal enum FloatingPointStatusFlags
{
    /// <summary>Nothing was raised.</summary>
    None = 0,

    /// <summary>An operation with no result that makes sense, as of a signaling value that is not a number.</summary>
    Invalid = 1,

    /// <summary>An exact infinity from finite numbers, as a number over nothing.</summary>
    DivideByZero = 2,

    /// <summary>A result too large to hold.</summary>
    Overflow = 4,

    /// <summary>A result that is not exact and too small to hold in full.</summary>
    Underflow = 8,

    /// <summary>A result that is not the exact one.</summary>
    Inexact = 16,
}
