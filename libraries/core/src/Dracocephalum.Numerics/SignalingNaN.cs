// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using System;

namespace Dracocephalum.Numerics;

/// <summary>
/// Tells a signaling value that is not a number from a quiet one. An
/// operation on a signaling one raises the invalid flag and gives a quiet
/// one; an operation on a quiet one raises nothing. The two differ in the
/// highest bit of the fraction, which is set in a quiet one.
/// </summary>
internal static class SignalingNaN
{
    /// <summary>Says whether a number is a signaling value that is not a number.</summary>
    /// <param name="value">The number.</param>
    public static bool Is(double value) =>
        double.IsNaN(value) && (BitConverter.DoubleToInt64Bits(value) & 0x0008000000000000L) == 0;

    /// <inheritdoc cref="Is(double)"/>
    public static bool Is(float value) =>
        float.IsNaN(value) && (BitConverter.SingleToInt32Bits(value) & 0x00400000) == 0;
}
