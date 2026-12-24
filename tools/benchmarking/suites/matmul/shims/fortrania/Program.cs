using Dracocephalum.Numerics;
using Dracocephalum.Numerics.Benchmarking.Shims.Matmul;
using Fortrania.Runtime;

// The level is named on the command line, as the suite's file names it
// for each contender; a number is no name, and is refused.
if (args.Length != 1 || int.TryParse(args[0], out _) || !Enum.TryParse<ArithmeticAccuracy>(args[0], out var accuracy) || !Enum.IsDefined(accuracy))
{
    await Console.Error.WriteLineAsync("Usage: matmul-fortrania <level>, one of " + string.Join(", ", Enum.GetNames<ArithmeticAccuracy>())).ConfigureAwait(false);
    return 2;
}

// A context as a translated program has one, its level said outright so
// that nothing of the process decides it.
var options = new FortranContextOptions();
options.Kernel.ArithmeticAccuracy = accuracy;
using var io = new FortranIO(new FortranIOOptions(), FortranHeap.Native, [], null);
using var context = new FortranContext(options, FortranClock.System, FortranHeap.Native, io);
return ProductShim.Run(Console.In, Console.Out, new FortraniaProductContender(context, new Kernel(new KernelOptions(accuracy))));
