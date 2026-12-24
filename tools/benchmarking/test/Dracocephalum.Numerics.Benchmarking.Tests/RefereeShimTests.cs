using Dracocephalum.Numerics.Benchmarking.Shims.MatmulReferee;
using Shouldly;

namespace Dracocephalum.Numerics.Benchmarking.Tests;

/// <summary>
/// What the referee says one rounding may cost each element of a case:
/// half a unit of the case's type, of the sum of the sizes of the
/// element's products.
/// </summary>
public class RefereeShimTests
{
    [Theory]
    [InlineData("double", -53)]
    [InlineData("single", -24)]
    public void MeasureOneRounding_OfOneProduct_ShouldBeHalfAUnitOfItsSize(string type, int power)
    {
        // Arrange: one product, whose size is the size of the result. In
        // single precision the product of two singles is exact in a double.
        var @case = new ShimCase(type, "wide", "lehmer", 77, 0, [1, 1, 1]);
        var generator = new LehmerGenerator(77);
        var left = generator.Draw(isWide: true);
        var right = generator.Draw(isWide: true);
        var size = type == "single" ? Math.Abs((double)(float)left * (float)right) : Math.Abs(left * right);

        // Act
        var cost = RefereeShim.MeasureOneRounding(@case);

        // Assert: within a rounding of the product itself, which the double has and the referee has not.
        cost.ShouldHaveSingleItem().ShouldBe(Math.ScaleB(size, power), Math.ScaleB(size, power - 50));
    }

    [Fact]
    public void MeasureOneRounding_OfSumsThatCancel_ShouldBeOfTheSizesAndNotOfTheResults()
    {
        // Arrange
        var @case = new ShimCase("double", "wide", "lehmer", 9, 0, [3, 2, 40]);

        // Act
        var costs = RefereeShim.MeasureOneRounding(@case);
        var products = RefereeShim.Multiply(@case);

        // Assert: no less than half a unit of each result, and of sums over
        // forty powers of two more than that for some.
        costs.Count.ShouldBe(products.Count);
        for (var index = 0; index < costs.Count; index++)
        {
            costs[index].ShouldBeGreaterThanOrEqualTo(Math.ScaleB(Math.Abs(products[index]), -53) * (1 - 1e-12));
        }

        costs.Zip(products, (cost, product) => cost / Math.ScaleB(Math.Abs(product), -53)).Max().ShouldBeGreaterThan(1.5);
    }
}
