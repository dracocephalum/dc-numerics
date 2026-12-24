using System.Runtime.InteropServices;
using Dracocephalum.Numerics.Kernels;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The kernel as it is entered: made of its options, which it refuses
/// where a kernel cannot keep them, and asked for plans and their products.
/// </summary>
public unsafe class KernelTests
{
    [Fact]
    public void Constructor_ShouldKeepWhatItIsMadeOf()
    {
        // Arrange
        var options = new KernelOptions(ArithmeticAccuracy.High, 256);

        // Act
        var kernel = new Kernel(options);

        // Assert
        kernel.Options.ShouldBe(options);
    }

    [Theory]
    [InlineData(99, 512, "The level of accuracy is none there is.")]
    [InlineData(1, 512, "The level of accuracy is none there is.")]
    [InlineData(-3, 512, "The level of accuracy is none there is.")]
    [InlineData(0, -1, "The most bits a vector may have is no fewer than none.")]
    public void Constructor_WhenTheOptionsAreWhatNoKernelCanKeep_ShouldRefuseThem(int accuracy, int most, string why)
    {
        // Act
        var exception = Should.Throw<ArgumentOutOfRangeException>(() => new Kernel(new KernelOptions((ArithmeticAccuracy)accuracy, most)));

        // Assert
        exception.ParamName.ShouldBe("options");
        exception.Message.ShouldStartWith(why);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(64)]
    [InlineData(int.MaxValue)]
    public void Constructor_WhenNoVectorIsAllowedOrEveryWidth_ShouldTakeIt(int most) =>
        new Kernel(new KernelOptions(ArithmeticAccuracy.Basic, most)).Options.MaxVectorBitWidth.ShouldBe(most);

    [Theory]
    [InlineData(false, nameof(ArithmeticAccuracy.Higher), 512, 7, 5, 300)]
    [InlineData(true, nameof(ArithmeticAccuracy.Medium), 512, 7, 5, 300)]
    [InlineData(true, nameof(ArithmeticAccuracy.Higher), 256, 40, 30, 50)]
    [InlineData(true, nameof(ArithmeticAccuracy.Highest), 128, 9, 9, 9)]
    [InlineData(true, nameof(ArithmeticAccuracy.Medium), 0, 6, 6, 6)]
    public void PlanMultiplyMatrices_ShouldPlanByItsOptions(bool isFused, string level, int most, long rows, long columns, long shared)
    {
        // Arrange
        var options = new KernelOptions(isFused ? Enum.Parse<ArithmeticAccuracy>(level) : ArithmeticAccuracy.Basic, most);

        // Act
        var plan = new Kernel(options).PlanMultiplyMatrices<double>(rows, columns, shared);

        // Assert
        plan.ShouldBe(MatrixProduct.PlanMultiplyMatrices<double>(options, rows, columns, shared));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(-1, 3)]
    public void MultiplyMatrices_ShouldGiveTheScalarBackendsBytesWhereverTheRowsLie(int leftRowStride, int rightRowStride)
    {
        // Arrange: each matrix in an array of more rows, so that its rows can lie apart and backwards.
        const int Rows = 9;
        const int Columns = 6;
        const int Shared = 40;
        var kernel = new Kernel(new KernelOptions(ArithmeticAccuracy.Higher, int.MaxValue));
        var plan = kernel.PlanMultiplyMatrices<double>(Rows, Columns, Shared);
        var leftHeight = ((Rows - 1) * Math.Abs(leftRowStride)) + 1;
        var rightHeight = ((Shared - 1) * Math.Abs(rightRowStride)) + 1;
        var random = new Random(11);
        var left = new double[leftHeight * Shared];
        var right = new double[rightHeight * Columns];
        for (var index = 0; index < left.Length; index++)
        {
            left[index] = random.NextDouble() - 0.5;
        }

        for (var index = 0; index < right.Length; index++)
        {
            right[index] = random.NextDouble() - 0.5;
        }

        var together = new double[Rows * Shared];
        var beside = new double[Shared * Columns];
        var product = new double[Rows * Columns];
        var expected = new double[Rows * Columns];
        var bytes = Kernel.GetWorkspaceBytes<double>(plan, leftRowStride, rightRowStride, Rows, Columns, Shared);
        var workspace = (byte*)NativeMemory.AlignedAlloc((nuint)Math.Max(64, bytes), 64);

        // Act
        fixed (double* l = left, r = right, p = product, t = together, b = beside, e = expected)
        {
            var firstOfLeft = leftRowStride < 0 ? l + ((Rows - 1) * -leftRowStride) : l;
            var firstOfRight = rightRowStride < 0 ? r + ((Shared - 1) * -rightRowStride) : r;
            if (leftRowStride == 1 && rightRowStride == 1)
            {
                Kernel.MultiplyMatrices(plan, firstOfLeft, leftHeight, firstOfRight, rightHeight, p, Rows, Columns, Shared, workspace);
            }
            else
            {
                Kernel.MultiplyMatrices(plan, firstOfLeft, leftRowStride, leftHeight, firstOfRight, rightRowStride, rightHeight, p, Rows, Columns, Shared, workspace);
            }

            for (var step = 0; step < Shared; step++)
            {
                for (var row = 0; row < Rows; row++)
                {
                    t[row + (step * Rows)] = firstOfLeft[(row * leftRowStride) + (step * leftHeight)];
                }
            }

            for (var column = 0; column < Columns; column++)
            {
                for (var step = 0; step < Shared; step++)
                {
                    b[step + (column * Shared)] = firstOfRight[(step * rightRowStride) + (column * rightHeight)];
                }
            }

            MatrixProduct.Scalar.MultiplyMatrices<double, FusedArithmetic<double>>(t, Rows, b, Shared, e, Rows, Columns, Shared, plan.Order);
        }

        NativeMemory.AlignedFree(workspace);

        // Assert
        MemoryMarshal.AsBytes(product.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(expected.AsSpan())).ShouldBeTrue();
    }

