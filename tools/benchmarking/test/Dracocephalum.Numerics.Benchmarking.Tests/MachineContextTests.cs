using Shouldly;

namespace Dracocephalum.Numerics.Benchmarking.Tests;

/// <summary>
/// The processor a run names, from what a Linux system lists of it: the
/// name where the list has one, and where it has none, as on Arm, the
/// maker's and the part's numbers, with the part's name where it is one
/// the driver knows.
/// </summary>
public class MachineContextTests
{
    [Fact]
    public void NameProcessor_WhenTheListHasAName_ShouldGiveIt()
    {
        // Arrange
        string[] lines = ["processor\t: 0", "vendor_id\t: AuthenticAMD", "model name\t: AMD EPYC 7763 64-Core Processor", "cpu MHz\t\t: 2445.426"];

        // Act
        var name = MachineContext.NameProcessor(lines);

        // Assert
        name.ShouldBe("AMD EPYC 7763 64-Core Processor");
    }

    [Theory]
    [InlineData("0x41", "0xd49", "Arm Neoverse-N2 (implementer 0x41, part 0xd49)")]
    [InlineData("0x41", "0xd0c", "Arm Neoverse-N1 (implementer 0x41, part 0xd0c)")]
    [InlineData("0x41", "0xD4F", "Arm Neoverse-V2 (implementer 0x41, part 0xD4F)")]
    [InlineData("0x41", "0xfff", "implementer 0x41, part 0xfff")]
    [InlineData("0x61", "0x022", "implementer 0x61, part 0x022")]
    public void NameProcessor_WhenTheListHasNoName_ShouldGiveTheNumbersAndThePartsNameWhereItIsKnown(string implementer, string part, string expected)
    {
        // Arrange: as an Arm system lists a processor, and a second of another kind after it.
        string[] lines = ["processor\t: 0", "BogoMIPS\t: 50.00", $"CPU implementer\t: {implementer}", "CPU architecture: 8", $"CPU part\t: {part}", string.Empty, "processor\t: 1", "CPU implementer\t: 0x99", "CPU part\t: 0x001"];

        // Act
        var name = MachineContext.NameProcessor(lines);

        // Assert
        name.ShouldBe(expected);
    }

    [Theory]
    [InlineData("processor\t: 0")]
    [InlineData("CPU implementer\t: 0x41")]
    [InlineData("a line with no colon")]
    public void NameProcessor_WhenTheListHasNeither_ShouldGiveNothing(string line)
    {
        // Act
        var name = MachineContext.NameProcessor([line]);

        // Assert
        name.ShouldBeNull();
    }

    [Fact]
    public void Describe_WhenTheVectorsAreKnown_ShouldSayThemBetweenTheArchitectureAndTheSystem()
    {
        // Act
        var line = new MachineContext("a processor", "X64", 8, "a system", 256).Describe();

        // Assert
        line.ShouldBe("a processor, X64, vectors of 256 bits, a system");
    }

    [Fact]
    public void Describe_OfARunWrittenBeforeTheVectorsWereSaid_ShouldLeaveThemOut()
    {
        // Act
        var line = new MachineContext("a processor", "X64", 8, "a system").Describe();

        // Assert
        line.ShouldBe("a processor, X64, a system");
    }

    [Fact]
    public void Read_ShouldSayTheVectorsThePlatformWorksIn()
    {
        // Act
        var machine = MachineContext.Read();

        // Assert: one of the platform's widths, or none where it has no vectors.
        machine.VectorBits.ShouldBeOneOf(0, 128, 256, 512);
    }
}
