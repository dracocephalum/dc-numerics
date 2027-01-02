using Dracocephalum.Numerics.Benchmarking.Shims.Functions;
using Shouldly;

namespace Dracocephalum.Numerics.Benchmarking.Tests;

/// <summary>
/// The shim of the suite <c>functions</c> written in C# answers as the
/// driver reads, and works on the numbers the shim written in C works
/// on: the checksums here are what that one printed, built by the
/// reference compiler's C compiler with the original's functions, of the
/// same lines.
/// </summary>
public class FunctionShimTests
{
    [Theory]
    [InlineData("case 1 double sin lehmer 1 1 3 64 -10 10", "1111669783.1230645303", "899603086.146460960")]
    [InlineData("case 1 double cos lehmer 7 1 3 64 -1000000 1000000", "540390219.591806384", "1917770430.1075525790")]
    [InlineData("case 1 double sincos lehmer 3 1 3 64 4294967296 1099511627776", "1973447710.1655238902", "1724411711.942850675")]
    [InlineData("case 1 double gamma lehmer 5 1 3 64 -3 4", "1254721869.1098672503", "1253371798.1921437842")]
    [InlineData("case 1 double gamma lehmer 9 1 4 64 1 171 4", "629157165.1618082367", "786615441.727412678")] // whole numbers
    [InlineData("case 1 double gamma lehmer 9 1 4 64 -110 -2 2", "98806993.1558708496", "818452600.2120949190")] // small, of sizes spread evenly
    [InlineData("case 1 double lgamma lehmer 5 1 3 64 1 8", "1070173926.436873219", "1248634866.1949762734")]
    [InlineData("case 1 double lgamma lehmer 9 1 4 64 1 3 5", "433870312.647305309", "1689620666.1396805645")] // next to whole numbers
    [InlineData("case 1 double lgamma lehmer 9 1 3 64 -100 0", "599412534.537178473", "1278122132.985485232")] // below nothing
    [InlineData("case 1 double lgamma lehmer 9 1 4 64 0 17 6", "1274726273.1905038878", "1691416972.683552657")] // next to the noughts below nothing
    [InlineData("case 1 double erf lehmer 5 1 3 64 -6 6", "227349633.1352459413", "618553772.381074365")]
    [InlineData("case 1 double erf lehmer 9 1 4 64 -60 -4 2", "1938294121.1592420490", "1925007745.1581588160")] // small, of sizes spread evenly
    [InlineData("case 1 double erfc lehmer 5 1 3 64 -6 0", "738432045.864213212", "1600251049.1642137528")]
    [InlineData("case 1 double erfc lehmer 7 1 3 64 2 3", "609512165.1564203050", "337642043.92780053")] // where the quick way often gives up
    [InlineData("case 1 double erfc lehmer 9 1 3 64 3 26", "795038433.222932500", "269670830.1094652623")] // far out
    public void Run_OfTheLibrarysFunctions_ShouldWorkOnTheOriginalsNumbersAndGiveItsBits(string line, string checksumOfNumbers, string checksumOfResults)
    {
        // Act
        var outcome = Ask<LibraryFunctions>(line);

        // Assert: the library's are rounded correctly as the original's
        // are, so the two give one result of the same numbers.
        outcome.InputChecksum.ShouldBe(checksumOfNumbers);
        outcome.ResultChecksum.ShouldBe(checksumOfResults);
        outcome.Repetitions.ShouldBeGreaterThan(0);
    }

    [Theory]
    [InlineData("case 1 double sin lehmer 1 1 3 64 -10 10", "1111669783.1230645303")]
    [InlineData("case 1 double sincos lehmer 3 1 3 64 4294967296 1099511627776", "1973447710.1655238902")]
    [InlineData("case 1 double gamma lehmer 5 1 3 64 -3 4", "1254721869.1098672503")] // the system's C library's, the platform having none
    [InlineData("case 1 double lgamma lehmer 5 1 3 64 1 8", "1070173926.436873219")]
    [InlineData("case 1 double erf lehmer 5 1 3 64 -6 6", "227349633.1352459413")]
    [InlineData("case 1 double erfc lehmer 5 1 3 64 -6 0", "738432045.864213212")]
    public void Run_OfTheSystemsFunctions_ShouldWorkOnTheSameNumbers(string line, string checksumOfNumbers)
    {
        // Act
        var outcome = Ask<SystemFunctions>(line);

        // Assert
        outcome.InputChecksum.ShouldBe(checksumOfNumbers);
    }

    [Theory]
    [InlineData("sin", 3)]
    [InlineData("cos", 3)]
    [InlineData("sincos", 6)]
    public void Run_OfThePlatformsVectorsAndNumbersThatFillNoVector_ShouldGiveEveryResult(string function, int expected)
    {
        // Arrange: three numbers, where a vector is two.
        using var input = new StringReader($"values 1 double {function} lehmer 1 0 3 3 -10 10" + Environment.NewLine);
        using var output = new StringWriter();

        // Act
        FunctionShim.Run<SystemVectorFunctions>(input, output);

        // Assert: each is near what the library gives, the last as the first.
        var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        ShimProtocol.ParseValuesHeader(lines[1], 1, out _).ShouldBe(expected);
        var generator = new LehmerGenerator(1);
        double[] numbers = [.. Enumerable.Range(0, 3).Select(_ => -10 + ((generator.Draw(isWide: false) + 0.5) * 20))];
        for (var index = 0; index < expected; index++)
        {
            var number = numbers[function == "sincos" ? index / 2 : index];
            var isSine = function == "sin" || (function == "sincos" && index % 2 == 0);
            ShimProtocol.ParseValue(lines[2 + index]).ShouldBe(isSine ? ElementaryFunctions.Sin(number) : ElementaryFunctions.Cos(number), 1e-15);
        }
    }

