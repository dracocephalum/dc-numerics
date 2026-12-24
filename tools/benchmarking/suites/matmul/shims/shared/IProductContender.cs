using System.Numerics;

namespace Dracocephalum.Numerics.Benchmarking.Shims.Matmul;

/// <summary>
/// A contender's way of taking the product of two matrices, which
/// <see cref="ProductShim"/> makes the data for and times. A contender is
/// a structure, so that the shim calls it with nothing between.
/// </summary>
internal unsafe interface IProductContender
{
    /// <summary>Makes ready for the products of one case, before any is timed: what a caller does once for many products of one shape.</summary>
    /// <typeparam name="T">The type of an element.</typeparam>
    /// <param name="rows">How many rows the first matrix and the product have.</param>
    /// <param name="columns">How many columns the second matrix and the product have.</param>
    /// <param name="shared">How many columns the first matrix has, and rows the second.</param>
    /// <param name="leftStep">How many elements lie from one row of the first matrix to the next in its array, backwards where below zero.</param>
    /// <param name="rightStep">The same of the second matrix.</param>
    void Begin<T>(int rows, int columns, int shared, int leftStep, int rightStep)
        where T : unmanaged, INumber<T>;

    /// <summary>Takes the product once: what is timed.</summary>
    /// <typeparam name="T">The type of an element.</typeparam>
    /// <param name="left">The first element of the first matrix.</param>
    /// <param name="leftStep">How many elements lie from one of its rows to the next.</param>
    /// <param name="leftColumn">How many elements lie from one of its columns to the next.</param>
    /// <param name="right">The first element of the second matrix.</param>
    /// <param name="rightStep">How many elements lie from a row of the second matrix to its next.</param>
    /// <param name="rightColumn">How many elements lie from a column of the second matrix to its next.</param>
    /// <param name="product">The first element of the product, whose elements lie one after another, column after column.</param>
    /// <param name="rows">How many rows the first matrix and the product have.</param>
    /// <param name="columns">How many columns the second matrix and the product have.</param>
    /// <param name="shared">How many columns the first matrix has, and rows the second.</param>
    void Multiply<T>(T* left, int leftStep, long leftColumn, T* right, int rightStep, long rightColumn, T* product, int rows, int columns, int shared)
        where T : unmanaged, INumber<T>;

    /// <summary>Gives the ceiling the contender puts on the error of each element of a product of the sizes given, as the longest chain of its sum.</summary>
    /// <typeparam name="T">The type of an element.</typeparam>
    /// <param name="rows">How many rows the first matrix and the product have.</param>
    /// <param name="columns">How many columns the second matrix and the product have.</param>
    /// <param name="shared">How many columns the first matrix has, and rows the second.</param>
    /// <returns>The most operations that round on the way of any one product to its sum: an element's error is no more than so many half units of the type, of the sum of its products' sizes.</returns>
    long GetLongestChain<T>(int rows, int columns, int shared)
        where T : unmanaged, INumber<T>;

    /// <summary>Gives back what <see cref="Begin"/> took, the case done.</summary>
    void End();
}
