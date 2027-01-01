namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>What holding a function of single precision against another library's, on every number there is, found.</summary>
/// <param name="BlockCount">How many blocks of numbers there were.</param>
/// <param name="DifferingCount">How many of them the library gives another fingerprint of.</param>
/// <param name="FirstDiffering">The first few of those: the bits every number of the block begins with.</param>
internal sealed record EveryNumberResult(int BlockCount, int DifferingCount, IReadOnlyList<string> FirstDiffering);
