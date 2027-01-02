#if CHECKED
using Dracocephalum.Numerics.Functions;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// How often the sine, the cosine, the gamma function, its logarithm,
/// the error function and its complement take their slow, exact way, by
/// the kind of number: seldom, of every kind but those named here as
/// the original's own. A change that sent a kind to the exact way would
/// give the same bits and pass every other test, and take several times
/// as long.
/// </summary>
public class ExactWayCountTests
{
    private const double QuarterTurn = 1.5707963267948966;
    private const int Count = 20_000;

    [Theory]
    [InlineData("spread evenly between -10 and 10")]
    [InlineData("small, of sizes spread evenly")]
    [InlineData("next to a multiple of a quarter turn")]
    [InlineData("the doubles nearest whole quarter turns")]
    [InlineData("of two to the 31st and over, of sizes spread evenly")]
    [InlineData("the doubles nearest whole quarter turns of two to the 31st and over")]
    public void SinAndCos_WhenGivenNumbersOfAKind_ShouldSeldomTakeTheExactWay(string kind)
    {
        // Arrange
        var inputs = Make(kind);
        var before = ExactWayCount.OnThisThread;

        // Act: the count is this thread's own, so nothing run beside this
        // counts into it.
        foreach (var input in inputs)
        {
            ElementaryFunctions.Sin(input);
            ElementaryFunctions.Cos(input);
            ElementaryFunctions.SinCos(input);
        }

        var taken = ExactWayCount.OnThisThread - before;

        // Assert: under one in a hundred of the four results each number
        // is asked for. A kind left to the exact way takes it for one in
        // two of them.
        taken.ShouldBeLessThan(4 * Count / 100);
    }

    [Theory]
    [InlineData("below a quarter in size")]
    [InlineData("small, of sizes spread evenly")]
    [InlineData("between minus three and four")]
    [InlineData("between four and eleven and a half")]
    [InlineData("between eleven and a half and 171")]
    [InlineData("between minus 170 and minus three")]
    [InlineData("between minus 184 and minus 170")]
    [InlineData("next to a whole number")]
    [InlineData("half way between two whole numbers")]
    public void Gamma_WhenGivenNumbersOfAKind_ShouldSeldomTakeTheExactWay(string kind)
    {
        // Arrange
        var inputs = MakeForGamma(kind);
        var before = ExactWayCount.OnThisThread;

        // Act
        foreach (var input in inputs)
        {
            SpecialFunctions.Gamma(input);
        }

        var taken = ExactWayCount.OnThisThread - before;

        // Assert: under one in a hundred.
        taken.ShouldBeLessThan(Count / 100);
    }

    [Theory]
    [InlineData("below a half in size")]
    [InlineData("small, of sizes spread evenly")]
    [InlineData("between a half and eight")]
    [InlineData("between eight and a thousand")]
    [InlineData("large, of sizes spread evenly")]
    [InlineData("between minus a half and minus ten")]
    [InlineData("between minus ten and minus a thousand")]
    [InlineData("next to a whole number below nothing")]
    public void LogGamma_WhenGivenNumbersOfAKind_ShouldSeldomTakeTheExactWay(string kind)
    {
        // Arrange
        var inputs = MakeForLogGamma(kind);
        var before = ExactWayCount.OnThisThread;

        // Act
        foreach (var input in inputs)
        {
            SpecialFunctions.LogGamma(input);
        }

        var taken = ExactWayCount.OnThisThread - before;

        // Assert: under one in a hundred.
        taken.ShouldBeLessThan(Count / 100);
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(2.0)]
    public void LogGamma_WhenTheNumberIsNextToANoughtOfTheFunction_ShouldSeldomTakeTheExactWay(double nought)
    {
        // Arrange: numbers away from one, or from two, by from an eighth
        // down to two to the minus 50th. The original's bound on its
        // error there has a part that is no share of the result, so
        // within two to the minus 27th of the nought its quick way
        // settles nothing, and half of these numbers went the slow way.
        // The library's bound within two to the minus 12th is a share of
        // the result alone.
        var state = 17UL;
        var before = ExactWayCount.OnThisThread;

        // Act
        for (var index = 0; index < Count; index++)
        {
            var away = Math.ScaleB(1 + Draw(ref state), -3 - (index % 48));
            SpecialFunctions.LogGamma(nought + ((index & 1) == 0 ? away : -away));
        }

        var taken = ExactWayCount.OnThisThread - before;

        // Assert: under one in a hundred, as of any other kind.
        taken.ShouldBeLessThan(Count / 100);
    }

