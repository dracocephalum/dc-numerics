using System.Globalization;

namespace Dracocephalum.Numerics.Benchmarking;

/// <summary>Writes what a run found as a table a person reads: a line for each case, a column for each contender.</summary>
internal static class ReportWriter
{
    /// <summary>Writes the table.</summary>
    /// <param name="output">Where it is written.</param>
    /// <param name="record">The run.</param>
    public static void Write(TextWriter output, RunRecord record)
    {
        if (record.Measurements.Count > 0)
        {
            WriteTimes(output, record);
            WriteScans(output, record);
        }

        if (record.Nearness is { Count: > 0 } nearness)
        {
            if (record.Measurements.Count > 0)
            {
                output.WriteLine();
            }

            WriteNearness(output, record, nearness);
        }
    }

    // How near each contender came: a line for each case, and for each
    // contender how far its worst value and its mean are from the one
    // correctly rounded, in steps of the type, and how many of a
    // hundred are that one.
    private static void WriteNearness(TextWriter output, RunRecord record, IReadOnlyList<NearnessMeasurement> nearness)
    {
        var contenders = nearness.Select(measurement => measurement.Contender).Distinct().Order(StringComparer.Ordinal).ToArray();
        var cases = nearness.Select(measurement => measurement.Case).Distinct().ToArray();
        var width = Math.Max(4, cases.Max(name => name.Length));
        output.WriteLine($"{record.Suite}, preset {record.Preset}: how far each contender's values are from the ones correctly rounded, in steps of the type:");
        output.WriteLine("the farthest, the mean, and how many of a hundred are the very one.");
        output.WriteLine();
        output.Write("case".PadRight(width));
        foreach (var contender in contenders)
        {
            output.Write("  " + contender.PadLeft(24));
        }

        output.WriteLine();
        foreach (var @case in cases)
        {
            output.Write(@case.PadRight(width));
            foreach (var contender in contenders)
            {
                output.Write("  " + FormatNearness(nearness.FirstOrDefault(each => each.Case == @case && each.Contender == contender)).PadLeft(24));
            }

            output.WriteLine();
        }

        output.WriteLine();
        foreach (var failure in nearness.Where(measurement => measurement.Failure is not null).DistinctBy(measurement => (measurement.Contender, measurement.Failure)))
        {
            output.WriteLine($"  {failure.Contender}, {failure.Case}: {failure.Failure}");
        }

        WriteRoundings(output, nearness, contenders, cases, width);
        WriteBounds(output, nearness, cases, width);
    }

    // Every contender's farthest value in roundings, where the referee
    // says what one costs: the measure a ceiling is counted in, so that
    // one that promises none can be read beside one that does.
    private static void WriteRoundings(TextWriter output, IReadOnlyList<NearnessMeasurement> nearness, string[] contenders, string[] cases, int width)
    {
        if (!nearness.Any(measurement => measurement.MostRoundings is not null))
        {
            return;
        }

        output.WriteLine("The farthest value of each, counted in roundings: its distance from the exact one over half a unit of the type,");
        output.WriteLine("of the sum of the sizes of what was summed. A sum rounded once stays within 1; a chain of n roundings within n.");
        output.WriteLine();
        output.Write("case".PadRight(width));
        foreach (var contender in contenders)
        {
            output.Write("  " + contender.PadLeft(18));
        }

        output.WriteLine();
        foreach (var @case in cases)
        {
            output.Write(@case.PadRight(width));
            foreach (var contender in contenders)
            {
                var roundings = nearness.FirstOrDefault(each => each.Case == @case && each.Contender == contender)?.MostRoundings;
                output.Write("  " + (roundings is { } most ? most.ToString(most < 100 ? "0.##" : "0.#e0", CultureInfo.InvariantCulture) : "-").PadLeft(18));
            }

            output.WriteLine();
        }

        output.WriteLine();
    }

