using Dracocephalum.Numerics.Benchmarking.Shims.MatmulReferee;
using Shouldly;

namespace Dracocephalum.Numerics.Benchmarking.Tests;

/// <summary>
/// The data made to lose all a sum can: what a row holds, and that a sum
/// taken a product after another loses every small product of it.
/// </summary>
public class TieDataTests
{
    [Fact]
    public void GetLeft_OfTheFirstRow_ShouldBeOneProductOfOneAndHalfUnitsAfterIt()
    {
        // Act: times the second matrix's element, the products of the row's sum.
        var products = Enumerable.Range(0, 5).Select(step => TieData.GetLeft(0, step, 5, isSingle: false) * TieData.GetRight(isSingle: false)).ToArray();

        // Assert
        products.ShouldBe([1.0, Math.ScaleB(1.0, -53), Math.ScaleB(1.0, -53), Math.ScaleB(1.0, -53), Math.ScaleB(1.0, -53)]);
    }

    [Fact]
    public void GetLeft_OfSinglePrecision_ShouldBeOfHalfAUnitOfASingleAndHeldExactly()
    {
        // Act
        var one = TieData.GetLeft(0, 0, 5, isSingle: true);
        var small = TieData.GetLeft(0, 1, 5, isSingle: true);
        var right = TieData.GetRight(isSingle: true);

        // Assert
        ((double)(float)one * (float)right).ShouldBe(1.0);
        ((double)(float)small * (float)right).ShouldBe(Math.ScaleB(1.0, -24));
    }

    [Theory]
    [InlineData(3, 4)]
    [InlineData(9, 32)]
    public void GetLeft_OfARowOfStepsApart_ShouldHoldNoughtBetweenTheSmallProducts(int row, int apart)
    {
        // Act
        var elements = Enumerable.Range(0, 100).Select(step => TieData.GetLeft(row, step, 100, isSingle: false)).ToArray();

        // Assert
        for (var step = 1; step < elements.Length; step++)
        {
            elements[step].ShouldBe(step % apart == 0 ? Math.ScaleB(1.0, -27) : 0);
        }
    }

    [Fact]
    public void GetLeft_OfARowOfTheSecondTurn_ShouldRunFromTheLastProductBackwards()
    {
        // Arrange: rows of the tenth to the twentieth are of the first backwards.
        var forwards = Enumerable.Range(0, 40).Select(step => TieData.GetLeft(2, step, 40, isSingle: false)).ToArray();

        // Act
        var backwards = Enumerable.Range(0, 40).Select(step => TieData.GetLeft(12, step, 40, isSingle: false)).ToArray();

        // Assert
        backwards.ShouldBe(forwards.Reverse());
    }

    [Fact]
    public void GetLeft_OfALaterTurn_ShouldHoldTheOneSomeStepsInAndNoughtBeforeIt()
    {
        // Act: the turn after the first two has the one a step in.
        var elements = Enumerable.Range(0, 4).Select(step => TieData.GetLeft(20, step, 4, isSingle: false)).ToArray();

        // Assert
        elements.ShouldBe([0, Math.ScaleB(1.0, 26), Math.ScaleB(1.0, -27), Math.ScaleB(1.0, -27)]);
    }

    [Fact]
    public void GetLeft_SummedAProductAfterAnother_ShouldLoseEverySmallProduct()
    {
        // Arrange
        const int Shared = 200;
        var sum = 0.0;

        // Act: as the loop of the language adds them.
        for (var step = 0; step < Shared; step++)
        {
            sum += TieData.GetLeft(0, step, Shared, isSingle: false) * TieData.GetRight(isSingle: false);
        }

        // Assert: one, where the sum is one and 199 half units more.
        sum.ShouldBe(1.0);
    }

    [Fact]
    public void Multiply_OfTies_ShouldGiveTheSumsNothingWasLostOf()
    {
        // Act: the first row has every product, the fourth one of every four.
        var product = RefereeShim.Multiply(new ShimCase("double", "ties", "lehmer", 1, 0, [4, 1, 201]));

        // Assert: one and 200 half units, and one and 50.
        product[0].ShouldBe(1.0 + Math.ScaleB(200.0, -53));
        product[3].ShouldBe(1.0 + Math.ScaleB(50.0, -53));
    }
}
