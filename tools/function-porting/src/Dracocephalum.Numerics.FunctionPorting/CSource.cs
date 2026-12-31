using System.Text;
using System.Text.RegularExpressions;

namespace Dracocephalum.Numerics.FunctionPorting;

/// <summary>
/// Reads the tables and the named numbers out of a C source: every
/// <c>static const</c> that is given numbers where it is declared.
/// </summary>
internal static partial class CSource
{
    /// <summary>Reads every table and named number of a source.</summary>
    /// <param name="source">The source's text.</param>
    /// <returns>Each, in the order the source declares them.</returns>
    /// <exception cref="FormatException">A table's braces do not close.</exception>
    internal static IReadOnlyList<CTable> ReadTables(string source)
    {
        var text = BlankComments(source);
        var tables = new List<CTable>();
        foreach (Match match in Declaration().Matches(text))
        {
            var line = 1 + text.AsSpan(0, match.Index).Count('\n');
            var type = match.Groups["type"].Value;
            var name = match.Groups["name"].Value;
            var from = match.Index + match.Length;
            if (match.Groups["dimensions"].Length == 0)
            {
                // What is given in braces is no number: something of several
                // parts, which is told of and not read.
                if (text[from] == '{')
                {
                    tables.Add(new(name, type, line, 0, true, []));
                    continue;
                }

                // One number, or several names in one declaration, each with its own.
                var end = text.IndexOf(';', from);
                var declarators = SplitOutsideBrackets(text[from..end]);
                tables.Add(new(name, type, line, 0, true, [declarators[0]]));
                foreach (var declarator in declarators[1..])
                {
                    var parts = declarator.Split('=', 2, StringSplitOptions.TrimEntries);
                    if (parts.Length == 2)
                    {
                        tables.Add(new(parts[0], type, line, 0, true, [parts[1]]));
                    }
                }

                continue;
            }

            tables.Add(ReadInitializer(text, from, name, type, line));
        }

        return tables;
    }

    // The numbers between a table's braces, from the brace that opens
    // them. A group of braces inside is a row; a pair of round brackets,
    // as of a macro that makes one number of two, is kept as one.
    private static CTable ReadInitializer(string text, int from, string name, string type, int line)
    {
        var elements = new List<string>();
        var one = new StringBuilder();
        var (braces, rounds, rowWidth, inRow) = (0, 0, 0, 0);
        for (var index = from; index < text.Length; index++)
        {
            var c = text[index];
            switch (c)
            {
                case '{':
                    braces++;
                    inRow = 0;
                    continue;
                case '}' or ',' when rounds == 0:
                    if (one.ToString().Trim() is { Length: > 0 } element)
                    {
                        elements.Add(element);
                        inRow++;
                    }

                    one.Clear();
                    if (c == '}')
                    {
                        // The first row closed says how wide a row is.
                        rowWidth = braces > 1 && rowWidth == 0 ? inRow : rowWidth;
                        if (--braces == 0)
                        {
                            return new(name, type, line, rowWidth, false, elements);
                        }
                    }

                    continue;
                case '(':
                    rounds++;
                    break;
                case ')':
                    rounds--;
                    break;
            }

            one.Append(c);
        }

        throw new FormatException($"The braces of {name}, declared on line {line}, do not close.");
    }

    // The parts of a text between its commas, but for a comma inside
    // round brackets, which is a part of what is around it.
    private static List<string> SplitOutsideBrackets(string text)
    {
        var parts = new List<string>();
        var (rounds, start) = (0, 0);
        for (var index = 0; index <= text.Length; index++)
        {
            if (index == text.Length || (text[index] == ',' && rounds == 0))
            {
                parts.Add(text[start..index].Trim());
                start = index + 1;
            }
            else
            {
                rounds += text[index] switch { '(' => 1, ')' => -1, _ => 0 };
            }
        }

        return parts;
    }

    // The source with each remark made spaces, its line ends kept, so
    // that a place in what is left is the same place in the source.
    private static string BlankComments(string source) =>
        Comment().Replace(source, match => Regex.Replace(match.Value, "[^\n]", " "));

    [GeneratedRegex(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline)]
    private static partial Regex Comment();

    [GeneratedRegex(@"\bstatic\s+const\s+(?<type>\w+)\s+(?<name>\w+)\s*(?<dimensions>(?:\[[^\]]*\]\s*)*)=\s*", RegexOptions.Singleline)]
    private static partial Regex Declaration();
}