    // Of the contenders that promise how near they come: how much of the
    // promise the farthest value of each case used, and where one broke it.
    private static void WriteBounds(TextWriter output, IReadOnlyList<NearnessMeasurement> nearness, string[] cases, int width)
    {
        var promising = nearness.Where(measurement => measurement.MostOfBound is not null).Select(measurement => measurement.Contender).Distinct().Order(StringComparer.Ordinal).ToArray();
        if (promising.Length == 0)
        {
            return;
        }

        output.WriteLine("What each contender that promises a ceiling used of it: its farthest value's distance from the exact one,");
        output.WriteLine("over the most it promised. Past 1 it broke the promise, and the run fails.");
        output.WriteLine();
        output.Write("case".PadRight(width));
        foreach (var contender in promising)
        {
            output.Write("  " + contender.PadLeft(18));
        }

        output.WriteLine();
        foreach (var @case in cases)
        {
            output.Write(@case.PadRight(width));
            foreach (var contender in promising)
            {
                var measurement = nearness.FirstOrDefault(each => each.Case == @case && each.Contender == contender);
                output.Write("  " + (measurement?.MostOfBound is { } used ? used.ToString(used < 100 ? "0.###" : "0.#e0", CultureInfo.InvariantCulture) + (measurement.PastBound > 0 ? "!" : string.Empty) : "-").PadLeft(18));
            }

            output.WriteLine();
        }

        output.WriteLine();
        foreach (var broken in nearness.Where(measurement => measurement.PastBound > 0))
        {
            output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  {broken.Contender}, {broken.Case}: {broken.PastBound} of {broken.Count} values are farther from the exact ones than it promised."));
        }
    }

