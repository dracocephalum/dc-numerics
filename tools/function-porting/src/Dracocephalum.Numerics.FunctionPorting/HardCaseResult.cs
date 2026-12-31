namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>What holding a function against its original found.</summary>
/// <param name="CaseCount">How many cases were held.</param>
/// <param name="DifferingCount">How many of them the library gives another bit of.</param>
/// <param name="FirstDiffering">The first few that differ, each as the bits of the numbers taken, in hexadecimal.</param>
internal sealed record HardCaseResult(int CaseCount, int DifferingCount, IReadOnlyList<string> FirstDiffering);
