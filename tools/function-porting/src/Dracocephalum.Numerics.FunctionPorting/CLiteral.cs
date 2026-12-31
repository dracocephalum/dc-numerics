using System.Globalization;
using System.Numerics;

namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// A number as a C source writes it, read to the bit and written as C#
/// writes it: a double in hexadecimal or in decimal, or a whole number
/// with the letters C puts after one.
/// </summary>
internal static class CLiteral
{
    /// <summary>Reads a double as C writes it.</summary>
    /// <param name="text">The literal: hexadecimal, as <c>-0x1.8p-3</c>, or decimal.</param>
    /// <returns>The double.</returns>
    /// <exception cref="FormatException">The text is no literal of a double, or names a number a double cannot hold to the bit.</exception>
    internal static double ReadDouble(string text)
    {
        var body = text.Trim();
        var isNegative = body.StartsWith('-');
        body = body.TrimStart('+', '-');
        if (!body.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            // A decimal literal is rounded by whoever reads it, and every
            // reader that follows the standard rounds it the same way.
            return double.Parse(text.Trim().TrimEnd('f', 'F', 'l', 'L'), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        var at = body.IndexOfAny(['p', 'P']);
        if (at < 0)
        {
            throw new FormatException($"'{text}' is a hexadecimal number with no exponent, so no double.");
        }

        var digits = body[2..at];
        var point = digits.IndexOf('.', StringComparison.Ordinal);
        var fractionDigits = point < 0 ? 0 : digits.Length - point - 1;
        var mantissa = BigInteger.Parse("0" + digits.Replace(".", string.Empty, StringComparison.Ordinal), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var exponent = int.Parse(body[(at + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture) - (4 * fractionDigits);

        // Bits below the lowest that is set are nothing, and are moved
        // into the exponent so that what is left is held in full.
        while (!mantissa.IsZero && mantissa.IsEven)
        {
            mantissa >>= 1;
            exponent++;
        }

        if (mantissa.GetBitLength() > 53)
        {
            throw new FormatException($"'{text}' has more bits than a double holds.");
        }

        var value = Math.ScaleB((double)mantissa, exponent);
        if (double.IsInfinity(value) || Math.ScaleB(value, -exponent) != (double)mantissa)
        {
            throw new FormatException($"'{text}' is beyond what a double holds to the bit.");
        }

        return isNegative ? -value : value;
    }

    /// <summary>Reads a whole number of 64 bits as C writes it.</summary>
    /// <param name="text">The literal, in hexadecimal or in decimal, with or without the letters C puts after one.</param>
    /// <returns>The number.</returns>
    /// <exception cref="FormatException">The text is no whole number of 64 bits.</exception>
    internal static ulong ReadUInt64(string text)
    {
        var body = text.Trim().TrimEnd('u', 'U', 'l', 'L');
        return body.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            ? ulong.Parse(body[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture)
            : ulong.Parse(body, NumberStyles.None, CultureInfo.InvariantCulture);
    }

    /// <summary>Reads a whole number of a type as C writes it.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="text">The literal, in hexadecimal or in decimal, with or without a sign and the letters C puts after one.</param>
    /// <returns>The number.</returns>
    /// <exception cref="FormatException">The text is no whole number, or is one the type does not hold.</exception>
    internal static T ReadWhole<T>(string text)
        where T : IBinaryInteger<T>, IMinMaxValue<T>
    {
        var body = text.Trim().TrimEnd('u', 'U', 'l', 'L');
        var isNegative = body.StartsWith('-');
        body = body.TrimStart('+', '-');
        var isRead = body.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            ? Int128.TryParse("0" + body[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value)
            : Int128.TryParse(body, NumberStyles.None, CultureInfo.InvariantCulture, out value);
        value = isNegative ? -value : value;
        if (!isRead || value < Int128.CreateChecked(T.MinValue) || value > Int128.CreateChecked(T.MaxValue))
        {
            throw new FormatException($"'{text}' is no whole number of the type {typeof(T).Name}.");
        }

        return T.CreateChecked(value);
    }

    /// <summary>Writes a double as C# reads it back to the same bits.</summary>
    /// <param name="value">The double.</param>
    /// <returns>The shortest decimal that reads back to it, written as a double.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is no number or is beyond every number, which no literal is.</exception>
    internal static string WriteDouble(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "No literal is of a value that is no number or is beyond every number.");
        }

        var text = value.ToString("R", CultureInfo.InvariantCulture);
        if (!text.Contains('.', StringComparison.Ordinal) && !text.Contains('E', StringComparison.Ordinal))
        {
            text += ".0";
        }

        // Held here and not trusted: a table with one bit wrong is a
        // function that is wrong for a few numbers in millions.
        if (BitConverter.DoubleToUInt64Bits(double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture)) != BitConverter.DoubleToUInt64Bits(value))
        {
            throw new InvalidOperationException($"'{text}' does not read back to the bits it was written of.");
        }

        return text;
    }
}
