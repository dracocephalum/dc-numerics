// What a port of a function from an original that rounds correctly needs
// beside the port itself.
//
//   list             the functions ported, one a line: the original's name,
//                    how many numbers it takes and how many it gives
//   check <folder>   holds each function against <folder>/<original's
//                    name>.bin, which native/values.sh has the original write
//   spread <folder>  holds each function of one number against
//                    <folder>/<original's name>.spread-original.bin and
//                    .spread-llvm.bin, the fingerprints native/spread.sh
//                    has two libraries write of numbers of every kind
//   list single      the functions of single precision ported, one a
//                    line, by the original's name
//   every <folder>   holds each function of single precision against
//                    <folder>/<original's name>.every.bin, the
//                    fingerprints native/every.sh has the original write
//                    of every number of single precision there is
//   map              draws how often the sine and the cosine take their
//                    exact way, by the size of a number and how far it is
//                    from the nearest multiple of pi over two
//   tables <file>    writes the tables and the named numbers of a C source
//                    as members of a C# class, each number to the bit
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

    case ["spread", var folder]:
        var heldCount = 0;
        var isEverySame = true;
        foreach (var function in PortedFunction.All.Where(function => function.InputCount == 1))
        {
            foreach (var (label, whose) in new[] { ("original", "the original"), ("llvm", "LLVM's C library") })
            {
                var file = Path.Combine(folder, $"{function.OriginalName}.spread-{label}.bin");
                if (!File.Exists(file))
                {
                    Console.WriteLine($"{function.Name} against {whose}: not held, it wrote no fingerprints of it");
                    continue;
                }

                var result = SpreadCheck.Compare(function, await File.ReadAllBytesAsync(file).ConfigureAwait(false));
                Console.WriteLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"{function.Name} against {whose}: {result.NumberCount:N0} numbers of {SpreadNumbers.Kinds.Count} kinds, {result.DifferingCount} of {result.BlockCount * SpreadNumbers.Kinds.Count:N0} blocks differ"));
                foreach (var differing in result.FirstDiffering)
                {
                    Console.WriteLine($"  differs in: {differing}");
                }

                heldCount++;
                isEverySame &= result.DifferingCount == 0;
            }
        }

        // A run that held nothing has shown nothing.
        return isEverySame && heldCount > 0 ? 0 : 1;

    case ["list", "single"]:
        // A function that gives two results has a two after its name.
        foreach (var function in PortedSingleFunction.All)
        {
            Console.WriteLine(function.EvaluateSecond is null ? function.OriginalName : function.OriginalName + " 2");
        }

        return 0;

    case ["every", var folder]:
        var everyCount = 0;
        var isEveryNumberSame = true;
        foreach (var function in PortedSingleFunction.All)
        {
            var file = Path.Combine(folder, function.OriginalName + ".every.bin");
            if (!File.Exists(file))
            {
                Console.WriteLine($"{function.Name} in single precision: not held, the original wrote no fingerprints of it");
                continue;
            }

            var result = EveryNumberCheck.Compare(function, await File.ReadAllBytesAsync(file).ConfigureAwait(false));
            Console.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"{function.Name} in single precision: {(long)result.BlockCount * 65536:N0} numbers, every one there is; {result.DifferingCount} of {result.BlockCount:N0} blocks differ"));
            foreach (var differing in result.FirstDiffering)
            {
                Console.WriteLine($"  differs among the numbers whose bits begin {differing}");
            }

            everyCount++;
            isEveryNumberSame &= result.DifferingCount == 0;
        }

        // A run that held nothing has shown nothing.
        return isEveryNumberSame && everyCount > 0 ? 0 : 1;

    case ["map"]:
#if CHECKED
        foreach (var line in ExactWayMap.Draw(count: 20000))
        {
            Console.WriteLine(line);
        }

        return 0;
#else
        await Console.Error.WriteLineAsync("The map is drawn from a count that a checked build alone keeps: build without -p:Checked=false.").ConfigureAwait(false);
        return 2;
#endif

    case ["tables", var file]:
        foreach (var table in CSource.ReadTables(await File.ReadAllTextAsync(file).ConfigureAwait(false)))
        {
            Console.WriteLine(CSharpTable.Write(table).ReplaceLineEndings());
        }

        return 0;

    default:
        await Console.Error.WriteLineAsync("Usage: Dracocephalum.Numerics.FunctionPorting list [single] | check <folder> | spread <folder> | every <folder> | map | tables <file>").ConfigureAwait(false);
        return 2;
}
