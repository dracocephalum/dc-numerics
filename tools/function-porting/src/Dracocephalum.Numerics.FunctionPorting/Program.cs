// What a port of a function from an original that rounds correctly needs
// beside the port itself.
//
//   list             the functions ported, one a line: the original's name,
//                    how many numbers it takes and how many it gives
//   check <folder>   holds each function against <folder>/<original's
//                    name>.bin, which native/values.sh has the original write
using System.Globalization;
using Dracocephalum.Numerics.FunctionPorting;

switch (args)
{
    case ["list"]:
        foreach (var function in PortedFunction.All)
        {
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{function.OriginalName} {function.InputCount} {function.OutputCount}"));
        }

        return 0;

    case ["check", var folder]:
        var checkedCount = 0;
        var isAllSame = true;
        foreach (var function in PortedFunction.All)
        {
            var file = Path.Combine(folder, function.OriginalName + ".bin");
            if (!File.Exists(file))
            {
                Console.WriteLine($"{function.Name}: not checked, the original wrote no cases of it");
                continue;
            }

            var result = HardCaseCheck.Compare(function, await File.ReadAllBytesAsync(file).ConfigureAwait(false));
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{function.Name}: {result.CaseCount} cases, {result.DifferingCount} differ"));
            foreach (var differing in result.FirstDiffering)
            {
                Console.WriteLine($"  differs at {differing}");
            }

            checkedCount++;
            isAllSame &= result.DifferingCount == 0 && result.CaseCount > 0;
        }

        // A run that held nothing has shown nothing.
        return isAllSame && checkedCount > 0 ? 0 : 1;

    default:
        await Console.Error.WriteLineAsync("Usage: Dracocephalum.Numerics.FunctionPorting list | check <folder>").ConfigureAwait(false);
        return 2;
}
