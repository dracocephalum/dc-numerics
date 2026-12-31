namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// A table, or one named number, as a C source declares it: what it is
/// called, what it is of, where it is, and its numbers as the source
/// writes them.
/// </summary>
/// <param name="Name">Its name in the source.</param>
/// <param name="ElementType">The C type of each number, as <c>double</c> or <c>u128</c>.</param>
/// <param name="Line">The line of the source it is declared on, counted from one.</param>
/// <param name="RowWidth">How many numbers the source groups as a row; nothing where it groups none.</param>
/// <param name="IsSingle">Whether it is one named number and no table.</param>
/// <param name="Elements">The numbers, each as the source writes it, in order.</param>
internal sealed record CTable(string Name, string ElementType, int Line, int RowWidth, bool IsSingle, IReadOnlyList<string> Elements);
