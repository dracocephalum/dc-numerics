using Dracocephalum.Numerics;
using Dracocephalum.Numerics.Benchmarking.Shims.Matmul;

// The level is named on the command line, as the suite's file names it
// for each contender; a number is no name, and is refused.
if (args.Length != 1 || int.TryParse(args[0], out _) || !Enum.TryParse<ArithmeticAccuracy>(args[0], out var accuracy) || !Enum.IsDefined(accuracy))
{
    await Console.Error.WriteLineAsync("Usage: matmul-kernel <level>, one of " + string.Join(", ", Enum.GetNames<ArithmeticAccuracy>())).ConfigureAwait(false);
    return 2;
}

return KernelShim.Run(Console.In, Console.Out, accuracy);
