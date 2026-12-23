using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The levels of accuracy as a scale: their numbers are what a compiled
/// program holds, so each is pinned, and their order is what lets one
/// level be compared with another.
/// </summary>
public class ArithmeticAccuracyTests
{
    [Theory]
    [InlineData(ArithmeticAccuracy.Basic, 0)]
    [InlineData(ArithmeticAccuracy.Medium, 2)]
    [InlineData(ArithmeticAccuracy.High, 3)]
    [InlineData(ArithmeticAccuracy.Higher, 4)]
    [InlineData(ArithmeticAccuracy.Highest, 5)]
    public void Level_ShouldKeepTheNumberItWasGiven(ArithmeticAccuracy level, int expected)
    {
        // Act
        var number = (int)level;

        // Assert
        number.ShouldBe(expected);
    }

    [Fact]
    public void Levels_ShouldRiseInTheOrderTheyAreNamed()
    {
        // Arrange
        ArithmeticAccuracy[] named =
        [
            ArithmeticAccuracy.Basic,
            ArithmeticAccuracy.Medium,
            ArithmeticAccuracy.High,
            ArithmeticAccuracy.Higher,
            ArithmeticAccuracy.Highest,
        ];

        // Act
        var levels = Enum.GetValues<ArithmeticAccuracy>();

        // Assert
        levels.ShouldBe(named);
        levels.ShouldBeInOrder();
    }

    [Fact]
    public void Levels_ShouldLeaveOneNumberFreeBetweenTheFirstTwo()
    {
        // Act
        var isDefined = Enum.IsDefined((ArithmeticAccuracy)1);

        // Assert
        isDefined.ShouldBeFalse();
    }
}
