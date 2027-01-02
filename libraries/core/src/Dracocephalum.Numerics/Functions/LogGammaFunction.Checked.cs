// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

#if CHECKED
namespace Dracocephalum.Numerics.Functions;

/// <content>The part of a checked build.</content>
internal static partial class LogGammaFunction
{
    static partial void CountExactWay() => ExactWayCount.Add();
}
#endif
