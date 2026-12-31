using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// Writes a table of a C source as the C# a port holds it in: a span of
/// doubles or of whole numbers over data the compiler lays beside the
/// code, each number read from the source to the bit.
/// </summary>
internal static partial class CSharpTable
{
    // How many numbers go on a line where the source groups none.
    private const int LooseRowWidth = 4;

    private const string Indent = "        ";

    /// <summary>Writes a table, or a named number, as a member of a C# class.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The member; or, for a table of a type that is not taken or with a number that is not read, a remark that says so.</returns>
    internal static string Write(CTable table)
    {
        var where = string.Create(CultureInfo.InvariantCulture, $"{table.Name}, line {table.Line}");
        try
        {
            return WriteMember(table, where);
        }
        catch (FormatException unread)
        {
            // What the source works out, and does not write as a number,
            // is the porter's to write.
            return $"{Indent}// {where}: not taken. {unread.Message}\n";
        }
    }

    private static string WriteMember(CTable table, string where)
    {
        var name = char.ToUpperInvariant(table.Name.TrimStart('_')[0]) + table.Name.TrimStart('_')[1..];
        var (type, values, width) = table.ElementType switch
        {
            _ when table.IsSingle && table.Elements.Count == 0 => (string.Empty, [], 0),
            "double" => ("double", table.Elements.Select(element => CLiteral.WriteDouble(CLiteral.ReadDouble(element))).ToList(), table.RowWidth),
            "uint64_t" or "u64" => ("ulong", table.Elements.Select(element => WriteUInt64(CLiteral.ReadUInt64(element))).ToList(), table.RowWidth),
            "int64_t" or "i64" => WriteWhole<long>(table, "long"),
            "unsigned" or "uint32_t" or "u32" => WriteWhole<uint>(table, "uint"),
            "int" or "int32_t" or "i32" => WriteWhole<int>(table, "int"),
            "uint16_t" => WriteWhole<ushort>(table, "ushort"),
            "int16_t" => WriteWhole<short>(table, "short"),
            "uint8_t" => WriteWhole<byte>(table, "byte"),
            "int8_t" => WriteWhole<sbyte>(table, "sbyte"),

            // A number of 128 bits is two of 64, the lower first, a row each.
            "u128" => ("ulong", table.Elements.SelectMany(ReadHalves).Select(WriteUInt64).ToList(), 2),
            _ => (string.Empty, [], 0),
        };

        if (type.Length == 0)
        {
            return $"{Indent}// {where}: of {table.ElementType}, which is not taken.\n";
        }

        if (table.IsSingle)
        {
            return $"{Indent}// {where}.\n{Indent}private const {type} {name} = {values[0]};\n";
        }

        width = width == 0 ? LooseRowWidth : width;
        var text = new StringBuilder();
        text.Append(CultureInfo.InvariantCulture, $"{Indent}// {where}: {values.Count} numbers");
        text.Append(table.RowWidth > 0 ? string.Create(CultureInfo.InvariantCulture, $", {table.RowWidth} a row.\n") : ".\n");
        text.Append(CultureInfo.InvariantCulture, $"{Indent}private static ReadOnlySpan<{type}> {name} =>\n{Indent}[\n");
        foreach (var row in values.Chunk(width))
        {
            text.Append(CultureInfo.InvariantCulture, $"{Indent}    {string.Join(", ", row)},\n");
        }

        return text.Append(CultureInfo.InvariantCulture, $"{Indent}];\n").ToString();
    }

    // A table of whole numbers narrower than 64 bits or with a sign, each
    // written in decimal and held to be one its type holds.
    private static (string Type, List<string> Values, int Width) WriteWhole<T>(CTable table, string type)
        where T : IBinaryInteger<T>, IMinMaxValue<T> =>
        (type, table.Elements.Select(element => CLiteral.ReadWhole<T>(element).ToString(null, CultureInfo.InvariantCulture)).ToList(), table.RowWidth);

    private static string WriteUInt64(ulong value) => "0x" + value.ToString("X16", CultureInfo.InvariantCulture);

    // The two halves of a number of 128 bits, the lower first, from the
    // macro the source makes one with: U128(lower, upper).
    private static IEnumerable<ulong> ReadHalves(string element)
    {
        var match = Halves().Match(element);
        if (!match.Success)
        {
            throw new FormatException($"'{element}' is not a number of 128 bits as the source makes one, U128(lower, upper).");
        }

        return [CLiteral.ReadUInt64(match.Groups[1].Value), CLiteral.ReadUInt64(match.Groups[2].Value)];
    }

    [GeneratedRegex(@"^U128\s*\(\s*(\w+)\s*,\s*(\w+)\s*\)$")]
    private static partial Regex Halves();
}
