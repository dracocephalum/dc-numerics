// SPDX-License-Identifier: Apache-2.0
// Part of Dracocephalum.Numerics: kernels of numerical work over many elements at once.

#nullable enable

#if CHECKED
namespace Dracocephalum.Numerics;

/// <content>
/// What the sine and the cosine in double precision do in a checked build
/// alone: count each taking of their exact way.
/// </content>
public static partial class ElementaryFunctions
{
    /// <content>The part of a checked build.</content>
    internal static partial class TrigonometricDouble
    {
        static partial void CountExactWay() => ExactWayCount.Add();
    }
}
#endif
