using System.Numerics;
using System.Runtime.InteropServices;
using Dracocephalum.Numerics.Kernels;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// A small product whose rows are taken four vectors at a time, against
/// the scalar backend's bits: in each width of vector, whatever the
/// processor takes by itself, with rows that fill the four exactly, rows
/// left for the pairs, for one vector and for none, columns that leave
/// stand-ins, and sums of one part, of several and of several blocks.
/// </summary>
public unsafe class MatrixProductTallRowsTests
{
    // Rows of 8 fill four vectors of doubles at 128 bits, of 16 at 256
    // and of singles at 128, and so on to 64 for singles at 512.
    private static readonly (int Rows, int Columns, int Shared)[] Shapes =
    [
        (8, 4, 20), (9, 5, 20), (11, 3, 7), (16, 7, 130), (17, 1, 40), (19, 9, 33), (32, 4, 256), (33, 3, 200), (34, 8, 129),
        (38, 2, 64), (64, 6, 12), (65, 9, 64), (70, 5, 128), (127, 4, 3), (128, 3, 1),
    ];

    public static TheoryData<string, string> Ways
    {
        get
        {
            var ways = new TheoryData<string, string>();
            foreach (var vectors in (string[])[nameof(MicroKernelShape.VectorKind.Bits512), nameof(MicroKernelShape.VectorKind.Bits256), nameof(MicroKernelShape.VectorKind.Bits128)])
            {
                foreach (var code in (string[])["P128.k256", "P16.k256", "P5.k256", "P300.k512"])
                {
                    ways.Add(vectors, code);
                }
            }

            return ways;
        }
    }

    [Theory]
    [MemberData(nameof(Ways))]
    public void MultiplyOrderedSmall_WhenRowsAreTakenFourVectorsAtATime_ShouldGiveTheScalarBackendsBits(string vectors, string code)
    {
        // Arrange
        var kind = Enum.Parse<MicroKernelShape.VectorKind>(vectors);
        var order = SummationOrder.Parse(code);

        // Act & Assert
        foreach (var (rows, columns, shared) in Shapes)
        {
            AssertSameAsScalar<double, FusedArithmetic<double>>(rows, columns, shared, order, kind, 3);
            AssertSameAsScalar<float, FusedArithmetic<float>>(rows, columns, shared, order, kind, 0);
        }
    }

    [Theory]
    [InlineData(nameof(MicroKernelShape.VectorKind.Bits512))]
    [InlineData(nameof(MicroKernelShape.VectorKind.Bits256))]
    [InlineData(nameof(MicroKernelShape.VectorKind.Bits128))]
    public void MultiplyOrderedSmall_WhenRowsAreTakenFourVectorsAtATimeInStrictArithmetic_ShouldGiveTheScalarBackendsBits(string vectors)
    {
        // Arrange
        var kind = Enum.Parse<MicroKernelShape.VectorKind>(vectors);

        // Act & Assert: no order is the plain loop's, each sum from end to end.
        foreach (var (rows, columns, shared) in Shapes)
        {
            AssertSameAsScalar<double, StrictArithmetic<double>>(rows, columns, shared, default, kind, 1);
            AssertSameAsScalar<float, StrictArithmetic<float>>(rows, columns, shared, default, kind, 0);
            AssertSameAsScalar<long, StrictArithmetic<long>>(rows, columns, shared, default, kind, 2);
        }
    }

    [Theory]
    [InlineData(nameof(MicroKernelShape.VectorKind.Bits256), 32, 32, 300)]
    [InlineData(nameof(MicroKernelShape.VectorKind.Bits128), 32, 32, 300)]
    [InlineData(nameof(MicroKernelShape.VectorKind.Bits128), 17, 9, 600)]
    public void MultiplyOrderedSmall_WhenRowsAreTakenFourVectorsAtATimeOverSeveralBlocks_ShouldGiveTheScalarBackendsBits(string vectors, int rows, int columns, int shared)
    {
        // Arrange
        var kind = Enum.Parse<MicroKernelShape.VectorKind>(vectors);
        var order = SummationOrder.Parse("P128.k256");

        // Act & Assert
        AssertSameAsScalar<double, FusedArithmetic<double>>(rows, columns, shared, order, kind, 5);
        AssertSameAsScalar<float, FusedArithmetic<float>>(rows, columns, shared, order, kind, 0);
    }

    private static void AssertSameAsScalar<T, TArithmetic>(int rows, int columns, int shared, SummationOrder order, MicroKernelShape.VectorKind kind, int gap)
        where T : unmanaged, INumber<T>
        where TArithmetic : struct, IKernelArithmetic<T>
    {
        // A first matrix whose columns lie farther apart than its rows fill, where a gap is given.
        var stride = rows + gap;
        var left = MakeValues<T>(stride * shared, 21);
        var right = MakeValues<T>(shared * columns, 22);
        var product = new T[rows * columns];
        var expected = new T[rows * columns];

        // What is there before must not show: a later part adds to what an earlier one stored, and to nothing else.
        Array.Fill(product, T.CreateChecked(77));
        fixed (T* l = left, r = right, p = product, e = expected)
        {
            MatrixProduct.Simd.MultiplyOrderedSmall<T, TArithmetic>(l, stride, r, shared, p, rows, columns, shared, order, kind, usePairsOfRows: true, useFourVectorsOfRows: true);
            MatrixProduct.Scalar.MultiplyMatrices<T, TArithmetic>(l, stride, r, shared, e, rows, columns, shared, order);
        }

        MemoryMarshal.AsBytes(product.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(expected.AsSpan())).ShouldBeTrue($"{order} over {rows} by {columns} by {shared}, {kind}, {typeof(T).Name}");
    }

    private static T[] MakeValues<T>(int count, int seed)
        where T : unmanaged, INumber<T>
    {
        var random = new Random(seed);
        var values = new T[count];
        for (var index = 0; index < count; index++)
        {
            // Of many sizes, so that the order of the additions shows in the bits.
            values[index] = T.CreateChecked((random.NextDouble() - 0.5) * Math.ScaleB(1, random.Next(-8, 9)) * 64);
        }

        return values;
    }
}
