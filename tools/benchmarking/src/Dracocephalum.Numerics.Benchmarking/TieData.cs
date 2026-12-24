namespace Dracocephalum.Numerics.Benchmarking;

/// <summary>
/// The data of the kind <c>ties</c>: matrices whose product's sums lose
/// to rounding all that a sum can. Each sum has one product of one and,
/// after it, products of half a unit in the last place of one: added to
/// the one, each lies midway between two values and is rounded away
/// whole. A chain of additions that carries the one through n of them
/// is n half units off, which is the most a chain of n may be.
/// </summary>
/// <remarks>
/// Which of a sum's products meet the one in a chain is the order of
/// adding's, which this data does not know. So each row tries a way of
/// its own: the small products every so many steps apart, for an order
/// that adds every so many into one part sum; the one some steps in;
/// and from the sum's last product backwards as from its first. Where
/// no small product is, there is nought, which costs a sum nothing.
/// </remarks>
public static class TieData
{
    /// <summary>How many rows try every way once: ten steps apart, sixteen places of the one, both directions.</summary>
    public const int Ways = 320;

    private static ReadOnlySpan<int> Apart => [1, 2, 3, 4, 6, 8, 12, 16, 24, 32];

    /// <summary>Gives an element of the first matrix.</summary>
    /// <param name="row">Its row, from nought.</param>
    /// <param name="step">Its column, from nought: which of the sum's products it is of.</param>
    /// <param name="shared">How many products a sum has.</param>
    /// <param name="isSingle">Whether the case is of single precision.</param>
    /// <returns>The element, which the type of the case holds exactly.</returns>
    public static double GetLeft(long row, long step, long shared, bool isSingle)
    {
        var apart = Apart[(int)(row % Apart.Length)];
        var turn = row / Apart.Length;
        var at = turn % 2 == 1 ? shared - 1 - step : step;
        var ofOne = Math.Min((turn / 2) % 16, shared - 1);
        if (at < ofOne || (at - ofOne) % apart != 0)
        {
            return 0;
        }

        // Times the second matrix's element: one, and half a unit of one.
        return at == ofOne
            ? Math.ScaleB(1.0, isSingle ? 12 : 26)
            : Math.ScaleB(1.0, isSingle ? -12 : -27);
    }

    /// <summary>Gives an element of the second matrix, which are all the same.</summary>
    /// <param name="isSingle">Whether the case is of single precision.</param>
    /// <returns>The element.</returns>
    public static double GetRight(bool isSingle) => Math.ScaleB(1.0, isSingle ? -12 : -26);
}
