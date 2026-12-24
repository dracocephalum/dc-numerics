namespace Dracocephalum.Numerics.Benchmarking.Shims.MatmulReferee;

/// <summary>
/// The referee of the suite <c>matmul</c>: a shim that gives each element
/// of a product correctly rounded, the sum worked out with nothing
/// rounded and rounded once to the case's type. It is timed against
/// nobody, and says so where it is asked for a time.
/// </summary>
internal static class RefereeShim
{
    /// <summary>Takes requests until it is told to quit or its input ends.</summary>
    /// <param name="input">Where the driver's lines come from.</param>
    /// <param name="output">Where the answers go.</param>
    /// <returns>Zero.</returns>
    public static int Run(TextReader input, TextWriter output) =>
        Shim.Run(input, output, ["lehmer"], static _ => throw new ShimException("the referee gives values and is timed against nobody"), Multiply, MeasureOneRounding);

    /// <summary>Gives a case's product, each element correctly rounded.</summary>
    /// <param name="asked">The case.</param>
    /// <returns>The elements, a column after another, each as a double.</returns>
    /// <exception cref="ShimException">The case is not one the referee has.</exception>
    internal static IReadOnlyList<double> Multiply(ShimCase asked) => Sum(asked, isOfSizes: false);

    /// <summary>Gives, for each element of a case's product, what one rounding may cost it: half a unit in the last place of the case's type, of the sum of the sizes of the element's products, which is worked out with nothing rounded.</summary>
    /// <param name="asked">The case.</param>
    /// <returns>For each element, a column after another, that much: the measure an error is counted in where it is counted in roundings.</returns>
    /// <exception cref="ShimException">The case is not one the referee has.</exception>
    internal static IReadOnlyList<double> MeasureOneRounding(ShimCase asked) => Sum(asked, isOfSizes: true);

    // Each element's sum of its products, or of their sizes with half a
    // unit of the type taken of it.
    private static double[] Sum(ShimCase asked, bool isOfSizes)
    {
        // Six sizes say how the matrices lie in their arrays, which changes
        // no value of them: the referee works on the values.
        if (asked.Parameters.Count is not (3 or 6))
        {
            throw new ShimException("the case is not of three sizes or of six");
        }

        if (asked.Kind is not ("uniform" or "wide" or "ties"))
        {
            throw new ShimException("the kind of data is not one this shim has");
        }

        if (asked.Type is not ("double" or "single"))
        {
            throw new ShimException("the type is not one this shim has");
        }

        var (rows, columns, shared) = ((int)asked.Parameters[0], (int)asked.Parameters[1], (int)asked.Parameters[2]);
        var isSingle = asked.Type == "single";
        var isWide = asked.Kind == "wide";
        var isOfTies = asked.Kind == "ties";

        // The data as every shim makes it: the first matrix a column
        // after another, then the second, each value rounded to the
        // case's type before anything is worked out of it.
        var generator = new LehmerGenerator(asked.Seed);
        var left = new double[(long)rows * shared];
        var right = new double[(long)shared * columns];
        for (var index = 0; index < left.Length; index++)
        {
            left[index] = isOfTies ? TieData.GetLeft(index % rows, index / rows, shared, isSingle) : isSingle ? (float)generator.Draw(isWide) : generator.Draw(isWide);
        }

        for (var index = 0; index < right.Length; index++)
        {
            right[index] = isOfTies ? TieData.GetRight(isSingle) : isSingle ? (float)generator.Draw(isWide) : generator.Draw(isWide);
        }

        var product = new double[(long)rows * columns];
        for (var column = 0; column < columns; column++)
        {
            for (var row = 0; row < rows; row++)
            {
                var sum = default(ExactSum);
                for (var step = 0; step < shared; step++)
                {
                    var ofLeft = left[row + ((long)step * rows)];
                    var ofRight = right[step + ((long)column * shared)];
                    sum.AddProduct(isOfSizes ? Math.Abs(ofLeft) : ofLeft, isOfSizes ? Math.Abs(ofRight) : ofRight);
                }

                // Half a unit of a type is a power of two, which scales a
                // double and rounds nothing.
                product[row + ((long)column * rows)] = isOfSizes
                    ? Math.ScaleB(sum.ToDouble(), isSingle ? -24 : -53)
                    : isSingle ? sum.ToSingle() : sum.ToDouble();
            }
        }

        return product;
    }
}