    [Theory]
    [InlineData(nameof(ArithmeticAccuracy.Basic), 16, 16)]
    [InlineData(nameof(ArithmeticAccuracy.Basic), 1792, 1792)]
    [InlineData(nameof(ArithmeticAccuracy.Medium), 16, 16)]
    [InlineData(nameof(ArithmeticAccuracy.Medium), 256, 129)]
    [InlineData(nameof(ArithmeticAccuracy.Medium), 1792, 135)]
    [InlineData(nameof(ArithmeticAccuracy.High), 16, 9)]
    [InlineData(nameof(ArithmeticAccuracy.High), 256, 22)]
    [InlineData(nameof(ArithmeticAccuracy.High), 1792, 28)]
    [InlineData(nameof(ArithmeticAccuracy.Higher), 16, 9)]
    [InlineData(nameof(ArithmeticAccuracy.Higher), 256, 13)]
    [InlineData(nameof(ArithmeticAccuracy.Higher), 1792, 19)]
    [InlineData(nameof(ArithmeticAccuracy.Highest), 16, 1)]
    [InlineData(nameof(ArithmeticAccuracy.Highest), 1792, 1)]
    public void GetLongestChain_OfAProductOfManyRowsAndColumns_ShouldBeTheLevelsChainForTheSumsLength(string level, long shared, long expected)
    {
        // Arrange: rows and columns enough that no sum is taken in lanes.
        var kernel = new Kernel(new KernelOptions(Enum.Parse<ArithmeticAccuracy>(level)));

        // Act
        var chain = kernel.GetLongestChain<double>(200, 200, shared);

        // Assert
        chain.ShouldBe(expected);
    }

    [Theory]
    [InlineData(nameof(ArithmeticAccuracy.Medium), 135)]
    [InlineData(nameof(ArithmeticAccuracy.High), 28)]
    [InlineData(nameof(ArithmeticAccuracy.Higher), 19)]
    [InlineData(nameof(ArithmeticAccuracy.Highest), 1)]
    public void GetLongestChain_OfAnyShapeAtAnyWidth_ShouldStayUnderTheLevelsCeiling(string level, long ceiling)
    {
        // Arrange
        long[] sizes = [1, 2, 3, 4, 7, 8, 16, 33, 128, 200];
        long[] lengths = [1, 2, 8, 24, 64, 128, 129, 256, 257, 1024, 1792, 1793, 5000, 100_000];
        long most = 0;

        // Act: the chain is the level's and the sizes', and no width of vector changes it.
        foreach (var width in (int[])[0, 128, 256, 512])
        {
            var kernel = new Kernel(new KernelOptions(Enum.Parse<ArithmeticAccuracy>(level), width));
            var unbounded = new Kernel(new KernelOptions(Enum.Parse<ArithmeticAccuracy>(level)));
            foreach (var rows in sizes)
            {
                foreach (var columns in sizes)
                {
                    foreach (var shared in lengths)
                    {
                        var chain = kernel.GetLongestChain<double>(rows, columns, shared);
                        chain.ShouldBe(unbounded.GetLongestChain<double>(rows, columns, shared), $"{rows} by {columns} by {shared} at {width} bits");
                        chain.ShouldBeGreaterThan(0);
                        most = Math.Max(most, chain);
                    }
                }
            }
        }

        // Assert: under the ceiling everywhere, and at it somewhere.
        most.ShouldBe(ceiling);
    }

    [Fact]
    public void GetLongestChain_OfSinglePrecisionAtTheHighestLevel_ShouldBeTheOneRoundingToSingle()
    {
        // Arrange
        var kernel = new Kernel(new KernelOptions(ArithmeticAccuracy.Highest));

        // Act
        var chain = kernel.GetLongestChain<float>(50, 50, 3000);

        // Assert
        chain.ShouldBe(1);
    }

    [Theory]
    [InlineData(5, 5, 0)]
    [InlineData(0, 5, 5)]
    [InlineData(5, 0, 5)]
    public void GetLongestChain_WhereThereIsNothingToSum_ShouldBeNone(long rows, long columns, long shared) =>
        new Kernel(new KernelOptions(ArithmeticAccuracy.Medium)).GetLongestChain<double>(rows, columns, shared).ShouldBe(0);

    [Fact]
    public void GetLongestChain_OfIntegers_ShouldBeNoneSinceTheirArithmeticIsExact() =>
        new Kernel(new KernelOptions(ArithmeticAccuracy.Basic)).GetLongestChain<long>(9, 9, 500).ShouldBe(0);
}
