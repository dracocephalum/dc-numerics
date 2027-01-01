namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>What holding a function against another's over numbers of every kind found.</summary>
/// <param name="BlockCount">How many blocks of each kind were held.</param>
/// <param name="NumberCount">How many numbers that is, over every kind.</param>
/// <param name="DifferingCount">How many blocks hold a number the two give another bit of.</param>
/// <param name="FirstDiffering">The first few that do, each as its kind and its place among the blocks of that kind.</param>
internal sealed record SpreadResult(int BlockCount, long NumberCount, int DifferingCount, IReadOnlyList<string> FirstDiffering);
