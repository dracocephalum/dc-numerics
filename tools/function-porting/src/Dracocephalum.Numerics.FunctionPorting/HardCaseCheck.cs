using System.Buffers.Binary;

namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// Holds a ported function against what its original gives, case by case
/// and to the bit. The cases are a file the original wrote: for each, the
/// numbers taken and then the numbers given, each as the eight bytes of a
/// double with the least significant first.
/// </summary>
internal static class HardCaseCheck
{
    // How many differing cases are told by their numbers; the rest are counted.
    private const int ToldCount = 5;

    /// <summary>Holds a function against its original's cases.</summary>
    /// <param name="function">The function.</param>
    /// <param name="cases">The cases, as the original wrote them.</param>
    /// <returns>How many cases there were and how many differ.</returns>
    /// <exception cref="InvalidDataException">The cases are not a whole number of cases of this function.</exception>
    internal static HardCaseResult Compare(PortedFunction function, ReadOnlySpan<byte> cases)
    {
        var width = (function.InputCount + function.OutputCount) * sizeof(double);
        if (cases.Length % width != 0)
        {
            throw new InvalidDataException($"The cases of {function.OriginalName} are {cases.Length} bytes, which is no whole number of cases of {width} bytes.");
        }

        Span<double> inputs = stackalloc double[function.InputCount];
        Span<double> outputs = stackalloc double[function.OutputCount];
        var differing = 0;
        var first = new List<string>();
        for (var offset = 0; offset < cases.Length; offset += width)
        {
            for (var index = 0; index < inputs.Length; index++)
            {
                inputs[index] = BinaryPrimitives.ReadDoubleLittleEndian(cases[(offset + (index * sizeof(double)))..]);
            }

            function.Evaluate(inputs, outputs);
            var expected = cases.Slice(offset + (inputs.Length * sizeof(double)), outputs.Length * sizeof(double));
            var isSame = true;
            for (var index = 0; index < outputs.Length; index++)
            {
                // By the bits, so that a value that is no number, and the
                // sign of nothing, are held as any other. The sign of a
                // value that is no number is left out: where the original
                // divides nothing by nothing the processor sets it, one
                // way on x64 and the other on Arm, and the library gives
                // one on both.
                var given = BitConverter.DoubleToUInt64Bits(outputs[index]);
                var held = BinaryPrimitives.ReadUInt64LittleEndian(expected[(index * sizeof(double))..]);
                isSame &= given == held || (double.IsNaN(outputs[index]) && given << 1 == held << 1);
            }

            if (!isSame && differing++ < ToldCount)
            {
                first.Add(string.Join(' ', inputs.ToArray().Select(input => BitConverter.DoubleToUInt64Bits(input).ToString("x16", System.Globalization.CultureInfo.InvariantCulture))));
            }
        }

        return new(cases.Length / width, differing, first);
    }
}
