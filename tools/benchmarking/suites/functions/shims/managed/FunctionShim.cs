namespace Dracocephalum.Numerics.Benchmarking.Shims.Functions;

/// <summary>
/// The shim of the suite <c>functions</c> for what is written in C#: it
/// makes a case's numbers, times a contender's function over them, and
/// gives the checksums of the numbers and of what the function gave.
/// </summary>
/// <remarks>
/// A case is a function, its kind; how many numbers; and the whole
/// numbers they lie between. The numbers are the driver's generator's,
/// spread evenly between the two, and one repetition works the function
/// out of each of them once, as the shim written in C does.
/// </remarks>
internal static class FunctionShim
{
    // The most numbers a case may be of: what is timed is a function, and
    // no more numbers than a processor's nearest cache holds say more.
    private const long MostNumbers = 1_000_000;
    private const double QuarterTurn = 1.5707963267948966;

    /// <summary>Takes cases until it is told to quit or its input ends.</summary>
    /// <typeparam name="TFunctions">The contender.</typeparam>
    /// <param name="input">Where the driver's lines come from.</param>
    /// <param name="output">Where the answers go.</param>
    /// <returns>Zero.</returns>
    public static int Run<TFunctions>(TextReader input, TextWriter output)
        where TFunctions : struct, IFunctions =>
        Shim.Run(input, output, ["lehmer"], Take<TFunctions>, asked => Evaluate<TFunctions>(asked).Outputs);

    private static ShimResult Take<TFunctions>(ShimCase asked)
        where TFunctions : struct, IFunctions
    {
        var (inputs, outputs) = Evaluate<TFunctions>(asked);
        var (nanoseconds, repetitions) = Shim.TimeFastestBatch(asked.MinimumNanoseconds, turns =>
        {
            for (long turn = 0; turn < turns; turn++)
            {
                Evaluate<TFunctions>(asked.Kind, inputs, outputs);
            }
        });

        var (ofInputs, ofOutputs) = (default(BitChecksum), default(BitChecksum));
        foreach (var input in inputs)
        {
            ofInputs.Take(input);
        }

        foreach (var output in outputs)
        {
            ofOutputs.Take(output);
        }

        return new(nanoseconds, repetitions, ofInputs.ToString(), ofOutputs.ToString());
    }

