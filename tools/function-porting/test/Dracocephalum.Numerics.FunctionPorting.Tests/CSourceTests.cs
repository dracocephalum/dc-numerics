using Shouldly;

namespace Dracocephalum.Numerics.FunctionPorting.Tests;

/// <summary>
/// The reading of tables out of a C source, and the writing of each as
/// C#, on a small source written here in the forms the original uses.
/// </summary>
public class CSourceTests
{
    private const string Source = """
        /* A remark with a brace { and a static const double hidden[] = {1.0}; */
        typedef unsigned __int128 u128;
        #define U128(l,h) (((u128)h)<<64 | (u128)l) // little endian
        static const double pih = -0x1.921fb54442d18p-13, pil = -0x1.1a62633145c07p-67;
        static const uint64_t _T[3] = {
          0,
          0x28be60db9391054a, // i=1
          0x7f09d5f47d4d3770,
        };
        static const u128 PS[] = {
          U128(0xc4c6628b80dbed80,0xc90fdaa22168c234), // degree 1
          U128(0x44c54995bb97635,0xa335e33bad570e),
        };
        static const double U1[2][4] = {
           {0x0p+0, 0x0p+0, 0x1p+0, 0x0p+0},
           {0x1.923p-6, -0x1.a5d4p-59, 0x1.ffec4p-1, 0x1.3aep-58},
        };
        static const u128 mask = U128(0xffffffffffffffffull, 0x7ull);
        static const u128 magic = ((u128) 1 << 112) + ((u128) 129 << 52);
        static const dint64_t ONE = {.hi = 0x8000000000000000, .lo = 0x0, .ex = 1, .sgn = 0x0};
        double f (double x) {
          static const int8_t shifts[] = {-3, 0x7f, 12};
          static const double Sgn[] = {1.0, -1.0};
          return x * Sgn[0];
        }
        """;

    [Fact]
    public void ReadTables_WhenGivenASource_ShouldFindEachWhereItIsAndOfWhatItIs()
    {
        // Act
        var tables = CSource.ReadTables(Source);

        // Assert
        tables.Select(table => $"{table.Name} {table.ElementType} {table.Line} {table.RowWidth} {table.IsSingle} {table.Elements.Count}").ShouldBe(
        [
            "pih double 4 0 True 1",
            "pil double 4 0 True 1",
            "_T uint64_t 5 0 False 3",
            "PS u128 10 0 False 2",
            "U1 double 14 4 False 8",
            "mask u128 18 0 True 1",
            "magic u128 19 0 True 1",
            "ONE dint64_t 20 0 True 0",
            "shifts int8_t 22 0 False 3",
            "Sgn double 23 0 False 2",
        ]);
    }

    [Fact]
    public void ReadTables_WhenATableNeverCloses_ShouldThrow()
    {
        // Act
        Action act = () => CSource.ReadTables("static const double a[] = {1.0, 2.0");

        // Assert
        Should.Throw<FormatException>(act);
    }

    [Theory]
    [InlineData("pih", "        // pih, line 4.\n        private const double Pih = -0.00019174759848570515;\n")]
    [InlineData("_T", "        // _T, line 5: 3 numbers.\n        private static ReadOnlySpan<ulong> T =>\n        [\n            0x0000000000000000, 0x28BE60DB9391054A, 0x7F09D5F47D4D3770,\n        ];\n")]
    [InlineData("PS", "        // PS, line 10: 4 numbers.\n        private static ReadOnlySpan<ulong> PS =>\n        [\n            0xC4C6628B80DBED80, 0xC90FDAA22168C234,\n            0x044C54995BB97635, 0x00A335E33BAD570E,\n        ];\n")]
    [InlineData("U1", "        // U1, line 14: 8 numbers, 4 a row.\n        private static ReadOnlySpan<double> U1 =>\n        [\n            0.0, 0.0, 1.0, 0.0,\n            0.024547576904296875, -2.8584185596280433E-18, 0.9998493194580078, 4.267351988267165E-18,\n        ];\n")]
    [InlineData("mask", "        // mask, line 18.\n        private const ulong Mask = 0xFFFFFFFFFFFFFFFF;\n")]
    [InlineData("shifts", "        // shifts, line 22: 3 numbers.\n        private static ReadOnlySpan<sbyte> Shifts =>\n        [\n            -3, 127, 12,\n        ];\n")]
    [InlineData("Sgn", "        // Sgn, line 23: 2 numbers.\n        private static ReadOnlySpan<double> Sgn =>\n        [\n            1.0, -1.0,\n        ];\n")]
    public void Write_WhenGivenATable_ShouldWriteItAsAMember(string name, string expected)
    {
        // Arrange
        var table = CSource.ReadTables(Source).Single(one => one.Name == name);

        // Act
        var member = CSharpTable.Write(table);

        // Assert
        member.ShouldBe(expected);
    }

    [Theory]
    [InlineData("magic", "not taken. '((u128) 1 << 112) + ((u128) 129 << 52)' is not a number of 128 bits")]
    [InlineData("ONE", "of dint64_t, which is not taken")]
    public void Write_WhenATableIsNotOfNumbersAsWritten_ShouldSaySoInARemark(string name, string expected)
    {
        // Arrange
        var table = CSource.ReadTables(Source).Single(one => one.Name == name);

        // Act
        var member = CSharpTable.Write(table);

        // Assert
        member.ShouldStartWith("        // ");
        member.ShouldContain(expected);
        member.ShouldNotContain("private");
    }
}
