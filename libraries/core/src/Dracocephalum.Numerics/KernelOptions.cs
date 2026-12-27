// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

namespace Dracocephalum.Numerics;

/// <summary>
/// What a kernel works by, settled once as the kernel is made and the same
/// for its life: whoever wants another makes another kernel. The planner
/// takes it with a routine's sizes, so that no routine of the kernel asks
/// the process anything.
/// </summary>
/// <param name="ArithmeticAccuracy">How carefully arithmetic is taken; <see cref="Dracocephalum.Numerics.ArithmeticAccuracy.Higher"/> where nobody says.</param>
/// <param name="MaxVectorBitWidth">The most bits a vector may have; the largest number there is, for every width the processor has, where nobody says.</param>
/// <remarks>
/// Where its parts come from is not the kernel's to know: whoever makes
/// a kernel says them, and the kernel reads no setting and no environment
/// variable. <c>docs/design/fused-arithmetic.md</c> has the levels, under
/// "Fused arithmetic has a level, and the order of a sum is a value",
/// and <c>docs/design/optimization.md</c> the widths of a vector, under
/// "The kernel's routines give the textbook's bits at their first level,
/// as fast as that allows".
/// </remarks>
public sealed record KernelOptions(ArithmeticAccuracy ArithmeticAccuracy = ArithmeticAccuracy.Higher, int MaxVectorBitWidth = int.MaxValue);
