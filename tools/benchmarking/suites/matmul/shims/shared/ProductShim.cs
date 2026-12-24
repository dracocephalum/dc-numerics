using System.Numerics;
using System.Runtime.InteropServices;

namespace Dracocephalum.Numerics.Benchmarking.Shims.Matmul;

/// <summary>
/// What every shim of the suite <c>matmul</c> written in C# shares: the
/// data of a product, as the Fortran shim makes it of the same case, the
/// timing of it and the checksums. The lines, the generator and the clock
/// are the driver's, <see cref="Shim"/>; the product itself is a
/// contender's, <see cref="IProductContender"/>. A file of each such
/// shim's project, and of no project of its own.
/// </summary>
internal static unsafe class ProductShim
{
    /// <summary>Takes cases until it is told to quit or its input ends.</summary>
    /// <typeparam name="TContender">The contender's way of taking a product.</typeparam>
    /// <param name="input">Where the driver's lines come from.</param>
    /// <param name="output">Where the answers go.</param>
    /// <param name="contender">What takes the products.</param>
    /// <returns>Zero.</returns>
    public static int Run<TContender>(TextReader input, TextWriter output, TContender contender)
        where TContender : struct, IProductContender =>
        Shim.Run(
            input,
            output,
            ["lehmer"],
            asked => Take(ref contender, asked, Asked.Time).Result,
            asked => Take(ref contender, asked, Asked.Values).Values,
            asked => Take(ref contender, asked, Asked.Bounds).Values);

    // What is asked of a case: its time, the values of its result, or
    // what the contender promises of each of them.
    private enum Asked
    {
        Time,
        Values,
        Bounds,
    }

    private static (ShimResult Result, IReadOnlyList<double> Values) Take<TContender>(ref TContender contender, ShimCase asked, Asked what)
        where TContender : struct, IProductContender
    {
        if (asked.Parameters.Count is not (3 or 6))
        {
            throw new ShimException("the case is not of three sizes or of six");
        }

        // Six sizes are a product of sections: how far apart the rows of
        // each matrix lie in its array, backwards where below zero, and
        // how many rows more the first matrix's array has.
        var lie = asked.Parameters.Count == 6
            ? new Lie((int)asked.Parameters[3], (int)asked.Parameters[4], (int)asked.Parameters[5])
            : new Lie(1, 1, 0);
        if (lie.LeftStep == 0 || lie.RightStep == 0 || lie.LeftMore < 0)
        {
            throw new ShimException("rows lie some way apart, and an array has no fewer than its section");
        }

        if (asked.Kind is not ("uniform" or "wide" or "ties"))
        {
            throw new ShimException("the kind of data is not one this shim has");
        }

        var (rows, columns, shared) = ((int)asked.Parameters[0], (int)asked.Parameters[1], (int)asked.Parameters[2]);
        return asked.Type switch
        {
            "double" => Time<double, TContender>(ref contender, asked, rows, columns, shared, lie, what),
            "single" => Time<float, TContender>(ref contender, asked, rows, columns, shared, lie, what),
            _ => throw new ShimException("the type is not one this shim has"),
        };
    }

