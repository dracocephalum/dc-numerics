using System.Buffers.Binary;

namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// Holds a ported function against another library's over numbers of
/// every kind, many more than a file could hold: both work the function
/// out of the numbers <see cref="SpreadNumbers"/> makes, block by block,
/// and what is compared is a fingerprint of each block's results. The
/// other's fingerprints are a file <c>native/spread.c</c> wrote: for each
/// kind in turn, each block's as eight bytes with the least significant
/// first.
/// </summary>
/// <remarks>
/// Two routines that each round correctly give one result, so a block
/// that differs holds a number one of them has wrong.
/// </remarks>
internal static class SpreadCheck
{
    // How many differing blocks are told by their place; the rest are counted.
    private const int ToldCount = 5;

    /// <summary>Holds a function against another's fingerprints.</summary>
    /// <param name="function">The function, of one number.</param>
    /// <param name="fingerprints">The other's fingerprints, as it wrote them.</param>
    /// <returns>How many blocks there were and which differ.</returns>
    /// <exception cref="InvalidDataException">The fingerprints are not a whole number of blocks of every kind.</exception>
    internal static SpreadResult Compare(PortedFunction function, ReadOnlySpan<byte> fingerprints)
    {
        var kinds = SpreadNumbers.Kinds.Count;
        if (fingerprints.Length == 0 || fingerprints.Length % (kinds * sizeof(ulong)) != 0)
        {
            throw new InvalidDataException($"The fingerprints of {function.OriginalName} are {fingerprints.Length} bytes, which is no whole number of blocks of each of {kinds} kinds.");
        }

        var blocks = fingerprints.Length / (kinds * sizeof(ulong));
        var expected = new ulong[kinds * blocks];
        for (var index = 0; index < expected.Length; index++)
        {
            expected[index] = BinaryPrimitives.ReadUInt64LittleEndian(fingerprints[(index * sizeof(ulong))..]);
        }

        // Each block stands alone, so they are worked out side by side.
        var isDiffering = new bool[expected.Length];
        Parallel.For(0, expected.Length, index => isDiffering[index] = GiveFingerprint(function, index / blocks, index % blocks) != expected[index]);

        var differing = Enumerable.Range(0, expected.Length).Where(index => isDiffering[index]).ToList();
        return new(
            blocks,
            (long)expected.Length * SpreadNumbers.BlockSize,
            differing.Count,
            [.. differing.Take(ToldCount).Select(index => $"{SpreadNumbers.Kinds[index / blocks]}, block {index % blocks}")]);
    }

    /// <summary>Gives the fingerprint of what a function gives of one block's numbers.</summary>
    /// <param name="function">The function, of one number.</param>
    /// <param name="kind">The kind of the block's numbers.</param>
    /// <param name="block">The block, counted from nothing.</param>
    /// <returns>The fingerprint: every result's bits taken in, in turn.</returns>
    internal static ulong GiveFingerprint(PortedFunction function, int kind, int block)
    {
        Span<double> input = stackalloc double[1];
        Span<double> outputs = stackalloc double[function.OutputCount];
        var state = SpreadNumbers.Seed(kind, block);
        var fingerprint = 0UL;
        for (var index = 0; index < SpreadNumbers.BlockSize; index++)
        {
            input[0] = SpreadNumbers.Make(kind, SpreadNumbers.Draw(ref state));
            function.Evaluate(input, outputs);
            foreach (var output in outputs)
            {
                // A value that is no number is taken in as one value,
                // whatever its bits: where the original divides nothing
                // by nothing the processor sets its sign, one way on x64
                // and the other on Arm, and the library gives one on both.
                var bits = double.IsNaN(output) ? 0x7ff8000000000000UL : BitConverter.DoubleToUInt64Bits(output);
                fingerprint = (fingerprint ^ bits) * 0x9E3779B97F4A7C15;
            }
        }

        return fingerprint;
    }
}
