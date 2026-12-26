// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

using System;

namespace Dracocephalum.Numerics;

/// <summary>
/// What is asked of a number in double precision that the platform's own
/// <see cref="double"/> does not answer, written as the platform's own
/// questions are: <c>double.IsSignalingNaN(x)</c> beside
/// <c>double.IsNaN(x)</c>.
/// </summary>
internal static class DoubleExtensions
{
    extension(double)
    {
        /// <summary>
        /// Says whether a number is a signaling value that is not a number.
        /// An operation on a signaling one raises the invalid flag and gives
        /// a quiet one; an operation on a quiet one raises nothing. The two
        /// differ in the highest bit of the fraction, which is set in a
        /// quiet one.
        /// </summary>
        /// <param name="value">The number.</param>
        public static bool IsSignalingNaN(double value) =>
            double.IsNaN(value) && (BitConverter.DoubleToInt64Bits(value) & 0x0008000000000000L) == 0;
    }
}
