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
    public void Readme_WhenItsCountsAreReadBesideTheLibrarysTable_ShouldCountWhatTheTableHolds()
    {
        // Arrange: the table of the repository's README, which says of
        // each family how many functions are rounded correctly, and the
        // same counted from the library's own tables.
        var root = FindRoot();
        var counted = new List<string>();
        var (functions, doubles, doublesOf, singles, singlesOf) = (0, 0, 0, 0, 0);
        string? family = null;
        var (rows, built, builtOf, single, singleOf) = (0, 0, 0, 0, 0);
        foreach (var line in File.ReadLines(Path.Combine(root, "libraries", "core", "README.md")).Append("## The end"))
        {
            if (line.StartsWith('#'))
            {
                if (family is not null && rows > 0)
                {
                    counted.Add($"{family}|{rows}|{built} of {builtOf}|{single} of {singleOf}");
                    (functions, doubles, doublesOf, singles, singlesOf) = (functions + rows, doubles + built, doublesOf + builtOf, singles + single, singlesOf + singleOf);
                }

                family = line.StartsWith("### ", StringComparison.Ordinal) ? line[4..] : null;
                (rows, built, builtOf, single, singleOf) = (0, 0, 0, 0, 0);
                continue;
            }

            var cells = line.Split('|', StringSplitOptions.TrimEntries);
            if (family is null || cells.Length < 5 || cells[1] == "Function" || cells[1].StartsWith("---", StringComparison.Ordinal))
            {
                continue;
            }

            rows++;
            builtOf += cells[3] == "none" ? 0 : 1;
            singleOf += cells[4] == "none" ? 0 : 1;
            built += cells[3] == "rounded correctly" ? 1 : 0;
            single += cells[4] == "rounded correctly" ? 1 : 0;
        }

        counted.Add($"**All**|**{functions}**|**{doubles} of {doublesOf}**|**{singles} of {singlesOf}**");

        // Act
        var said = File.ReadLines(Path.Combine(root, "README.md"))
            .SkipWhile(line => !line.StartsWith("| Family | Functions |", StringComparison.Ordinal))
            .Skip(2)
            .TakeWhile(line => line.StartsWith('|'))
            .Select(line => string.Join('|', line.Split('|', StringSplitOptions.TrimEntries)[1..^1]))
            .ToList();

        // Assert
        said.ShouldBe(counted, "The README's counts are those of the library's table: a function built changes its row there and its family's count here.");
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

    // The repository's root, which has the library's README under it.
    private static string FindRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "libraries", "core", "README.md")))
        {
            folder = folder.Parent;
        }

        return folder.ShouldNotBeNull("the repository's root, which has the library's README under it, is above the tests").FullName;
    }

    // The names the tables of functions in the library's README give as
    // rounded correctly in one precision: the third column is double
    // precision and the fourth single.
    private static List<string> ReadRoundedCorrectly(int column)
    {
        return
        [
            .. File.ReadLines(Path.Combine(FindRoot(), "libraries", "core", "README.md"))
                .Where(line => line.StartsWith('|'))
                .Select(line => line.Split('|', StringSplitOptions.TrimEntries))
                .Where(cells => cells.Length > 4 && cells[column] == "rounded correctly")
                .Select(cells => cells[2].Trim('`')),
        ];
    }
}