    [Fact]
    public void Run_WhenAskedForValues_ShouldGiveTheFunctionOfEachNumber()
    {
        // Arrange: the first number of the case, made as the shim makes it.
        var first = -10 + ((new LehmerGenerator(1).Draw(isWide: false) + 0.5) * 20);
        using var input = new StringReader("values 1 double sincos lehmer 1 0 3 4 -10 10" + Environment.NewLine);
        using var output = new StringWriter();

        // Act
        FunctionShim.Run<LibraryFunctions>(input, output);

        // Assert: the sine and the cosine of each number, in turn.
        var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        ShimProtocol.ParseValuesHeader(lines[1], 1, out _).ShouldBe(8);
        ShimProtocol.ParseValue(lines[2]).ShouldBe(ElementaryFunctions.Sin(first));
        ShimProtocol.ParseValue(lines[3]).ShouldBe(ElementaryFunctions.Cos(first));
    }

    [Theory]
    [InlineData("case 1 double tan lehmer 1 1 3 64 -10 10", "the function is not one this shim has")]
    [InlineData("case 1 single sin lehmer 1 1 3 64 -10 10", "the function is not one this shim has")]
    [InlineData("case 1 double sin lehmer 1 1 3 64 10 10", "a case is some numbers")]
    [InlineData("case 1 double sin lehmer 1 1 3 0 -10 10", "a case is some numbers")]
    [InlineData("case 1 double sin lehmer 1 1 2 64 10", "a case is some numbers")]
    public void Run_OfACaseItCannotTake_ShouldSayWhy(string line, string reason)
    {
        // Arrange
        using var input = new StringReader(line + Environment.NewLine);
        using var output = new StringWriter();

        // Act
        FunctionShim.Run<LibraryFunctions>(input, output);

        // Assert
        var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        ShimProtocol.ParseAnswer(lines[1], 1, out var failure).ShouldBeNull();
        failure.ShouldNotBeNull().ShouldContain(reason);
    }

    [Theory]
    [InlineData("case 1 double gamma lehmer 5 1 3 64 -3 4", "1254721869.1098672503")]
    [InlineData("case 1 double lgamma lehmer 5 1 3 64 1 8", "1070173926.436873219")]
    [InlineData("case 1 double erf lehmer 5 1 3 64 -6 6", "227349633.1352459413")]
    [InlineData("case 1 double erfc lehmer 5 1 3 64 -6 0", "738432045.864213212")]
    public void Run_OfAnotherLibrarysFunctions_ShouldWorkOnTheSameNumbers(string line, string checksumOfNumbers)
    {
        // Act
        var outcome = Ask<MathNetFunctions>(line);

        // Assert: the numbers are the other contenders'; the results are
        // that library's own, which are not rounded correctly.
        outcome.InputChecksum.ShouldBe(checksumOfNumbers);
        outcome.Repetitions.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Run_OfAnotherLibraryAndTheSine_ShouldSayItHasNone()
    {
        // Arrange
        using var input = new StringReader("case 1 double sin lehmer 1 1 3 64 -10 10" + Environment.NewLine);
        using var output = new StringWriter();

        // Act
        FunctionShim.Run<MathNetFunctions>(input, output);

        // Assert
        var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        ShimProtocol.ParseAnswer(lines[1], 1, out var failure).ShouldBeNull();
        failure.ShouldNotBeNull().ShouldContain("no sine of its own");
    }

    [Fact]
    public void Run_OfThePlatformsVectorsAndTheGammaFunction_ShouldSayItHasNone()
    {
        // Arrange
        using var input = new StringReader("case 1 double gamma lehmer 5 1 3 64 -3 4" + Environment.NewLine);
        using var output = new StringWriter();

        // Act
        FunctionShim.Run<SystemVectorFunctions>(input, output);

        // Assert: the driver leaves a contender out of a case it says it
        // cannot take.
        var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        ShimProtocol.ParseAnswer(lines[1], 1, out var failure).ShouldBeNull();
        failure.ShouldNotBeNull().ShouldContain("no gamma function");
    }

    // A contender's answer to one case.
    private static CaseOutcome Ask<TFunctions>(string line)
        where TFunctions : struct, IFunctions
    {
        using var input = new StringReader(line + Environment.NewLine + "quit" + Environment.NewLine);
        using var output = new StringWriter();
        FunctionShim.Run<TFunctions>(input, output);
        var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        lines.Length.ShouldBe(2);
        ShimProtocol.ParseReady(lines[0]).ShouldBe(["lehmer"]);
        var outcome = ShimProtocol.ParseAnswer(lines[1], 1, out var failure).ShouldNotBeNull();
        failure.ShouldBeNull();
        return outcome;
    }
}
