using Dracocephalum.Numerics.Kernels;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// That the planner follows the kernel's options: the level to its order,
/// and the most bits of a vector to the routine.
/// </summary>
public class MatrixProductPlanningTests
{
    [Theory]
    [InlineData(nameof(ArithmeticAccuracy.Medium), "P128.k256.c8", nameof(MatrixProductRoutine.OrderedInPlace), nameof(MatrixProductRoutine.OrderedSmall))]
    [InlineData(nameof(ArithmeticAccuracy.High), "T16-64.k256.c8", nameof(MatrixProductRoutine.OrderedInPlace), nameof(MatrixProductRoutine.OrderedInPlace))]
    [InlineData(nameof(ArithmeticAccuracy.Higher), "C8.k256.c8", nameof(MatrixProductRoutine.OrderedInPlace), nameof(MatrixProductRoutine.OrderedInPlace))]
    [InlineData(nameof(ArithmeticAccuracy.Highest), "D2", nameof(MatrixProductRoutine.Dot2), nameof(MatrixProductRoutine.Dot2))]
    public void PlanMultiplyMatrices_WhenTheSettingsNameALevel_ShouldPlanItsOrder(string level, string code, string routine, string routineWithThirtyTwoRegisters)
    {
        // Arrange: a level above the first, whatever this process names.
        var settings = new KernelOptions(Enum.Parse<ArithmeticAccuracy>(level), int.MaxValue);

        // Act
        var plan = MatrixProduct.PlanMultiplyMatrices<double>(settings, 60, 50, 100);

        // Assert: the order is the level's on every processor; the
        // routine goes by the processor's registers too, where the order
        // is its parts in turn, and changes no bit.
        plan.Order.ShouldBe(SummationOrder.Parse(code));
        plan.Routine.ShouldBe(Enum.Parse<MatrixProductRoutine>(KernelVectors.HasThirtyTwoRegisters ? routineWithThirtyTwoRegisters : routine));
    }

    [Theory]
    [InlineData(true, nameof(MatrixProductRoutine.OrderedScalar))]
    [InlineData(false, nameof(MatrixProductRoutine.Scalar))]
    public void PlanMultiplyMatrices_WhenTheSettingsAllowNoVector_ShouldPlanTheScalarBackend(bool isFused, string routine)
    {
        // Arrange
        var settings = new KernelOptions(isFused ? ArithmeticAccuracy.Higher : ArithmeticAccuracy.Basic, 127);

        // Act
        var plan = MatrixProduct.PlanMultiplyMatrices<double>(settings, 400, 300, 400);

        // Assert
        plan.Routine.ShouldBe(Enum.Parse<MatrixProductRoutine>(routine));
        plan.Vectors.ShouldBe(MicroKernelShape.VectorKind.None);
        plan.WorkspaceBytes.ShouldBe(0);
    }

    [Theory]
    [InlineData(128)]
    [InlineData(256)]
    [InlineData(511)]
    public void PlanMultiplyMatrices_WhenTheSettingsCapAVectorsBits_ShouldPlanVectorsNoWider(int bits)
    {
        // Arrange
        var settings = new KernelOptions(ArithmeticAccuracy.Medium, bits);

        // Act
        var plan = MatrixProduct.PlanMultiplyMatrices<double>(settings, 400, 300, 400);

        // Assert: whichever the processor has, and none past the cap.
        if (KernelVectors.HasAny<double>(bits))
        {
            plan.Vectors.ShouldBe(KernelVectors.ChooseKind<double>(bits));
            ((int)plan.Vectors).ShouldBeLessThanOrEqualTo(bits);
        }
    }

