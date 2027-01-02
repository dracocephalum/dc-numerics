using System.Buffers.Binary;

namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// Holds a port of single precision against another library's function
/// on every number of single precision there is, four thousand million
/// of them: too many to pass between the two, so each side takes them in
/// the order of their bits and what is compared is a fingerprint of each
/// block of 65,536 that follow on. The other's fingerprints are a file
/// <c>native/every.c</c> wrote, eight bytes a block, the least
/// significant first.
/// </summary>
internal static class EveryNumberCheck
{
    /// <summary>How many blocks the numbers of single precision are.</summary>
    internal const int BlockCount = 65536;

    // How many differing blocks are told; the rest are counted.
    private const int ToldCount = 5;

    /// <summary>Holds a function against another's fingerprints.</summary>
    /// <param name="function">The function.</param>
    /// <param name="fingerprints">The other's fingerprints, as it wrote them.</param>
    /// <returns>How many blocks there were and how many differ.</returns>
    /// <exception cref="InvalidDataException">The fingerprints are not one of each block.</exception>
    internal static EveryNumberResult Compare(PortedSingleFunction function, ReadOnlySpan<byte> fingerprints)
    {
        if (fingerprints.Length != BlockCount * sizeof(ulong))
        {
            throw new InvalidDataException($"The fingerprints of {function.OriginalName} are {fingerprints.Length} bytes, which is not one of each of {BlockCount} blocks.");
        }

        var expected = new ulong[BlockCount];
        for (var block = 0; block < BlockCount; block++)
        {
            expected[block] = BinaryPrimitives.ReadUInt64LittleEndian(fingerprints[(block * sizeof(ulong))..]);
        }

        return CompareBlocks(function, expected);
    }

    /// <summary>Holds a function against the fingerprints of the first blocks.</summary>
    /// <param name="function">The function.</param>
    /// <param name="expected">The other's fingerprint of each block from the first on.</param>
    /// <returns>How many blocks there were and how many differ.</returns>
    internal static EveryNumberResult CompareBlocks(PortedSingleFunction function, ulong[] expected)
    {
        var isDiffering = new bool[expected.Length];
        Parallel.For(0, expected.Length, block => isDiffering[block] = GiveFingerprint(function, block) != expected[block]);
        var differing = Enumerable.Range(0, expected.Length).Where(block => isDiffering[block]).ToList();
        return new(expected.Length, differing.Count, [.. differing.Take(ToldCount).Select(block => block.ToString("x4", System.Globalization.CultureInfo.InvariantCulture))]);
    }

    /// <summary>Gives the fingerprint of what a function gives of one block's numbers.</summary>
    /// <param name="function">The function.</param>
    /// <param name="block">Which block: the upper half of the bits of each of its numbers.</param>
    /// <returns>The fingerprint: every result's bits taken in, in turn.</returns>
    internal static ulong GiveFingerprint(PortedSingleFunction function, int block)
    {
        var fingerprint = 0UL;
        for (var low = 0u; low < 65536; low++)
        {
            var x = BitConverter.UInt32BitsToSingle(((uint)block << 16) | low);
            fingerprint = TakeIn(fingerprint, function.Evaluate(x));

            // A function that gives two results has both taken in, the
            // first before the second.
            if (function.EvaluateSecond is { } second)
            {
                fingerprint = TakeIn(fingerprint, second(x));
            }
        }

        return fingerprint;
    }

    private static ulong TakeIn(ulong fingerprint, float value)
    {
        var result = BitConverter.SingleToUInt32Bits(value);

        // A value that is no number is taken in as one value, whatever
        // its bits: the processor sets its sign where the original
        // divides nothing by nothing.
        if (result << 1 > 0xffu << 24)
        {
            result = 0x7fc00000u;
        }

        return (fingerprint ^ result) * 0x9E3779B97F4A7C15;
    }
}