    [Theory]
    [InlineData(-2.4570247382208006)]
    [InlineData(-2.7476826467274127)]
    [InlineData(-3.955294284858598)]
    [InlineData(-5.998607480080875)]
    public void LogGamma_WhenTheNumberIsNextToANoughtBelowNothing_ShouldSeldomWorkItOutInThreeDoubles(double nought)
    {
        // Arrange: numbers away from a nought of the function below
        // nothing by from two to the minus 8th down to two to the minus
        // 47th. The quick way settles none of the nearer ones, and the
        // original worked each out in three doubles before it took the
        // series about the nought; the library takes the series at once,
        // which is not counted.
        var state = 37UL;
        var before = ExactWayCount.OnThisThread;

        // Act
        for (var index = 0; index < Count; index++)
        {
            var away = Math.ScaleB(1 + Draw(ref state), -8 - (index % 40));
            SpecialFunctions.LogGamma(nought + ((index & 1) == 0 ? away : -away));
        }

        var taken = ExactWayCount.OnThisThread - before;

        // Assert: under one in a hundred.
        taken.ShouldBeLessThan(Count / 100);
    }

    [Fact]
    public void Add_WhenTheExactWayIsTaken_ShouldCountItOnThisThreadAlone()
    {
        // Arrange: of numbers spread evenly a few in a thousand are so
        // near half way between two doubles that no quick way settles
        // them, and the count is of those.
        var inputs = Make("spread evenly between -10 and 10");
        var before = ExactWayCount.OnThisThread;
        long elsewhere = -1;

        // Act
        foreach (var input in inputs)
        {
            ElementaryFunctions.Sin(input);
        }

        var other = new Thread(() => elsewhere = ExactWayCount.OnThisThread);
        other.Start();
        other.Join();

        // Assert
        (ExactWayCount.OnThisThread - before).ShouldBeInRange(1, Count / 100);
        elsewhere.ShouldBe(0);
    }

    // Numbers of one kind, made from whole numbers drawn one after another.
    private static double[] Make(string kind)
    {
        var state = 11UL;
        var inputs = new double[Count];
        for (var index = 0; index < Count; index++)
        {
            var (unit, other) = (Draw(ref state), Draw(ref state));
            var sign = (index & 1) == 0 ? 1 : -1;
            inputs[index] = kind switch
            {
                "spread evenly between -10 and 10" => (unit * 20) - 10,
                "small, of sizes spread evenly" => sign * Math.ScaleB(1 + unit, -27 + (index % 22)),
                "next to a multiple of a quarter turn" => (Math.Round(other * 100_000) * QuarterTurn) + (sign * Math.ScaleB(1 + unit, -8 - (index % 40))),
                "the doubles nearest whole quarter turns" => sign * Math.Round(unit * 1_000_000) * QuarterTurn,
                "of two to the 31st and over, of sizes spread evenly" => sign * Math.ScaleB(1 + unit, 31 + (index % 990)),
                "the doubles nearest whole quarter turns of two to the 31st and over" => sign * Math.Round(Math.ScaleB(1 + unit, 31 + (index % 14))) * QuarterTurn,
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such kind of number."),
            };
        }

        return inputs;
    }

    // Numbers of one kind for the gamma function, whose stretches are
    // others: it has a way for each, and a pole at nothing and at each
    // whole number below.
    private static double[] MakeForGamma(string kind)
    {
        var state = 13UL;
        var inputs = new double[Count];
        for (var index = 0; index < Count; index++)
        {
            var (unit, other) = (Draw(ref state), Draw(ref state));
            var sign = (index & 1) == 0 ? 1 : -1;
            inputs[index] = kind switch
            {
                "below a quarter in size" => (unit * 0.5) - 0.25,
                "small, of sizes spread evenly" => sign * Math.ScaleB(1 + unit, -110 + (index % 107)),
                "between minus three and four" => (unit * 7) - 3,
                "between four and eleven and a half" => 4 + (unit * 7.5),
                "between eleven and a half and 171" => 11.5 + (unit * 159.5),
                "between minus 170 and minus three" => -170 + (unit * 167),
                "between minus 184 and minus 170" => -184 + (unit * 14),
                "next to a whole number" => Math.Round((other * 340) - 170) + (sign * Math.ScaleB(1 + unit, -4 - (index % 40))),
                "half way between two whole numbers" => Math.Floor((other * 340) - 170) + 0.5,
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such kind of number."),
            };
        }

        return inputs;
    }

