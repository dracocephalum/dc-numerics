using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace Dracocephalum.Numerics.Benchmarking;

/// <summary>
/// What a run says of the machine it was taken on: its processor and
/// its system, and nothing that names the machine or whoever uses it,
/// so that a run's file may be shown as it is.
/// </summary>
/// <param name="Processor">The processor, as the system names it.</param>
/// <param name="Architecture">The architecture the driver ran on.</param>
/// <param name="Cores">How many processors the system counts.</param>
/// <param name="System">The system and its version.</param>
/// <param name="VectorBits">The bits of the widest vector the processor shows the platform on this machine, which the kernel takes: a system that runs under another may be shown less than its processor's name promises. Nought in a run written before this was said.</param>
internal sealed record MachineContext(string Processor, string Architecture, int Cores, string System, int VectorBits = 0)
{
    /// <summary>Reads the machine the driver is running on.</summary>
    /// <returns>What a run says of it.</returns>
    public static MachineContext Read() =>
        new(ReadProcessor(), RuntimeInformation.ProcessArchitecture.ToString(), Environment.ProcessorCount, RuntimeInformation.OSDescription.Trim(), ReadVectorBits());

    /// <summary>Says a machine in a line: its processor, its architecture, the vectors where they are known, and its system.</summary>
    /// <returns>The line.</returns>
    public string Describe() =>
        VectorBits > 0
            ? $"{Processor}, {Architecture}, vectors of {VectorBits} bits, {System}"
            : $"{Processor}, {Architecture}, {System}";

    /// <summary>Names a processor from the lines a Linux system lists its processors in.</summary>
    /// <param name="lines">The lines of the list, as <c>/proc/cpuinfo</c> has them.</param>
    /// <returns>The name the list gives; where it gives none, as on Arm, the maker's and the part's numbers, with the part's name where it is one known here; and <see langword="null"/> where it has neither.</returns>
    internal static string? NameProcessor(IEnumerable<string> lines)
    {
        string? implementer = null;
        string? part = null;
        foreach (var line in lines)
        {
            if (line.IndexOf(':', StringComparison.Ordinal) is not (> 0 and var colon))
            {
                continue;
            }

            var key = line[..colon].Trim();
            var value = line[(colon + 1)..].Trim();
            if (key == "model name" && value.Length > 0)
            {
                return value;
            }

            // The first processor's: a machine of several kinds of core
            // is told by its first here, and by no more.
            if (key == "CPU implementer")
            {
                implementer ??= value;
            }
            else if (key == "CPU part")
            {
                part ??= value;
            }
        }

        if (implementer is null || part is null)
        {
            return null;
        }

        var numbers = $"implementer {implementer}, part {part}";
        return NamePart(implementer, part) is { } known ? $"{known} ({numbers})" : numbers;
    }

    // As the kernel goes by: the processor's vectors of 512 bits where it
    // has them, though the platform, on some processors, takes narrower
    // ones of itself.
    private static int ReadVectorBits()
    {
        if (Vector512.IsHardwareAccelerated || Avx512F.IsSupported)
        {
            return 512;
        }

        if (Vector256.IsHardwareAccelerated)
        {
            return 256;
        }

        return Vector128.IsHardwareAccelerated ? 128 : 0;
    }

    private static string ReadProcessor()
    {
        try
        {
            if (OperatingSystem.IsLinux() && File.Exists("/proc/cpuinfo") && NameProcessor(File.ReadLines("/proc/cpuinfo")) is { } name)
            {
                return name;
            }
        }
        catch (IOException)
        {
            // What the system does not say is not said.
        }

        // Windows gives the family and model here; elsewhere nothing does
        // without a program run for it.
        return Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "unknown";
    }

    // The few parts met on the machines the benchmarks run on. A part not
    // here is given by its numbers, which say as much to whoever looks
    // them up, and a wrong name would say more than is known.
    private static string? NamePart(string implementer, string part) =>
        (implementer.ToUpperInvariant(), part.ToUpperInvariant()) switch
        {
            ("0X41", "0XD0C") => "Arm Neoverse-N1",
            ("0X41", "0XD40") => "Arm Neoverse-V1",
            ("0X41", "0XD49") => "Arm Neoverse-N2",
            ("0X41", "0XD4F") => "Arm Neoverse-V2",
            _ => null,
        };
}
