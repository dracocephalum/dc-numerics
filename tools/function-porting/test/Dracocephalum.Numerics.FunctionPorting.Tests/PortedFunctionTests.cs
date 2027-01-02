using Shouldly;

namespace Dracocephalum.Numerics.FunctionPorting.Tests;

/// <summary>
/// The list of the functions ported against the library: each is the
/// library's function of its name, and the list is what the library's
/// README says is rounded correctly.
/// </summary>
public class PortedFunctionTests
{
    [Fact]
    public void All_WhenReadBesideTheLibrarysTable_ShouldBeTheFunctionsSaidToBeRoundedCorrectly()
    {
        // Arrange: a function that gives what another gives and
        // something beside it is held by the other's line.
        var said = ReadRoundedCorrectly(column: 3).Where(name => name != "LogGammaWithSign").ToList();

        // Act
        var listed = PortedFunction.All.Select(function => function.Name).ToList();

        // Assert
        said.ShouldNotBeEmpty();
        listed.Order().ShouldBe(said.Order(), "A function the README says is rounded correctly is held against its original, and no other.");
    }

    [Fact]
    public void All_OfSinglePrecisionWhenReadBesideTheLibrarysTable_ShouldBeTheFunctionsSaidToBeRoundedCorrectly()
    {
        // Arrange: as in double precision, a function that gives what
        // another gives and something beside it is held by the other's
        // line.
        var said = ReadRoundedCorrectly(column: 4).Where(name => name != "LogGammaWithSign").ToList();

        // Act
        var listed = PortedSingleFunction.All.Select(function => function.Name).ToList();

        // Assert
        said.ShouldNotBeEmpty();
        listed.Order().ShouldBe(said.Order(), "A function the README says is rounded correctly in single precision is held on every number of it, and no other.");
    }

    [Fact]
    public void Evaluate_OfSinglePrecisionWhenGivenANumber_ShouldGiveWhatTheLibrarysFunctionOfTheNameGives()
    {
        // Act
        var given = PortedSingleFunction.All.ToDictionary(function => function.Name, function => function.Evaluate(0.75f), StringComparer.Ordinal);

        // Assert
        given["Gamma"].ShouldBe(SpecialFunctionsF.Gamma(0.75f));
    }

    [Fact]
    public void Evaluate_WhenGivenANumber_ShouldGiveWhatTheLibrarysFunctionOfTheNameGives()
    {
        // Arrange
        const double X = 0.75;
        var given = new Dictionary<string, double[]>(StringComparer.Ordinal);

        // Act
        foreach (var function in PortedFunction.All)
        {
            var outputs = new double[function.OutputCount];
            function.Evaluate([X], outputs);
            given[function.Name] = outputs;
        }

        // Assert
        given["Sin"].ShouldBe([ElementaryFunctions.Sin(X)]);
        given["Cos"].ShouldBe([ElementaryFunctions.Cos(X)]);
        given["SinCos"].ShouldBe([ElementaryFunctions.Sin(X), ElementaryFunctions.Cos(X)]);
        given["Gamma"].ShouldBe([SpecialFunctions.Gamma(X)]);
        given["LogGamma"].ShouldBe([SpecialFunctions.LogGamma(X)]);
        given["LogGamma"].ShouldBe([SpecialFunctions.LogGammaWithSign(X).LogGamma]);
    }

    [Fact]
    public void All_WhenListed_ShouldNameEachOriginalOnce()
    {
        // Arrange
        var names = PortedFunction.All.Select(function => function.OriginalName).ToList();

        // Act
        var distinct = names.Distinct(StringComparer.Ordinal).ToList();

        // Assert
        distinct.ShouldBe(names);
    }

    // The names the tables of functions in the library's README give as
    // rounded correctly in one precision: the third column is double
    // precision and the fourth single.
    private static List<string> ReadRoundedCorrectly(int column)
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "libraries", "core", "README.md")))
        {
            folder = folder.Parent;
        }

        folder.ShouldNotBeNull("the repository's root, which has the library's README under it, is above the tests");
        return
        [
            .. File.ReadLines(Path.Combine(folder.FullName, "libraries", "core", "README.md"))
                .Where(line => line.StartsWith('|'))
                .Select(line => line.Split('|', StringSplitOptions.TrimEntries))
                .Where(cells => cells.Length > 4 && cells[column] == "rounded correctly")
                .Select(cells => cells[2].Trim('`')),
        ];
    }
}