    // Numbers of one kind for the logarithm of the gamma function.
    [Theory]
    [InlineData("erf", "between minus six and six")]
    [InlineData("erf", "small, of sizes spread evenly")]
    [InlineData("erfc", "between minus six and nothing")]
    [InlineData("erfc", "between nothing and two")]
    [InlineData("erfc", "between three and sixteen")]
    [InlineData("erfc", "between sixteen and twenty-five")]
    [InlineData("erfc", "small, of sizes spread evenly")]
    public void ErfAndErfc_WhenGivenNumbersOfAKind_ShouldSeldomTakeTheExactWay(string function, string kind)
    {
        // Arrange
        var inputs = MakeForErf(kind);

        // Act
        var taken = CountExactWays(function, inputs);

        // Assert: under one in a hundred.
        taken.ShouldBeLessThan(Count / 100);
    }

    [Theory]
    [InlineData("between two and two and a half", 2, 4)]
    [InlineData("between two and a half and where the formula far out begins", 15, 30)]
    public void Erfc_WhenTheNumberIsBelowWhereTheFormulaFarOutBegins_ShouldTakeTheExactWayAsOftenAsTheOriginalDoes(string kind, int least, int most)
    {
        // Arrange: the complement is one less the error function up to a
        // little under three, with a bound that is a share of the error
        // function and so of one, while the complement itself falls to
        // some two to the minus 14th: the bound is then wide beside the
        // result, and the quick way gives up often. It is the original's,
        // and what it costs is in the design. The shares are held from
        // both sides, so that neither a quick way lost nor one gained
        // goes unseen.
        var inputs = MakeForErf(kind);

        // Act
        var taken = CountExactWays("erfc", inputs);

        // Assert: in a hundred.
        taken.ShouldBeInRange(Count * least / 100, Count * most / 100);
    }

    [Fact]
    public void Erfc_WhenTheResultIsTooSmallToHoldInFull_ShouldAlwaysTakeTheExactWay()
    {
        // Arrange: past where the quick way far out gives up, which it
        // does since its low part would be too small to hold.
        var inputs = MakeForErf("where the quick way far out gives up");

        // Act
        var taken = CountExactWays("erfc", inputs);

        // Assert
        taken.ShouldBe(Count);
    }

    private static long CountExactWays(string function, double[] inputs)
    {
        var before = ExactWayCount.OnThisThread;
        foreach (var input in inputs)
        {
            _ = function == "erf" ? SpecialFunctions.Erf(input) : SpecialFunctions.Erfc(input);
        }

        return ExactWayCount.OnThisThread - before;
    }

    private static double[] MakeForErf(string kind)
    {
        var state = 23UL;
        var inputs = new double[Count];
        for (var index = 0; index < Count; index++)
        {
            var unit = Draw(ref state);
            var sign = (index & 1) == 0 ? 1 : -1;
            inputs[index] = kind switch
            {
                "between minus six and six" => (unit * 11.8) - 5.9,
                "small, of sizes spread evenly" => sign * Math.ScaleB(1 + unit, -60 + (index % 56)),
                "between minus six and nothing" => -5.86 * unit,
                "between nothing and two" => 2 * unit,
                "between two and two and a half" => 2 + (0.5 * unit),
                "between two and a half and where the formula far out begins" => 2.5 + (0.3845 * unit),
                "between three and sixteen" => 3 + (13 * unit),
                "between sixteen and twenty-five" => 16 + (9 * unit),
                "where the quick way far out gives up" => 25.86 + (1.36 * unit),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such kind of number."),
            };
        }

        return inputs;
    }

    private static double[] MakeForLogGamma(string kind)
    {
        var state = 19UL;
        var inputs = new double[Count];
        for (var index = 0; index < Count; index++)
        {
            var unit = Draw(ref state);
            var sign = (index & 1) == 0 ? 1 : -1;
            inputs[index] = kind switch
            {
                "below a half in size" => unit - 0.5,
                "small, of sizes spread evenly" => sign * Math.ScaleB(1 + unit, -300 + (index % 298)),
                "between a half and eight" => 0.5 + (unit * 7.5),
                "between eight and a thousand" => 8.3 + (unit * 991.7),
                "large, of sizes spread evenly" => Math.ScaleB(1 + unit, 10 + (index % 1000)),
                "between minus a half and minus ten" => -0.5 - (unit * 9.5),
                "between minus ten and minus a thousand" => -10 - (unit * 990),
                "next to a whole number below nothing" => -Math.Round(1 + (Draw(ref state) * 20)) + (sign * Math.ScaleB(1 + unit, -4 - (index % 40))),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such kind of number."),
            };
        }

        return inputs;
    }

    private static double Draw(ref ulong state)
    {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return (state >> 11) * (1.0 / (1UL << 53));
    }
}
#endif
