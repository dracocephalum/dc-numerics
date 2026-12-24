using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dracocephalum.Numerics.Benchmarking;

/// <summary>How the driver reads and writes JSON: one definition, which nothing serializes without.</summary>
internal static class BenchmarkJson
{
    /// <summary>Gets the options every file of the driver's is read and written with.</summary>
    public static JsonSerializerOptions Default { get; } = Configure(new JsonSerializerOptions());

    /// <summary>
    /// Gets the options a file a person reads is written with: the same,
    /// indented. A run's file is opened by whoever took it.
    /// </summary>
    public static JsonSerializerOptions Indented { get; } = new(Default) { WriteIndented = true };

    /// <summary>Sets options to the driver's.</summary>
    /// <param name="options">The options to set.</param>
    /// <returns>The same options.</returns>
    public static JsonSerializerOptions Configure(JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PropertyNameCaseInsensitive = true;

        // A measurement that failed has no number where its distance would
        // be, and a run is written all the same: such a value is a word.
        options.NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals;
        options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

        // A suite's file is written by hand, with a note beside a
        // contender's flags and a comma after the last of a list.
        options.ReadCommentHandling = JsonCommentHandling.Skip;
        options.AllowTrailingCommas = true;
        if (!options.Converters.OfType<JsonStringEnumConverter>().Any())
        {
            options.Converters.Add(new JsonStringEnumConverter());
        }

        return options;
    }
}
