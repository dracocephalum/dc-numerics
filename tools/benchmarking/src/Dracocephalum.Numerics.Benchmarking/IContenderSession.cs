namespace Dracocephalum.Numerics.Benchmarking;

/// <summary>A contender that has started and takes cases until it is disposed of.</summary>
internal interface IContenderSession : IAsyncDisposable
{
    /// <summary>Gets the generators the contender has: a case of another is not for it.</summary>
    IReadOnlyList<string> Generators { get; }

    /// <summary>Says whether the suite leaves the contender out of a case, whose data it could make.</summary>
    /// <param name="case">The case.</param>
    /// <returns>Whether the case is not to be given to it.</returns>
    bool LeavesOut(BenchmarkCase @case);

    /// <summary>Has the contender take a case once.</summary>
    /// <param name="case">The case.</param>
    /// <param name="minimumNanoseconds">How long it is to keep repeating the case, at the least.</param>
    /// <param name="cancellationToken">Stops the wait.</param>
    /// <returns>What it gave.</returns>
    /// <exception cref="BenchmarkException">The contender said the case failed, did not answer as a shim does, or did not answer in time.</exception>
    Task<CaseOutcome> RunAsync(BenchmarkCase @case, long minimumNanoseconds, CancellationToken cancellationToken);

    /// <summary>Has the contender work a case out once and give its result.</summary>
    /// <param name="case">The case.</param>
    /// <param name="cancellationToken">Stops the wait.</param>
    /// <returns>The values of its result, each as a double whatever the case's type.</returns>
    /// <exception cref="BenchmarkException">The contender gives no values, said the case failed, did not answer as a shim does, or did not answer in time.</exception>
    Task<IReadOnlyList<double>> GetValuesAsync(BenchmarkCase @case, CancellationToken cancellationToken);

    /// <summary>Gets a value indicating whether the contender promises how near its results are, and so answers <see cref="GetBoundsAsync"/>.</summary>
    bool GivesBounds { get; }

    /// <summary>Has the contender say what it promises of a case's result.</summary>
    /// <param name="case">The case.</param>
    /// <param name="cancellationToken">Stops the wait.</param>
    /// <returns>For each value of its result, how far from the exact one it may be at the most.</returns>
    /// <exception cref="BenchmarkException">The contender promises nothing, said the case failed, did not answer as a shim does, or did not answer in time.</exception>
    Task<IReadOnlyList<double>> GetBoundsAsync(BenchmarkCase @case, CancellationToken cancellationToken);
}
