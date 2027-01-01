#if CHECKED
using System.Globalization;
using Dracocephalum.Numerics.Functions;

namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// How often the sine and the cosine take their slow, exact way, drawn
/// over the size of a number and how far it is from the nearest multiple
/// of pi over two. A quick way whose bound on its error is a fixed size
/// cannot settle a small result, so such a routine takes the exact way
/// in the neighbourhood of every nought of its function; drawn, that is a
/// ridge along the multiples, and whatever else the drawing shows was
/// missed. Where every quick way does its part, the drawing is flat, at
/// about one in a thousand.
/// </summary>
internal static class ExactWayMap
{
    private const double QuarterTurn = 1.5707963267948966;

    // How far from a multiple, as powers of two; nothing is the double
    // nearest the multiple itself.
    private static readonly int[] Distances = [-2, -5, -8, -11, -14, -18, -24, -30, -36, -42, -48, 0];

    /// <summary>Draws the map, a line for each size of number.</summary>
    /// <param name="count">How many numbers each share is of.</param>
    /// <returns>The lines: the shares in parts of a hundred, by how far from a multiple across and by size down, and then of numbers of each size spread evenly.</returns>
    public static IReadOnlyList<string> Draw(int count)
    {
        var lines = new List<string>
        {
            "In a hundred sines and cosines, how many take the exact way: by the size of the number down, and across by how far it is from the nearest multiple of pi over two. A dot is where a double of that size cannot be that near.",
            "size     " + string.Concat(Distances.Select(distance => (distance == 0 ? "nearest" : "2^" + distance.ToString(CultureInfo.InvariantCulture)).PadLeft(9))),
        };

        for (var size = -4; size <= 44; size += 4)
        {
            var line = $"2^{size,-7}";
            foreach (var distance in Distances)
            {
                // A step of a double of this size is two to the size less
                // 52: it can be no nearer a chosen place than that.
                var isNearEnough = distance == 0 || (distance < size && distance >= size - 50);
                line += isNearEnough
                    ? (100 * GiveShare(count, (index, unit, other) => MakeNextToMultiple(size, distance, index, unit, other))).ToString("F1", CultureInfo.InvariantCulture).PadLeft(9)
                    : ".".PadLeft(9);
            }

            lines.Add(line);
        }

        lines.Add("And of numbers of each size spread evenly, whatever multiple they are next to:");
        foreach (var size in (int[])[-26, -16, -6, 0, 10, 20, 30, 31, 40, 100, 500, 1000])
        {
            var share = 100 * GiveShare(count, (index, unit, _) => Math.ScaleB(1.0 + unit, size) * ((index & 1) == 0 ? 1 : -1));
            lines.Add($"2^{size,-7}{share.ToString("F2", CultureInfo.InvariantCulture),9}");
        }

        return lines;
    }

    /// <summary>Gives the share of the sines and the cosines of some numbers that take the exact way.</summary>
    /// <param name="count">How many numbers.</param>
    /// <param name="make">Makes each number from its place and two numbers between nothing and one drawn for it.</param>
    /// <returns>The share, between nothing and one.</returns>
    public static double GiveShare(int count, Func<int, double, double, double> make)
    {
        var state = 7UL;
        var before = ExactWayCount.OnThisThread;
        for (var index = 0; index < count; index++)
        {
            var number = make(index, DrawUnit(ref state), DrawUnit(ref state));
            ElementaryFunctions.Sin(number);
            ElementaryFunctions.Cos(number);
        }

        return (ExactWayCount.OnThisThread - before) / (2.0 * count);
    }

    // A number of one size as far from a multiple as asked, either side.
    private static double MakeNextToMultiple(int size, int distance, int index, double unit, double other)
    {
        var multiple = Math.Max(1.0, Math.Round(Math.ScaleB(1.0 + unit, size) / QuarterTurn));
        var away = distance == 0 ? 0.0 : Math.ScaleB(1.0 + other, distance);
        return (multiple * QuarterTurn) + ((index & 1) == 0 ? away : -away);
    }

    private static double DrawUnit(ref ulong state) => (SpreadNumbers.Draw(ref state) >> 11) * (1.0 / (1UL << 53));
}
#endif
