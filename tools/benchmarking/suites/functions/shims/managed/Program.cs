using Dracocephalum.Numerics.Benchmarking.Shims.Functions;

// Whose functions are timed is named on the command line, as the suite's
// file names it for each contender.
switch (args)
{
    case ["system"]:
        return FunctionShim.Run<SystemFunctions>(Console.In, Console.Out);
    case ["library"]:
        return FunctionShim.Run<LibraryFunctions>(Console.In, Console.Out);
    case ["system-vector"]:
        return FunctionShim.Run<SystemVectorFunctions>(Console.In, Console.Out);
    case ["mathnet"]:
        return FunctionShim.Run<MathNetFunctions>(Console.In, Console.Out);
    default:
        await Console.Error.WriteLineAsync("Usage: functions-managed system | library | system-vector | mathnet").ConfigureAwait(false);
        return 2;
}