    [Theory]
    [InlineData(6, 800, 800, false)]
    [InlineData(31, 704, 704, false)]
    [InlineData(32, 704, 704, true)]
    [InlineData(704, 8, 704, true)]
    [InlineData(400, 400, 400, true)]
    public void PlanMultiplyMatrices_OfALargeProductInNarrowerVectors_ShouldPackItOnlyFromThirtyTwoRows(long rows, long columns, long shared, bool isPacked)
    {
        // Arrange: vectors of 256 bits at the most, whatever the processor has.
        var settings = new KernelOptions(ArithmeticAccuracy.Medium, 256);
        if (!KernelVectors.HasAny<double>(256))
        {
            return;
        }

        // Act
        var plan = MatrixProduct.PlanMultiplyMatrices<double>(settings, rows, columns, shared);

        // Assert: a thin product of many products is read where it lies.
        plan.Routine.ShouldBe(isPacked ? MatrixProductRoutine.OrderedPacked : MatrixProductRoutine.OrderedInPlace);
    }

    [Theory]
    [InlineData(127, 704, 704, false)]
    [InlineData(128, 704, 704, true)]
    [InlineData(704, 63, 704, false)]
    [InlineData(704, 64, 704, true)]
    [InlineData(400, 400, 400, true)]
    public void PlanMultiplyMatrices_OfALargeProductInVectorsOf512Bits_ShouldPackItOnlyFrom128RowsAnd64Columns(long rows, long columns, long shared, bool isPacked)
    {
        // Arrange: where the processor has such vectors.
        var settings = new KernelOptions(ArithmeticAccuracy.Higher, int.MaxValue);
        if (KernelVectors.ChooseKind<double>(int.MaxValue) != MicroKernelShape.VectorKind.Bits512)
        {
            return;
        }

        // Act
        var plan = MatrixProduct.PlanMultiplyMatrices<double>(settings, rows, columns, shared);

        // Assert
        plan.Routine.ShouldBe(isPacked ? MatrixProductRoutine.OrderedPacked : MatrixProductRoutine.OrderedInPlace);
    }

    [Theory]
    [InlineData(nameof(ArithmeticAccuracy.Medium), 24, 300, 300)]
    [InlineData(nameof(ArithmeticAccuracy.Higher), 24, 300, 300)]
    [InlineData(nameof(ArithmeticAccuracy.High), 100, 240, 240)]
    [InlineData(nameof(ArithmeticAccuracy.Higher), 300, 40, 500)]
    public unsafe void MultiplyMatrices_OfAThinProductOfManyProducts_ShouldGiveTheScalarBackendsBits(string level, int rows, int columns, int shared)
    {
        // Arrange: a product past where packing begins, thin enough in
        // some vectors to be read where it lies; and the scalar backend,
        // which defines every order.
        var accuracy = Enum.Parse<ArithmeticAccuracy>(level);
        var planned = new Kernel(new KernelOptions(accuracy, int.MaxValue)).PlanMultiplyMatrices<double>(rows, columns, shared);
        var scalar = new Kernel(new KernelOptions(accuracy, 127)).PlanMultiplyMatrices<double>(rows, columns, shared);
        var random = new Random(20261224);
        var left = new double[rows * shared];
        var right = new double[shared * columns];
        for (var index = 0; index < left.Length; index++)
        {
            left[index] = (random.NextDouble() - 0.5) * Math.ScaleB(1.0, random.Next(-20, 21));
        }

        for (var index = 0; index < right.Length; index++)
        {
            right[index] = (random.NextDouble() - 0.5) * Math.ScaleB(1.0, random.Next(-20, 21));
        }

        var product = new double[rows * columns];
        var expected = new double[rows * columns];
        var workspace = new byte[Math.Max(planned.WorkspaceBytes, scalar.WorkspaceBytes) + 64];

        // Act
        fixed (double* l = left, r = right, p = product, e = expected)
        {
            fixed (byte* w = workspace)
            {
                var aligned = (byte*)(((nint)w + 63) & ~(nint)63);
                Kernel.MultiplyMatrices(planned, l, rows, r, shared, p, rows, columns, shared, aligned);
                Kernel.MultiplyMatrices(scalar, l, rows, r, shared, e, rows, columns, shared, aligned);
            }
        }

        // Assert
        ResultBits.AreSame<double>(product, expected).ShouldBeTrue();
    }
}