    // A case's numbers, and the function of each worked out once.
    private static (double[] Inputs, double[] Outputs) Evaluate<TFunctions>(ShimCase asked)
        where TFunctions : struct, IFunctions
    {
        if (asked.Type != "double" || asked.Kind is not ("sin" or "cos" or "sincos" or "gamma" or "lgamma" or "erf" or "erfc"))
        {
            throw new ShimException("the function is not one this shim has");
        }

        var isInQuarterTurns = asked.Parameters is [_, _, _, 1];
        var isInPowersOfTwo = asked.Parameters is [_, >= -1000, <= 1000, 2];
        var isNextToQuarterTurns = asked.Parameters is [_, _, _, 3];
        var isWhole = asked.Parameters is [_, _, _, 4];
        var isNextToWhole = asked.Parameters is [_, _, _, 5];
        var isNextToNoughts = asked.Parameters is [_, >= 0, _, 6];
        if (asked.Parameters is not [var count and >= 1 and <= MostNumbers, var low, var high, ..] || asked.Parameters.Count != (isInQuarterTurns || isInPowersOfTwo || isNextToQuarterTurns || isWhole || isNextToWhole || isNextToNoughts ? 4 : 3) || high <= low)
        {
            throw new ShimException("a case is some numbers, a million at the most, between a lower and a higher, and after them a one where they count quarter turns, a two where they count powers of two, a three where the numbers are next to quarter turns, a four where they are whole, a five where they are next to whole ones, or a six where they are next to the noughts of the logarithm of the gamma function below nothing");
        }

        var generator = new LehmerGenerator(asked.Seed);
        var inputs = new double[count];
        for (var index = 0; index < inputs.Length; index++)
        {
            // Each step rounded as it is written, which the shim in C is
            // held to as well, so that the numbers are the same bits.
            var scaled = (generator.Draw(isWide: false) + 0.5) * (high - low);

            // In quarter turns, the whole number of them the draw falls
            // on: the double nearest that multiple of pi over two, of
            // which the sine or the cosine is next to nothing.
            // In powers of two, a number of the size the draw falls on,
            // as far into that size as the draw is past a whole one, of
            // either sign in turn: sizes spread evenly, where numbers
            // spread evenly are nearly all of the largest size.
            var whole = (long)scaled;
            if (isInQuarterTurns)
            {
                inputs[index] = (low + whole) * QuarterTurn;
            }
            else if (isNextToQuarterTurns)
            {
                // Next to a quarter turn: away from it by a size that
                // goes from two to the minus 10th down to two to the
                // minus 40th from one number to the next and round again,
                // either side in turn, as a search closing on it is.
                var away = Math.ScaleB(1.0 + (scaled - whole), -10 - (index % 31));
                var turn = (low + whole) * QuarterTurn;
                inputs[index] = (index & 1) == 0 ? turn + away : turn - away;
            }
            else if (isInPowersOfTwo)
            {
                var part = scaled - whole;
                inputs[index] = Math.ScaleB((index & 1) == 0 ? 1.0 + part : -1.0 - part, (int)(low + whole));
            }
            else if (isNextToNoughts)
            {
                // Next to the nought the draw falls on, of the seventeen
                // the logarithm of the gamma function has between minus
                // two and minus ten and a half: away from it by a size
                // that goes from two to the minus 8th down to two to the
                // minus 47th and round again, either side in turn.
                var away = Math.ScaleB(1.0 + (scaled - whole), -8 - (index % 40));
                var nought = NoughtsBelowNothing[(int)((low + whole) % 17)];
                inputs[index] = (index & 1) == 0 ? nought + away : nought - away;
            }
            else if (isNextToWhole)
            {
                // Next to the whole number the draw falls on: away from
                // it by a size that goes from two to the minus 3rd down
                // to two to the minus 50th and round again, either side
                // in turn, as a number next to a nought of a function is.
                var away = Math.ScaleB(1.0 + (scaled - whole), -3 - (index % 48));
                inputs[index] = (index & 1) == 0 ? (low + whole) + away : (low + whole) - away;
            }
            else if (isWhole)
            {
                // The whole number the draw falls on, as a program that
                // asks for the product of the whole numbers below one.
                inputs[index] = low + whole;
            }
            else
            {
                inputs[index] = low + scaled;
            }
        }

        var outputs = new double[asked.Kind == "sincos" ? 2 * count : count];
        Evaluate<TFunctions>(asked.Kind, inputs, outputs);
        return (inputs, outputs);
    }

    // The doubles nearest the seventeen noughts the logarithm of the gamma
    // function has between minus two and minus ten and a half.
    private static ReadOnlySpan<double> NoughtsBelowNothing =>
    [
        -2.4570247382208006, -2.7476826467274127, -3.14358088834998, -3.955294284858598,
        -4.039361839740537, -4.991544640560048, -5.0082181683225935, -5.998607480080875,
        -6.001385294453155, -6.999801507890638, -7.000198333407325, -7.999975197095821,
        -8.000024800270682, -8.999997244250977, -9.000002755714823, -9.99999972442663,
        -10.000000275573013,
    ];

    // The function of each number, each result kept.
    private static void Evaluate<TFunctions>(string kind, double[] inputs, double[] outputs)
        where TFunctions : struct, IFunctions
    {
        switch (kind)
        {
            case "sin":
                TFunctions.Sin(inputs, outputs);
                break;
            case "cos":
                TFunctions.Cos(inputs, outputs);
                break;
            case "gamma":
                TFunctions.Gamma(inputs, outputs);
                break;
            case "lgamma":
                TFunctions.LogGamma(inputs, outputs);
                break;
            case "erf":
                TFunctions.Erf(inputs, outputs);
                break;
            case "erfc":
                TFunctions.Erfc(inputs, outputs);
                break;
            default:
                TFunctions.SinCos(inputs, outputs);
                break;
        }
    }
}