    // The product timed, or worked out once and its values given.
    private static (ShimResult Result, IReadOnlyList<double> Values) Time<T, TContender>(ref TContender contender, ShimCase asked, int rows, int columns, int shared, Lie lie, Asked what)
        where T : unmanaged, INumber<T>
        where TContender : struct, IProductContender
    {
        // The arrays the matrices are sections of, as the Fortran shim
        // makes them: a column of the first is its rows so far apart and
        // so many more, a column of the second its rows so far apart.
        long leftColumn = ((long)rows * Math.Abs(lie.LeftStep)) + lie.LeftMore;
        long rightColumn = (long)shared * Math.Abs(lie.RightStep);
        var left = (T*)NativeMemory.AlignedAlloc((nuint)(leftColumn * shared * sizeof(T)), 64);
        var right = (T*)NativeMemory.AlignedAlloc((nuint)(rightColumn * columns * sizeof(T)), 64);
        var product = (T*)NativeMemory.AlignedAlloc((nuint)((long)rows * columns * sizeof(T)), 64);
        try
        {
            // What is of no section holds a value no product of the data
            // comes near, so that anything that read it would show.
            if (!lie.IsWhole)
            {
                new Span<T>(left, checked((int)(leftColumn * shared))).Fill(T.CreateTruncating(1.0e30));
                new Span<T>(right, checked((int)(rightColumn * columns))).Fill(T.CreateTruncating(1.0e30));
            }

            // Where each section starts in its array: at its last row,
            // where it is read backwards.
            var firstOfLeft = left + (lie.LeftStep < 0 ? (long)(rows - 1) * -lie.LeftStep : 0);
            var firstOfRight = right + (lie.RightStep < 0 ? (long)(shared - 1) * -lie.RightStep : 0);

            // The first matrix a column after another, then the second,
            // each in the order of its section's rows, as the Fortran
            // shim fills them.
            var isWide = asked.Kind == "wide";
            var isOfTies = asked.Kind == "ties";
            var isSingle = typeof(T) == typeof(float);
            var generator = new LehmerGenerator(asked.Seed);
            var ofData = default(BitChecksum);
            for (long column = 0; column < shared; column++)
            {
                for (long row = 0; row < rows; row++)
                {
                    var at = firstOfLeft + (row * lie.LeftStep) + (column * leftColumn);
                    *at = T.CreateTruncating(isOfTies ? TieData.GetLeft(row, column, shared, isSingle) : generator.Draw(isWide));
                    ofData.Take(double.CreateTruncating(*at));
                }
            }

            for (long column = 0; column < columns; column++)
            {
                for (long row = 0; row < shared; row++)
                {
                    var at = firstOfRight + (row * lie.RightStep) + (column * rightColumn);
                    *at = T.CreateTruncating(isOfTies ? TieData.GetRight(isSingle) : generator.Draw(isWide));
                    ofData.Take(double.CreateTruncating(*at));
                }
            }

            if (what == Asked.Bounds)
            {
                return (default, Bound<T>(contender.GetLongestChain<T>(rows, columns, shared), firstOfLeft, lie.LeftStep, leftColumn, firstOfRight, lie.RightStep, rightColumn, rows, columns, shared));
            }

            // What the contender does once for the case, and a copy of it
            // for the timing to call: a structure, so nothing lies between.
            contender.Begin<T>(rows, columns, shared, lie.LeftStep, lie.RightStep);
            var taker = contender;

            if (what == Asked.Values)
            {
                taker.Multiply(firstOfLeft, lie.LeftStep, leftColumn, firstOfRight, lie.RightStep, rightColumn, product, rows, columns, shared);
                var values = new double[(long)rows * columns];
                for (var index = 0; index < values.Length; index++)
                {
                    values[index] = double.CreateTruncating(product[index]);
                }

                return (default, values);
            }

            var (nanoseconds, repetitions) = Shim.TimeFastestBatch(asked.MinimumNanoseconds, turns =>
            {
                for (long turn = 0; turn < turns; turn++)
                {
                    taker.Multiply(firstOfLeft, lie.LeftStep, leftColumn, firstOfRight, lie.RightStep, rightColumn, product, rows, columns, shared);
                }
            });

            var ofResult = default(BitChecksum);
            for (long index = 0; index < (long)rows * columns; index++)
            {
                ofResult.Take(double.CreateTruncating(product[index]));
            }

            return (new ShimResult(nanoseconds, repetitions, ofData.ToString(), ofResult.ToString()), []);
        }
        finally
        {
            NativeMemory.AlignedFree(left);
            NativeMemory.AlignedFree(right);
            NativeMemory.AlignedFree(product);
            contender.End();
        }
    }

    // What a chain promises of each element: so many half units of the
    // type, of the sum of the sizes of the element's products. The bound
    // of the textbooks holds to the first order, so what the second order
    // may add is allowed beside it: the chain's own, the squares that a
    // sum which keeps its rounding errors leaves, and for single
    // precision what a sum taken in double adds beneath its one rounding.
    private static double[] Bound<T>(long chain, T* left, int leftStep, long leftColumn, T* right, int rightStep, long rightColumn, int rows, int columns, int shared)
        where T : unmanaged, INumber<T>
    {
        var isSingle = typeof(T) == typeof(float);
        var halfUnit = isSingle ? Math.ScaleB(1.0, -24) : Math.ScaleB(1.0, -53);
        var ofChain = chain * halfUnit;
        var ofLength = (shared + 1) * halfUnit;
        var factor = (ofChain / (1 - ofChain)) + (4 * ofLength * ofLength) + (isSingle ? 256 * Math.ScaleB(1.0, -53) : 0);
        var bounds = new double[(long)rows * columns];
        for (long column = 0; column < columns; column++)
        {
            for (long row = 0; row < rows; row++)
            {
                // The sizes summed in double, which is exact enough for a
                // bound: a part in a thousand million is added for it.
                double sizes = 0;
                for (long step = 0; step < shared; step++)
                {
                    var ofLeft = double.CreateTruncating(left[(row * leftStep) + (step * leftColumn)]);
                    var ofRight = double.CreateTruncating(right[(step * rightStep) + (column * rightColumn)]);
                    sizes += Math.Abs(ofLeft * ofRight);
                }

                bounds[row + (column * rows)] = factor * sizes * (1 + 1e-9);
            }
        }

        return bounds;
    }

    // How the matrices of a case lie in the arrays they are sections of.
    private readonly record struct Lie(int LeftStep, int RightStep, int LeftMore)
    {
        public bool IsWhole => LeftStep == 1 && RightStep == 1 && LeftMore == 0;
    }
}
