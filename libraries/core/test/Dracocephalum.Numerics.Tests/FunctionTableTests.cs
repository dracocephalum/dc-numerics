using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The table of the functions of one number in the library's README, held
/// against the library: a function the table says is built is there in
/// that precision, one it says is planned is not, and every function the
/// library has is in the table.
/// </summary>
public class FunctionTableTests
{
    private static readonly Type[] Classes = [typeof(ElementaryFunctions), typeof(SpecialFunctions), typeof(ElementaryFunctionsF), typeof(SpecialFunctionsF)];

    [Fact]
    public void Table_WhenReadBesideTheLibrary_ShouldSayOfEachFunctionWhatIsBuilt()
    {
        // Arrange
        var rows = ReadRows();

        // Act
        var wrong = new List<string>();
        foreach (var (name, ofDouble, ofSingle) in rows)
        {
            foreach (var (type, status) in new[] { (typeof(double), ofDouble), (typeof(float), ofSingle) })
            {
                var isBuilt = status is "rounded correctly" or "within one unit";
                if (!isBuilt && status is not ("planned" or "none"))
                {
                    wrong.Add($"{name} in {type.Name} is said to be \"{status}\", which is no word of the table's");
                }
                else if (isBuilt != IsThere(name, type))
                {
                    wrong.Add($"{name} in {type.Name} is said to be {status}, and the library {(isBuilt ? "has none" : "has one")}");
                }
            }
        }

        // Assert
        rows.Count.ShouldBeGreaterThan(40);
        wrong.ShouldBeEmpty();
    }

    [Fact]
    public void Table_WhenReadBesideTheLibrary_ShouldHaveEveryFunctionTheLibraryHas()
    {
        // Arrange
        var named = ReadRows().Select(row => row.Name).ToHashSet(StringComparer.Ordinal);

        // Act
        var missing = Classes
            .SelectMany(one => one.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Select(method => method.Name)
            .Distinct()
            .Where(name => !named.Contains(name))
            .ToList();

        // Assert
        missing.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(ElementaryFunctions), typeof(double))]
    [InlineData(typeof(SpecialFunctions), typeof(double))]
    [InlineData(typeof(ElementaryFunctionsF), typeof(float))]
    [InlineData(typeof(SpecialFunctionsF), typeof(float))]
    public void Classes_WhenTheirFunctionsAreListed_ShouldEachTakeNumbersOfOnePrecisionAlone(Type one, Type precision)
    {
        // Arrange: were a class to hold a function of both precisions, a
        // whole number given as such would be taken as a number of single
        // precision, and the gamma function of 170 would be infinity.
        var functions = one.GetMethods(BindingFlags.Public | BindingFlags.Static);

        // Act
        var ofAnother = functions
            .Where(method => method.GetParameters() is not [var first, ..] || first.ParameterType != precision)
            .Select(method => method.ToString())
            .ToList();

        // Assert
        functions.ShouldNotBeEmpty();
        ofAnother.ShouldBeEmpty();
    }

    // Whether the library has a function of the name whose number is of
    // the type.
    private static bool IsThere(string name, Type type) =>
        Classes.Any(one => one.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Any(method => method.Name == name && method.GetParameters() is [var first, ..] && first.ParameterType == type));

    // The rows of every table of functions in the README: a function's
    // name, and what is said of it in double and in single precision.
    private static List<(string Name, string OfDouble, string OfSingle)> ReadRows()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "libraries", "core", "README.md")))
        {
            folder = folder.Parent;
        }

        folder.ShouldNotBeNull("the repository's root, which has the library's README under it, is above the tests");
        var rows = new List<(string, string, string)>();
        var isInTable = false;
        foreach (var line in File.ReadLines(Path.Combine(folder.FullName, "libraries", "core", "README.md")))
        {
            if (line.StartsWith("| Function | Name |", StringComparison.Ordinal))
            {
                isInTable = true;
            }
            else if (!line.StartsWith('|'))
            {
                isInTable = false;
            }
            else if (isInTable && !line.StartsWith("|---", StringComparison.Ordinal))
            {
                var cells = line.Split('|', StringSplitOptions.TrimEntries);
                rows.Add((cells[2].Trim('`'), cells[3], cells[4]));
            }
        }

        return rows;
    }
}
