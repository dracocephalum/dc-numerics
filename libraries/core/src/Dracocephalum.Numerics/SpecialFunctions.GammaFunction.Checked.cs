// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

#if CHECKED
namespace Dracocephalum.Numerics;

/// <content>
/// What the gamma function in double precision does in a checked build
/// alone: count each taking of its exact way.
/// </content>
public static partial class SpecialFunctions
{
    /// <content>The part of a checked build.</content>
    internal static partial class GammaFunction
    {
        static partial void CountExactWay() => ExactWayCount.Add();
    }
}
#endif