    // What the scans show: where a contender's own time stands out from
    // its times of the cases either side, and where its bits change.
    private static void WriteScans(TextWriter output, RunRecord record)
    {
        if (!record.Cases.Any(@case => @case.Scan is not null))
        {
            return;
        }

        var findings = ScanAnalyzer.Analyze(record.Cases, record.Measurements, record.Reference);
        output.WriteLine();
        output.WriteLine("Along the scans: a contender's own time of a case over the mean of its times of the cases either side,");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"within a round, where it is {ScanAnalyzer.StandsOutFrom:F2} or more or {1 / ScanAnalyzer.StandsOutFrom:F2} or less; and where its bits change."));
        if (findings.Count == 0)
        {
            output.WriteLine("  Nothing stands out, and no contender's bits change.");
            return;
        }

        foreach (var ofScan in findings.GroupBy(finding => finding.Scan))
        {
            output.WriteLine($"  {ofScan.Key}");
            foreach (var ofContender in ofScan.GroupBy(finding => finding.Contender))
            {
                var parts = ofContender.Select(finding => finding.HasTheReferenceResult switch
                {
                    null => string.Create(CultureInfo.InvariantCulture, $"{GetLast(finding.Case)} {finding.AgainstNeighbours:F2}"),
                    true => $"{record.Reference}'s bits again from {GetLast(finding.Case)}",
                    false => $"other bits than {record.Reference}'s from {GetLast(finding.Case)}",
                });
                output.WriteLine($"    {ofContender.Key}: {string.Join("; ", parts)}");
            }
        }
    }

    // A case's name without its set and type, which its scan's line has.
    private static string GetLast(string @case) => @case[(@case.LastIndexOf('/') + 1)..];

    private static string FormatNearness(NearnessMeasurement? measurement)
    {
        if (measurement is null)
        {
            return "-";
        }

        if (measurement.Failure is not null || measurement.Count == 0)
        {
            return "x";
        }

        var wrong = measurement.Wrong == 0 ? string.Empty : string.Create(CultureInfo.InvariantCulture, $" {measurement.Wrong}!");
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{FormatSteps(measurement.MostSteps)} {FormatSteps(measurement.MeanSteps)} {100.0 * measurement.Exact / measurement.Count:F0}%{wrong}");
    }

    private static string FormatSteps(double steps) =>
        double.IsNaN(steps) ? "-" : steps.ToString(steps < 100 ? "0.##" : "0.#e0", CultureInfo.InvariantCulture);

    private static void WriteTimes(TextWriter output, RunRecord record)
    {
        var control = record.Reference + BenchmarkRunner.ControlSuffix;
        var summaries = RunSummarizer.Summarize(record.Measurements, record.Reference);

        // By name, so that two runs have their columns alike: the order the
        // contenders were taken in is drawn afresh in every run.
        var contenders = summaries.Select(summary => summary.Contender).Distinct().Where(name => name != control).Order(StringComparer.Ordinal).ToArray();
        var cases = record.Cases.Where(@case => @case.Measure == CaseMeasure.Time).Select(@case => @case.Id).ToArray();
        var width = Math.Max(4, cases.Length == 0 ? 0 : cases.Max(name => name.Length));

        output.WriteLine($"{record.Suite}, preset {record.Preset}: each contender's time over that of {record.Reference}, the median of the rounds and their range.");
        output.WriteLine($"{record.Machine.Processor}, {record.Machine.Architecture}, {record.Machine.System}");
        if (record.MeasuredOn is { Processor: { } processor } on)
        {
            var ofCore = on.ProcessorsOfCore.Count > 1 ? $", whose core has {string.Join(" and ", on.ProcessorsOfCore)}" : string.Empty;
            output.WriteLine($"Every contender on processor {processor}{ofCore}; the driver {(on.IsDriverKeptOff ? "kept off that core" : "wherever the system put it")}.");
        }

        output.WriteLine();
        output.Write("case".PadRight(width));
        output.Write("  " + $"{record.Reference}, ns".PadLeft(16));
        foreach (var contender in contenders)
        {
            output.Write("  " + contender.PadLeft(24));
        }

        output.WriteLine();
        var hasMarks = false;
        foreach (var @case in cases)
        {
            output.Write(@case.PadRight(width));
            var ofReference = record.Measurements
                .Where(measurement => measurement.Case == @case && measurement.Contender == record.Reference && measurement.Outcome is not null)
                .Select(measurement => measurement.Outcome?.NanosecondsEach ?? double.NaN)
                .DefaultIfEmpty(double.NaN)
                .Min();
            output.Write("  " + FormatNanoseconds(ofReference).PadLeft(16));
            foreach (var contender in contenders)
            {
                var summary = summaries.FirstOrDefault(each => each.Case == @case && each.Contender == contender);
                output.Write("  " + FormatSummary(summary, ref hasMarks).PadLeft(24));
            }

            output.WriteLine();
        }

        output.WriteLine();
        if (hasMarks)
        {
            output.WriteLine("  ~ its result has other bits than the reference's    ! its data was not the reference's    x it failed");
        }

        var setAside = summaries.Where(summary => summary.Contender != control).GroupBy(summary => summary.Case).Sum(ofCase => ofCase.Max(summary => summary.DisturbedRounds));
        if (setAside > 0)
        {
            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"  {setAside} rounds of cases were set aside: a contender took {RunSummarizer.DisturbedBy:0.#} times its median of the case and more, which is the machine's doing."));
        }

        if (record.HasRunOutOfTime)
        {
            output.WriteLine("  The run's time ran out before its rounds did: the later cases have fewer rounds, or none.");
        }

        WriteControl(output, [.. summaries.Where(summary => summary.Contender == control && summary.Rounds > 0)], record.Reference);
        foreach (var failure in summaries.Where(summary => summary.Failure is not null))
        {
            output.WriteLine($"  {failure.Contender}, {failure.Case}: {failure.Failure}");
        }
    }

    // The reference against itself: what the run can tell apart.
    private static void WriteControl(TextWriter output, IReadOnlyList<CaseSummary> ofControl, string reference)
    {
        if (ofControl.Count == 0)
        {
            output.WriteLine($"  {reference} was not run against itself, so nothing says how small a difference this run can tell.");
            return;
        }

        var least = ofControl.Min(summary => summary.Ratio);
        var most = ofControl.Max(summary => summary.Ratio);
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"  {reference} against itself: {least:F2} to {most:F2} over the cases. A difference no larger says nothing."));
    }

    private static string FormatSummary(CaseSummary? summary, ref bool hasMarks)
    {
        if (summary is null)
        {
            return "-";
        }

        if (summary.Rounds == 0)
        {
            hasMarks = true;
            return "x";
        }

        var marks = (summary.HasTheReferenceResult ? string.Empty : "~") + (summary.HasTheReferenceData ? string.Empty : "!") + (summary.Failure is null ? string.Empty : "x");
        hasMarks |= marks.Length > 0;
        return string.Create(CultureInfo.InvariantCulture, $"{summary.Ratio:F2} [{summary.Least:F2}-{summary.Most:F2}]{marks}");
    }

    private static string FormatNanoseconds(double nanoseconds) =>
        double.IsNaN(nanoseconds) ? "-" : nanoseconds.ToString(nanoseconds < 100 ? "F1" : "N0", CultureInfo.InvariantCulture);
}
