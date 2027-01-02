using System.Globalization;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The error function and its complement in double precision against
/// the routines they are ported from, which are rounded correctly. The
/// port is held to the originals on their own lists of the cases hardest
/// to round, by the porting tool; what is here keeps it so: a fingerprint
/// over many numbers of each stretch, the numbers that are no ordinary
/// case with the flags each raises, numbers the quick ways cannot settle,
/// and every number the originals keep in a table.
/// </summary>
public class SpecialFunctionsErfTests
{
    // A number, its error function and the flags that raises, and its
    // complement and the flags that raises.
    private static readonly string[] Specials =
    [
        "0000000000000000 0000000000000000 0 3FF0000000000000 0", // nothing
        "8000000000000000 8000000000000000 0 3FF0000000000000 0", // nothing with its sign
        "0000000000000001 0000000000000001 24 3FF0000000000000 16", // the least number there is
        "8000000000000001 8000000000000001 24 3FF0000000000000 16", // and below nothing
        "000E2DFC48DA77B5 0010000000000000 24 3FF0000000000000 16", // the largest number whose error function is too small to hold in full
        "000E2DFC48DA77B6 0010000000000001 16 3FF0000000000000 16", // and the one past it
        "800E2DFC48DA77B5 8010000000000000 24 3FF0000000000000 16", // the same below nothing
        "0010000000000000 00120DD750429B6D 16 3FF0000000000000 16", // the smallest number held in full
        "3C20000000000000 3C220DD750429B6D 16 3FF0000000000000 16", // where the product alone ends
        "3C1FFFFFFFFFFFFF 3C220DD750429B6D 16 3FF0000000000000 16", // and the number below it
        "3FE0000000000000 3FE0A7EF5C18EDD2 16 3FDEB02147CE245C 16", // a half
        "BFE0000000000000 BFE0A7EF5C18EDD2 16 3FF853F7AE0C76E9 16", // minus a half
        "3FF0000000000000 3FEAF767A741088B 16 3FC4226162FBDDD5 16", // one
        "4017AFB48DC96626 3FEFFFFFFFFFFFFF 16 3C90000000000029 16", // the last number whose error function is below one
        "4017AFB48DC96627 3FF0000000000000 16 3C8FFFFFFFFFFFF2 16", // and the first where it is one
        "C017AFB48DC96627 BFF0000000000000 16 4000000000000000 16", // the same below nothing
        "C017744F8F74E94A BFEFFFFFFFFFFFFF 16 3FFFFFFFFFFFFFFF 16", // the last number whose complement is below two
        "C017744F8F74E94B BFEFFFFFFFFFFFFF 16 4000000000000000 16", // and the first where it is two
        "BC9C5BF891B4EF6A BC9FFFFFFFFFFFFF 16 3FF0000000000000 16", // the last number below nothing whose complement is one
        "BC9C5BF891B4EF6B BCA0000000000000 16 3FF0000000000001 16", // and the first where it is more
        "3C8C5BF891B4EF6A 3C8FFFFFFFFFFFFF 16 3FF0000000000000 16", // the last number above nothing whose complement is one
        "3C8C5BF891B4EF6B 3C90000000000000 16 3FEFFFFFFFFFFFFF 16", // and the first where it is less
        "403A8B12FC6E4891 3FF0000000000000 16 0010000000000332 16", // the last number whose complement is held in full
        "403A8B12FC6E4892 3FF0000000000000 16 000FFFFFFFFFFFE0 24", // and the first where it is not
        "403B39DC41E48BFC 3FF0000000000000 16 0000000000000001 24", // the last number whose complement is not nothing
        "403B39DC41E48BFD 3FF0000000000000 16 0000000000000000 24", // and the first where it is
        "4039DB1BB14E15CA 3FF0000000000000 16 034FFFFFFFFFFEF3 16", // where the quick way far out gives up
        "7FEFFFFFFFFFFFFF 3FF0000000000000 16 0000000000000000 24", // the largest number there is
        "FFEFFFFFFFFFFFFF BFF0000000000000 16 4000000000000000 16", // and below nothing
        "7FF0000000000000 3FF0000000000000 0 0000000000000000 0", // infinity
        "FFF0000000000000 BFF0000000000000 0 4000000000000000 0", // the infinity below nothing
        "7FF8000000000000 7FF8000000000000 0 7FF8000000000000 0", // what is no number, quiet
        "7FF0000000000001 7FF8000000000001 1 7FF8000000000001 1", // and signaling
        "FFF4000000000000 FFFC000000000000 1 FFFC000000000000 1", // and signaling below nothing
    ];

    [Theory]
    [InlineData(1UL, -0.0625, 0.0625, 0x0716dde7ebc9e984UL)]
    [InlineData(2UL, 0.0625, 1, 0xba0a0abc4a504c28UL)]
    [InlineData(3UL, 1, 5.93, 0x446485fc6169be67UL)]
    [InlineData(4UL, -5.93, -0.0625, 0x58e26a25153b872eUL)]
    public void Erf_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Act
        var sut = FingerprintBetween(SpecialFunctions.Erf, seed, low, high);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(1UL, -5.87, 0, 0x3ce0327fa5d86c71UL)]
    [InlineData(2UL, 0, 2.8845, 0xb5e45bcf99fea75aUL)]
    [InlineData(3UL, 2.8845, 8, 0x7b96d6b98464d537UL)]
    [InlineData(4UL, 8, 25.8578, 0x2a3e2fb9d29532b0UL)]
    [InlineData(5UL, 25.8578, 27.23, 0x284f44288c02af09UL)]
    public void Erfc_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Act
        var sut = FingerprintBetween(SpecialFunctions.Erfc, seed, low, high);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -70, -4, 0xd50efb32474b330fUL)]
    [InlineData(8UL, -1074, -60, 0xadc20b86b247e6d8UL)]
    public void Erf_WhenGivenFiftyThousandNumbersOfEverySmallSize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Act
        var sut = FingerprintOfSizes(SpecialFunctions.Erf, seed, leastPower, mostPower);

        // Assert
        sut.ShouldBe(expected);
    }

    [Theory]
    [InlineData(7UL, -70, -4, 0x1438e9f06e3add58UL)]
    [InlineData(8UL, -1074, -60, 0x83dc40eb3f524565UL)]
    public void Erfc_WhenGivenFiftyThousandNumbersOfEverySmallSize_ShouldGiveTheBitsTheOriginalGave(ulong seed, int leastPower, int mostPower, ulong expected)
    {
        // Act
        var sut = FingerprintOfSizes(SpecialFunctions.Erfc, seed, leastPower, mostPower);

        // Assert
        sut.ShouldBe(expected);
    }

    [Fact]
    public void ErfAndErfc_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalsGiveAndRaiseTheirFlags()
    {
        foreach (var row in Specials)
        {
            // Arrange
            var parts = row.Split(' ');
            var x = BitConverter.UInt64BitsToDouble(ulong.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            var erfFlags = default(StickyFloatingPointStatusFlagSink);
            var erfcFlags = default(StickyFloatingPointStatusFlagSink);

            // Act
            var erf = SpecialFunctions.Erf(x, ref erfFlags);
            var erfc = SpecialFunctions.Erfc(x, ref erfcFlags);

            // Assert: the functions a caller uses give the same numbers.
            BitConverter.DoubleToUInt64Bits(erf).ToString("X16", CultureInfo.InvariantCulture).ShouldBe(parts[1], $"erf of {parts[0]}");
            ((int)erfFlags.Value).ShouldBe(int.Parse(parts[2], CultureInfo.InvariantCulture), $"the flags of erf of {parts[0]}");
            BitConverter.DoubleToUInt64Bits(erfc).ToString("X16", CultureInfo.InvariantCulture).ShouldBe(parts[3], $"erfc of {parts[0]}");
            ((int)erfcFlags.Value).ShouldBe(int.Parse(parts[4], CultureInfo.InvariantCulture), $"the flags of erfc of {parts[0]}");
            BitConverter.DoubleToUInt64Bits(SpecialFunctions.Erf(x)).ShouldBe(BitConverter.DoubleToUInt64Bits(erf));
            BitConverter.DoubleToUInt64Bits(SpecialFunctions.Erfc(x)).ShouldBe(BitConverter.DoubleToUInt64Bits(erfc));
        }
    }

    [Theory]
    [InlineData(0x3C2037B548D9D7A6UL, 0x3C224CB3732E544BUL)] // below a sixteenth
    [InlineData(0xBC2037B548D9D7A6UL, 0xBC224CB3732E544BUL)] // below a sixteenth
    [InlineData(0x3C2037D31A64BF9FUL, 0x3C224CD518B61F6EUL)] // below a sixteenth
    [InlineData(0xBC2037D31A64BF9FUL, 0xBC224CD518B61F6EUL)] // below a sixteenth
    [InlineData(0x3C2037F0EBEFA798UL, 0x3C224CF6BE3DEA91UL)] // below a sixteenth
    [InlineData(0xBC2037F0EBEFA798UL, 0xBC224CF6BE3DEA91UL)] // below a sixteenth
    [InlineData(0x3C20380EBD7A8F91UL, 0x3C224D1863C5B5B5UL)] // below a sixteenth
    [InlineData(0xBC20380EBD7A8F91UL, 0xBC224D1863C5B5B5UL)] // below a sixteenth
    [InlineData(0x3FB05DEF037CF19EUL, 0x3FB271666D57AF95UL)] // between a sixteenth and an eighth
    [InlineData(0xBFB05DEF037CF19EUL, 0xBFB271666D57AF95UL)] // between a sixteenth and an eighth
    [InlineData(0x3FB03573A338F55FUL, 0x3FB243E7DA0251D8UL)] // between a sixteenth and an eighth
    [InlineData(0xBFB03573A338F55FUL, 0xBFB243E7DA0251D8UL)] // between a sixteenth and an eighth
    [InlineData(0x3FB0358372A81B24UL, 0x3FB243F99EC6F576UL)] // between a sixteenth and an eighth
    [InlineData(0xBFB0358372A81B24UL, 0xBFB243F99EC6F576UL)] // between a sixteenth and an eighth
    [InlineData(0x3FB02C7D698391B1UL, 0x3FB239D56E296C5BUL)] // between a sixteenth and an eighth
    [InlineData(0xBFB02C7D698391B1UL, 0xBFB239D56E296C5BUL)] // between a sixteenth and an eighth
    [InlineData(0x3FC0134F5D78A00DUL, 0x3FC20B54BE96FCF8UL)] // between an eighth and one
    [InlineData(0xBFC0134F5D78A00DUL, 0xBFC20B54BE96FCF8UL)] // between an eighth and one
    [InlineData(0x3FC03D1679257D69UL, 0x3FC239BA1EAD7FBCUL)] // between an eighth and one
    [InlineData(0xBFC03D1679257D69UL, 0xBFC239BA1EAD7FBCUL)] // between an eighth and one
    [InlineData(0x3FC02D344C23B2B8UL, 0x3FC22816E87CF724UL)] // between an eighth and one
    [InlineData(0xBFC02D344C23B2B8UL, 0xBFC22816E87CF724UL)] // between an eighth and one
    [InlineData(0x3FC04A47D4DAFCC8UL, 0x3FC24860063E0F98UL)] // between an eighth and one
    [InlineData(0xBFC04A47D4DAFCC8UL, 0xBFC24860063E0F98UL)] // between an eighth and one
    [InlineData(0x3FF0640D5D3C7810UL, 0x3FEB48751B15BF3FUL)] // between one and three
    [InlineData(0xBFF0640D5D3C7810UL, 0xBFEB48751B15BF3FUL)] // between one and three
    [InlineData(0x3FF06C4BC7A2EB23UL, 0x3FEB4EF53BFDF807UL)] // between one and three
    [InlineData(0xBFF06C4BC7A2EB23UL, 0xBFEB4EF53BFDF807UL)] // between one and three
    [InlineData(0x3FF0645E23A38A00UL, 0x3FEB48B4ED066F9DUL)] // between one and three
    [InlineData(0xBFF0645E23A38A00UL, 0xBFEB48B4ED066F9DUL)] // between one and three
    [InlineData(0x3FF02877BCE39DBBUL, 0x3FEB18ABC513FDD2UL)] // between one and three
    [InlineData(0xBFF02877BCE39DBBUL, 0xBFEB18ABC513FDD2UL)] // between one and three
    [InlineData(0x400805037A4D3F19UL, 0x3FEFFFD261EF3AC8UL)] // past three
    [InlineData(0xC00805037A4D3F19UL, 0xBFEFFFD261EF3AC8UL)] // past three
    [InlineData(0x40081133BF2302B9UL, 0x3FEFFFD410A1E3C5UL)] // past three
    [InlineData(0xC0081133BF2302B9UL, 0xBFEFFFD410A1E3C5UL)] // past three
    [InlineData(0x40081C546F1B9865UL, 0x3FEFFFD58C99E416UL)] // past three
    [InlineData(0xC0081C546F1B9865UL, 0xBFEFFFD58C99E416UL)] // past three
    [InlineData(0x40082884276FE33FUL, 0x3FEFFFD71EB089D0UL)] // past three
    [InlineData(0xC0082884276FE33FUL, 0xBFEFFFD71EB089D0UL)] // past three
    public void Erf_WhenTheQuickWayCannotSettleTheNumber_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Arrange: numbers of the original's own list of the cases hardest
        // to round, each of which its stretch's quick way gives up on and
        // none of which is in a table.
        var x = BitConverter.UInt64BitsToDouble(number);

        // Act
        var sut = SpecialFunctions.Erf(x);

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x3C8C5BF891B4EF6CUL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0x3C8C5BF891B4EF6DUL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0x3C8C5BF891B4EF6EUL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0x3C8C5BF891B4EF6FUL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0x3C8C5BF891B4EF70UL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0x3C8C5BF891B4EF71UL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0x3C8C5BF891B4EF72UL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0x3C8C5BF891B4EF73UL, 0x3FEFFFFFFFFFFFFFUL)] // below an eighth
    [InlineData(0xBC9C5BF891B4EF6CUL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0xBC9C5BF891B4EF6DUL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0xBC9C5BF891B4EF6EUL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0xBC9C5BF891B4EF6FUL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0xBC9C5BF891B4EF70UL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0xBC9C5BF891B4EF71UL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0xBC9C5BF891B4EF72UL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0xBC9C5BF891B4EF73UL, 0x3FF0000000000001UL)] // between minus an eighth and nothing
    [InlineData(0x3FC03C2502D4F988UL, 0x3FEB71D47F7CC25EUL)] // between an eighth and one
    [InlineData(0x3FC0233A7DDE38B2UL, 0x3FEB78BF4CF43D92UL)] // between an eighth and one
    [InlineData(0x3FC0134B5464598DUL, 0x3FEB7D2BEF37E3CCUL)] // between an eighth and one
    [InlineData(0x3FC035502F888073UL, 0x3FEB73B9F8F3A56FUL)] // between an eighth and one
    [InlineData(0xBFC03065B9F10268UL, 0x3FF2457454DC1355UL)] // between minus three and minus an eighth
    [InlineData(0x3FC02184D7E0766EUL, 0x3FEB7938D01972F9UL)] // between an eighth and one
    [InlineData(0x3FC019BE21B0DC9EUL, 0x3FEB7B618CEF9534UL)] // between an eighth and one
    [InlineData(0xBFC026C32CD5DE5EUL, 0x3FF2441DF06422A0UL)] // between minus three and minus an eighth
    [InlineData(0x3FC03CC83B23DB38UL, 0x3FEB71A7307C4FADUL)] // between an eighth and one
    [InlineData(0x3FC015D5139574C4UL, 0x3FEB7C7783A797A8UL)] // between an eighth and one
    [InlineData(0xBFC04C3FFC4C4A2BUL, 0x3FF24951F83B701BUL)] // between minus three and minus an eighth
    [InlineData(0xBFC078CBFB799D8CUL, 0x3FF24F8054ED272EUL)] // between minus three and minus an eighth
    [InlineData(0xBFC099EEDDDFC60DUL, 0x3FF25419041AC0BAUL)] // between minus three and minus an eighth
    [InlineData(0xBFC0D86ACE99AF1BUL, 0x3FF25CC303F8C94DUL)] // between minus three and minus an eighth
    [InlineData(0xBFC0CA7EEE4739CFUL, 0x3FF25AD4F196DEDCUL)] // between minus three and minus an eighth
    [InlineData(0xBFC0E0D71B87519FUL, 0x3FF25DEDEC7673FCUL)] // between minus three and minus an eighth
    [InlineData(0x3FF00386629E209FUL, 0x3FC416AF4513EEBDUL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FF00408FDD9B515UL, 0x3FC414FE5831A27FUL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FF02187B67046D1UL, 0x3FC3B3F0C92E6E80UL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FF01EAAE7933345UL, 0x3FC3BD4C58F015BEUL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FF0206204697E3DUL, 0x3FC3B7B079CD3544UL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FF02D0EC444CA31UL, 0x3FC38E63DCD74AB3UL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FF02FFB9F45A815UL, 0x3FC384E52F0DB717UL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FF0352FB7C97523UL, 0x3FC3740A101DD7A3UL)] // between one and where the exact way turns to the formula far out
    [InlineData(0x3FFB629BC7C53959UL, 0x3F8FBD53897288F3UL)] // up to where the quick way does
    [InlineData(0x3FFB63DC1557DAEAUL, 0x3F8FB3AD4C1B7255UL)] // up to where the quick way does
    [InlineData(0x3FFB6E45C57FB3DEUL, 0x3F8F63C2F1736428UL)] // up to where the quick way does
    [InlineData(0x3FFB6647E6051092UL, 0x3F8FA1087E090D1BUL)] // up to where the quick way does
    [InlineData(0x3FFB6D01CAEB9B8CUL, 0x3F8F6D6FE10A749CUL)] // up to where the quick way does
    [InlineData(0x3FFB743CDDFAA777UL, 0x3F8F364B05116A90UL)] // up to where the quick way does
    [InlineData(0x3FFB72652776C3FEUL, 0x3F8F4450559967BEUL)] // up to where the quick way does
    [InlineData(0x3FFB7C725D6BF0E5UL, 0x3F8EF817AD9B01A4UL)] // up to where the quick way does
    [InlineData(0x4007246B367AB521UL, 0x3F068492A549F0A3UL)] // far out, up to eight
    [InlineData(0x400724DFAE5FB8B3UL, 0x3F067CC49AA77CACUL)] // far out, up to eight
    [InlineData(0x4007271FE4F1FF74UL, 0x3F06564D3B275293UL)] // far out, up to eight
    [InlineData(0x40100A345923CDB2UL, 0x3E4E7F15C8092A5AUL)] // far out, up to eight
    [InlineData(0x4010324A797D47E9UL, 0x3E460AA2B9376356UL)] // far out, up to eight
    [InlineData(0x401038B86AFCDD19UL, 0x3E44EAD3258C33A1UL)] // far out, up to eight
    [InlineData(0x40103AFC628FBCA1UL, 0x3E4488DA29070540UL)] // far out, up to eight
    [InlineData(0x40103AFDA6CF2051UL, 0x3E4488A3E0847860UL)] // far out, up to eight
    [InlineData(0x40201360BBF7AA3CUL, 0x39DEDFA27866DC9BUL)] // far out, past eight
    [InlineData(0x402013BDE0D234A4UL, 0x39DE852C747674F7UL)] // far out, past eight
    [InlineData(0x402024D0727BBDEFUL, 0x39D1C34C3BD74537UL)] // far out, past eight
    [InlineData(0x40202805D9D77D10UL, 0x39D00A735F92557CUL)] // far out, past eight
    [InlineData(0x402038F41766CDAFUL, 0x39C2B511876C55DFUL)] // far out, past eight
    [InlineData(0x40203C3FB6B95D25UL, 0x39C0D6B2969FFA1FUL)] // far out, past eight
    [InlineData(0x402048B1E8262EEAUL, 0x39B69D8489246CADUL)] // far out, past eight
    [InlineData(0x40204C29A7B56D04UL, 0x39B43C743824B95DUL)] // far out, past eight
    [InlineData(0xC017744F8F74E94AUL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0xC017744F8F74E949UL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0xC017744F8F74E948UL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0xC017744F8F74E947UL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0xC017744F8F74E946UL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0xC017744F8F74E945UL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0xC017744F8F74E944UL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0xC017744F8F74E943UL, 0x3FFFFFFFFFFFFFFFUL)] // below minus three
    [InlineData(0x4039DD1102E95ACDUL, 0x034589B083F675A0UL)] // where the quick way far out gives up
    [InlineData(0x4039DF07A80C0DAFUL, 0x033CF56C3FBCF746UL)] // where the quick way far out gives up
    [InlineData(0x4039E1018EEF8F47UL, 0x03336A74E61691BDUL)] // where the quick way far out gives up
    [InlineData(0x4039E88A493925DDUL, 0x0310E5AD5DDCCD2BUL)] // where the quick way far out gives up
    [InlineData(0x4039ED42B5A00343UL, 0x02F9F84AF872515FUL)] // where the quick way far out gives up
    [InlineData(0x4039EDDE3ADF4F7BUL, 0x02F6F5F8A2FAA1CFUL)] // where the quick way far out gives up
    [InlineData(0x4039F4AB8D3DF5D6UL, 0x02D71D482F702E7EUL)] // where the quick way far out gives up
    [InlineData(0x4039F9E2EA5D145DUL, 0x02C008771B4EF476UL)] // where the quick way far out gives up
    [InlineData(0x403B01C1450645D3UL, 0x0000000000011DDEUL)] // next to where the complement is nothing
    [InlineData(0x403B05F04905F6B4UL, 0x0000000000007626UL)] // next to where the complement is nothing
    [InlineData(0x403B067C1B325ADCUL, 0x0000000000006946UL)] // next to where the complement is nothing
    [InlineData(0x403B0EE71C11F39EUL, 0x00000000000011C2UL)] // next to where the complement is nothing
    [InlineData(0x403B0F714E2FEC03UL, 0x0000000000000FD8UL)] // next to where the complement is nothing
    [InlineData(0x403B0F799E72C0E7UL, 0x0000000000000FBCUL)] // next to where the complement is nothing
    [InlineData(0x403B11B5637DE70FUL, 0x00000000000009CFUL)] // next to where the complement is nothing
    [InlineData(0x403B157F37C325F4UL, 0x0000000000000466UL)] // next to where the complement is nothing
    public void Erfc_WhenTheQuickWayCannotSettleTheNumber_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Arrange: as of the error function, some of each stretch.
        var x = BitConverter.UInt64BitsToDouble(number);

        // Act
        var sut = SpecialFunctions.Erfc(x);

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Fact]
    public void Erf_WhenTheNumberIsOneTheOriginalKeepsInATable_ShouldGiveTheTablesResultWithEitherSign()
    {
        // Arrange: every row of the two tables of numbers the exact way of
        // the error function cannot settle, 176 of them, each with the sum
        // of the two doubles its row holds, as the source has them.
        ReadOnlySpan<ulong> rows =
        [
            0x3C28430FEFA15CEAUL, 0x3C2B606EE962AFAAUL, 0x3C2886938A44BECBUL, 0x3C2BAC9D5ED33B8EUL, 0x3C28CA1724E820ACUL, 0x3C2BF8CBD443C772UL,
            0x3C38430FEFA15CEAUL, 0x3C3B606EE962AFAAUL, 0x3C3886938A44BECBUL, 0x3C3BAC9D5ED33B8EUL, 0x3C38CA1724E820ACUL, 0x3C3BF8CBD443C772UL,
            0x3C48430FEFA15CEAUL, 0x3C4B606EE962AFAAUL, 0x3C4886938A44BECBUL, 0x3C4BAC9D5ED33B8EUL, 0x3C48CA1724E820ACUL, 0x3C4BF8CBD443C772UL,
            0x3C58430FEFA15CEAUL, 0x3C5B606EE962AFAAUL, 0x3C5886938A44BECBUL, 0x3C5BAC9D5ED33B8EUL, 0x3C58CA1724E820ACUL, 0x3C5BF8CBD443C772UL,
            0x3C68430FEFA15CEAUL, 0x3C6B606EE962AFAAUL, 0x3C6886938A44BECBUL, 0x3C6BAC9D5ED33B8EUL, 0x3C68CA1724E820ACUL, 0x3C6BF8CBD443C772UL,
            0x3C78430FEFA15CEAUL, 0x3C7B606EE962AFAAUL, 0x3C7886938A44BECBUL, 0x3C7BAC9D5ED33B8EUL, 0x3C78CA1724E820ACUL, 0x3C7BF8CBD443C772UL,
            0x3C88430FEFA15CEAUL, 0x3C8B606EE962AFAAUL, 0x3C8886938A44BECBUL, 0x3C8BAC9D5ED33B8EUL, 0x3C88CA1724E820ACUL, 0x3C8BF8CBD443C772UL,
            0x3C98430FEFA15CEAUL, 0x3C9B606EE962AFAAUL, 0x3C9886938A44BECBUL, 0x3C9BAC9D5ED33B8EUL, 0x3C98CA1724E820ACUL, 0x3C9BF8CBD443C772UL,
            0x3CA886938A44BECBUL, 0x3CABAC9D5ED33B8EUL, 0x3CA8CA1724E820ACUL, 0x3CABF8CBD443C772UL, 0x3CB886938A44BECBUL, 0x3CBBAC9D5ED33B8EUL,
            0x3CB8CA1724E820ACUL, 0x3CBBF8CBD443C772UL, 0x3CC994A1F4D2464FUL, 0x3CCCDD5734956B1EUL, 0x3CC9D8258F75A830UL, 0x3CCD2985AA05F702UL,
            0x3CCA1BA92A190A11UL, 0x3CCD75B41F7682E6UL, 0x3CE9730CE1D0F154UL, 0x3CECB7727228D5E1UL, 0x3CED028C72340EAEUL, 0x3CF05DFB3B2E0DFCUL,
            0x3CF2B99DB4DB0D60UL, 0x3CF5210437BE975FUL, 0x3CFFEA5E46A65313UL, 0x3D0201A2FCC00711UL, 0x3D0AE9B2884A5EE2UL, 0x3D0E5E30E5B1F4ACUL,
            0x3D0E9C8672D268CEUL, 0x3D1145492FA35B87UL, 0x3D1236AA259200A9UL, 0x3D148D40EE6E4560UL, 0x3D184D6DC8EC027BUL, 0x3D1B6C2175984ED5UL,
            0x3D20EEC3106A4CFFUL, 0x3D231B414E426645UL, 0x3D32347EBC54F771UL, 0x3D348ACE3791E12FUL, 0x3D381A4F0E63D94CUL, 0x3D3B3272AADA38E5UL,
            0x3D419918E3C54348UL, 0x3D43DB7535FC2F8FUL, 0x3D428F33D49E4EB1UL, 0x3D44F1286AB0985DUL, 0x3D4DDBDA048231BFUL, 0x3D50D894DB1FA6AEUL,
            0x3D50FE1ED93FBAEDUL, 0x3D532C95D97414EAUL, 0x3D52B221209BF807UL, 0x3D55189196FF95FAUL, 0x3D542334E50B5B1DUL, 0x3D56B9071AC182D5UL,
            0x3D61482A40A520F7UL, 0x3D638022BB76D4BEUL, 0x3D64C822C62AD162UL, 0x3D67732164C3A687UL, 0x3D64ECB797E12A34UL, 0x3D679C6875E270FFUL,
            0x3D79AF730903C5CAUL, 0x3D7CFB999E0D8721UL, 0x3D86ED4F37C88AD4UL, 0x3D89DECE76F96A6BUL, 0x3D8B516344FB5B9FUL, 0x3D8ED3316CF16BB0UL,
            0x3D8B92A872DD577EUL, 0x3D8F1CD7B71DF0D1UL, 0x3D8FE591A94150B2UL, 0x3D91FEEDD0CC79ACUL, 0x3D91F8B186638AD9UL, 0x3D9447539F64F2FFUL,
            0x3D9FA41846867E29UL, 0x3DA1D9FD37678043UL, 0x3DA1BB8B499A198AUL, 0x3DA40253B50C6147UL, 0x3DA524D59CBE1AEEUL, 0x3DA7DBBAC6EBD462UL,
            0x3DA971601D0E7AD1UL, 0x3DACB58EA1E437C7UL, 0x3DAB3D18AE8CF43BUL, 0x3DAEBC4BF60AEED7UL, 0x3DABE707417159E3UL, 0x3DAF7C0B5BED7CEDUL,
            0x3DB43D1D53D89835UL, 0x3DB6D64300E7B53CUL, 0x3DB51F3182EDB17AUL, 0x3DB7D55D48A2FD8DUL, 0x3DB58B07D670BCBCUL, 0x3DB84F0BAFE7376EUL,
            0x3DBF5CEEB7F31DCBUL, 0x3DC1B1D70F80FC3DUL, 0x3DBF8B3E2EA6FE3EUL, 0x3DC1CBF7CA287027UL, 0x3DBFB651F7723A19UL, 0x3DC1E4458CFD4C98UL,
            0x3DC4CCFC024723E7UL, 0x3DC77899FA23C477UL, 0x3DD0C1D70DFA9D06UL, 0x3DD2E890EF3E0DC3UL, 0x3DD319F8B8E89476UL, 0x3DD58DBDF6EB78FFUL,
            0x3DD7AC0A56830E22UL, 0x3DDAB605F8436432UL, 0x3DDA45CDB6E4CFF8UL, 0x3DDDA541B2ACB13DUL, 0x3DDD4397AA6A2E1EUL, 0x3DE082ADAD01DAC3UL,
            0x3DE82DDF65A95D62UL, 0x3DEB4885F9950DD5UL, 0x3DEFA460656BB453UL, 0x3DF1DA25E7FA4050UL, 0x3DF123FA6A5464E0UL, 0x3DF3574D9C8589DAUL,
            0x3DF3F25F7E8FE06DUL, 0x3DF681ECC8EACD15UL, 0x3DFBC8EE7E3EBFB1UL, 0x3DFF5A1577323E45UL, 0x3E009EABECF81593UL, 0x3E02C0E1FDCC6DB5UL,
            0x3E0E09BD50919F76UL, 0x3E10F2788F017973UL, 0x3E1688344194B509UL, 0x3E196CB8AB8197BCUL, 0x3E1BBE0961DBA753UL, 0x3E1F4DCA4A7E5DFBUL,
            0x3E1D4877A878169BUL, 0x3E20856DC7B6103EUL, 0x3E246F3C475B0BB6UL, 0x3E270ED12E7BA4BCUL, 0x3E26945597112BACUL, 0x3E297A68A9FFD837UL,
            0x3E30A43285C7AB99UL, 0x3E32C71E316E7C88UL, 0x3E38A109683E3124UL, 0x3E3BCA78DC64C924UL, 0x3E3CE9276EF30E33UL, 0x3E404FA76D71CC0EUL,
            0x3E3E514E5C23E449UL, 0x3E411AD919FA78E8UL, 0x3E3F2DBCD5E8811FUL, 0x3E4197369689AA24UL, 0x3E46F181F9557436UL, 0x3E49E38B32744B8EUL,
            0x3E50332832420EC5UL, 0x3E524790C9E28300UL, 0x3E5130112EA25BE2UL, 0x3E5364F1AE8B5115UL, 0x3E639354D7B960AFUL, 0x3E6616AE95960C49UL,
            0x3E645E5154F25D27UL, 0x3E66FBBA3B36F4C2UL, 0x3E6667A32CC06687UL, 0x3E6947F947F0EE06UL, 0x3E77807672AD2A97UL, 0x3E7A84D9E55BC7F3UL,
            0x3E820CB86E0E0987UL, 0x3E845DECB7223ACFUL, 0x3E850D3C0636BC86UL, 0x3E87C1199333030FUL, 0x3E889C5931982C4CUL, 0x3E8BC52E90A63989UL,
            0x3E8BD64D79E554EAUL, 0x3E8F692BE3698522UL, 0x3E9825C72E8F01CFUL, 0x3E9B3F63BAFCA0E2UL, 0x3EA89E48DFC624E6UL, 0x3EABC75DE165DC6DUL,
            0x3EAA227BDC79C70FUL, 0x3EAD7D670F25B666UL, 0x3EABB8E4C220E593UL, 0x3EAF47FCA3D4858DUL, 0x3EAEA876E64E184CUL, 0x3EB14C059A9D4D14UL,
            0x3EB712DED5326281UL, 0x3EBA093086368EAFUL, 0x3EBA04B51BB21C67UL, 0x3EBD5BCDB41444A8UL, 0x3EBCBC7F29B0BD17UL, 0x3EC0367575A5B718UL,
            0x3EC2ACF6A0C750FDUL, 0x3EC512BD4F235745UL, 0x3EC3CE3DD1952256UL, 0x3EC65927A4BA3AA4UL, 0x3EC6E5A096B1C23CUL, 0x3EC9D6235C7B81EEUL,
            0x3ECF74E2C8E5396FUL, 0x3ED1BF5AB55B988EUL, 0x3ED03B61F49C4E2DUL, 0x3ED250D8E226F5C6UL, 0x3ED243834158ACB7UL, 0x3ED49BC04AF9A16AUL,
            0x3ED4C5E200AC727BUL, 0x3ED7709693A2874EUL, 0x3ED81FB7C9B6849CUL, 0x3EDB388D2B789A16UL, 0x3ED974E806FCF22BUL, 0x3EDCB98A970119B7UL,
            0x3EDB37E8EA74A18EUL, 0x3EDEB671BCD28498UL, 0x3EF02BCD0C5E2648UL, 0x3EF23F43E22F6A32UL, 0x3EF78A34E7B5213AUL, 0x3EFA8FD896D0CF35UL,
            0x3F0455D2EC1DB053UL, 0x3F06F224AC13DDF6UL, 0x3F05D75D9C6AB138UL, 0x3F08A52E375388CBUL, 0x3F0C0FD5153EB329UL, 0x3F0FAA1636093710UL,
            0x3F0DC5FD1C298DB1UL, 0x3F10CC3F2346C980UL, 0x3F1360AB1E117C79UL, 0x3F15DD83D06074EDUL, 0x3F218AC65D278480UL, 0x3F23CB4BF8C4F728UL,
            0x3F232A9EF8C6A5E4UL, 0x3F25A08763509EDAUL, 0x3F232EB08CDB9D79UL, 0x3F25A51EAEEF7F1EUL, 0x3F24C9DD9526BFA8UL, 0x3F27751509616133UL,
            0x3F257DFF8A30938BUL, 0x3F284057105AB417UL, 0x3F2A11CBFF57B451UL, 0x3F2D6A92C06ADE05UL, 0x3F2D978480BD0280UL, 0x3F30B2072DB6F11AUL,
            0x3F322937FBA82B78UL, 0x3F347E14D4C6AB54UL, 0x3F347692C44EBA06UL, 0x3F371718C77B5AC9UL, 0x3F3505403E08632BUL, 0x3F37B8175C575513UL,
            0x3F399E8C01FB83B2UL, 0x3F3CE886FE44A6A1UL, 0x3F39C2AA279FB3D5UL, 0x3F3D114826BD2848UL, 0x3F3FFB74BF0F292BUL, 0x3F420B46EC8D8A40UL,
            0x3F56FBE597BEE032UL, 0x3F59EF4323FE1542UL, 0x3F5FD93A5B5D7EC9UL, 0x3F61F7F5E2C55C28UL, 0x3F68BC46E0D85524UL, 0x3F6BE930057FC380UL,
            0x3F6A583446021AF2UL, 0x3F6DB9FE475A9EFAUL, 0x3F6B03B7EEE93138UL, 0x3F6E7B863DE4A056UL, 0x3F6B40C63EC05B68UL, 0x3F6EC06AF7716F32UL,
            0x3F6DDBB940ACAF0DUL, 0x3F70D87D7B46E8D7UL, 0x3F6E502A7E284EBFUL, 0x3F711A2F51480873UL, 0x3F711A87D90E0396UL, 0x3F734C9D32F6B959UL,
            0x3F7D8DCA99FF420EUL, 0x3F80AC777543A06BUL, 0x3F7FACA4F384EBF2UL, 0x3F81DEB8B33F42A7UL, 0x3F8905DD2CF72EFCUL, 0x3F8C3BE23F171276UL,
            0x3F8C2F21E8C13743UL, 0x3F8FCCE427573E70UL, 0x3F952B76545CC8EFUL, 0x3F97E25651027283UL, 0x3F97A32705A82364UL, 0x3F9AAAC8237A2773UL,
            0x3F9C9CBDA829A434UL, 0x3FA023779E9C41EBUL, 0x3FA090F3EA999F31UL, 0x3FA2AFBBBD547EE4UL, 0x3FA76D22AE6D3610UL, 0x3FAA6A52CFC62D7AUL,
            0x3FAB19727E0CD3CBUL, 0x3FAE8CC463B348E9UL, 0x3FB5BE2786118EF8UL, 0x3FB879A9C0D29E10UL, 0x3FB5FDE1F6141155UL, 0x3FB8C10CCB248715UL,
            0x3FB62AC2A232634FUL, 0x3FB8F3504C40D905UL, 0x3FB782C19103C3A1UL, 0x3FBA7464B2D136ABUL, 0x3FBA7FBDE5C5EB6BUL, 0x3FBDCB61B1301725UL,
            0x3FBAF1FDA77E4FDAUL, 0x3FBE4AE69A78BCA1UL, 0x3FBB6C9B08933C3EUL, 0x3FBED3B48ECA0E84UL, 0x3FBD4AF8ADB90116UL, 0x3FC07472E8F39FFCUL,
            0x3FBD93734069A071UL, 0x3FC09CCDB9CCC3DDUL, 0x3FBE71184977C017UL, 0x3FC1182584B11EB2UL, 0x3FBEF3067C6CF276UL, 0x3FC16067D36B3D43UL,
            0x3FEBC466342A2296UL, 0x3FE8F7AB15EB5BABUL, 0x3FF589BBD3AE5489UL, 0x3FEE2D7B84EBF6DBUL, 0x3FFF9A4A209CA0E4UL, 0x3FEFD542CDC70993UL,
            0x4006C196B0B4AE04UL, 0x3FEFFF8760068EDDUL, 0x3FEFD5D9D8C9EF66UL, 0x3FEAE5D17EB4F408UL,
        ];

        for (var index = 0; index < rows.Length; index += 2)
        {
            // Act
            var above = SpecialFunctions.Erf(BitConverter.UInt64BitsToDouble(rows[index]));
            var below = SpecialFunctions.Erf(-BitConverter.UInt64BitsToDouble(rows[index]));

            // Assert
            BitConverter.DoubleToUInt64Bits(above).ShouldBe(rows[index + 1], $"the number of bits {rows[index]:X16}");
            BitConverter.DoubleToUInt64Bits(below).ShouldBe(rows[index + 1] | 0x8000000000000000UL, $"the number of bits {rows[index]:X16}, below nothing");
        }
    }

    [Fact]
    public void Erfc_WhenTheNumberIsOneTheOriginalKeepsInATable_ShouldGiveTheTablesResult()
    {
        // Arrange: every row of the three tables of numbers the exact way
        // of the complement cannot settle, and the one number whose result
        // is too small for a table, 69 in all.
        ReadOnlySpan<ulong> rows =
        [
            0x3FFB8940788B825DUL, 0x3F8E97EAF1080BFFUL, 0x3FFBB1EF58EDA440UL, 0x3F8D6D259CB81801UL, 0x3FFD1E19AF184C6EUL, 0x3F849BF1937979EDUL,
            0x4000CA37CE17AFA6UL, 0x3F688CC1284157F5UL, 0x4001CB6B0F91A4CCUL, 0x3F5B2639C7A46899UL, 0x40037994C710A4D2UL, 0x3F42DF150139D8EAUL,
            0x40076957728F1F31UL, 0x3F0251DEA1AFE1ADUL, 0x4007FA5439251A75UL, 0x3EF7923EC231992DUL, 0x4008966F65D9A1A1UL, 0x3EED01A8497B522DUL,
            0x40116FFD71E2D8C6UL, 0x3E0834E2899C5506UL, 0x401651C78CEC84F6UL, 0x3CEAF9D1DF8B5E80UL, 0x4019F4A466C51BB5UL, 0x3BEA3D059F3770B9UL,
            0x401A8FB2B7EF1F80UL, 0x3BBC1B9F4CDA246BUL, 0x401EF72633933D36UL, 0x3A4AEE3861D8657EUL, 0x402164F857D1749CUL, 0x38DE35102E39E989UL,
            0x4024A42B163F7A7DUL, 0x361183D60A1F7E3CUL, 0x40277D0F07E113DCUL, 0x3338B93F18B3CDC6UL, 0x402A631D4BC7F56BUL, 0x2FF3F07281BB43AEUL,
            0x4031B2588F5D972EUL, 0x2362923609150FF0UL, 0x4031D41CB671CAD3UL, 0x22F5C4D8D179BE8CUL, 0x403391F434B53D18UL, 0x1D144E8C50FA25E9UL,
            0x40348DE452FB1A15UL, 0x1983C2A1264045ADUL, 0xBC9C5BF891B4EF6BUL, 0x3FF0000000000001UL, 0xBCCFE777A3EB8D58UL, 0x3FF0000000000005UL,
            0xBCED3ED8564296E6UL, 0x3FF0000000000011UL, 0xBCE29C5B1F9EBD1EUL, 0x3FF000000000000BUL, 0xBCFE9327FD17121FUL, 0x3FF0000000000023UL,
            0xBCF941E961C5253BUL, 0x3FF000000000001DUL, 0xBCF3F0AAC6733857UL, 0x3FF0000000000017UL, 0xBDADC87CB831C792UL, 0x3FF0000000010CDBUL,
            0xBDAB71F3A10691D9UL, 0x3FF000000000F7BFUL, 0xBDFCEA935BA73F4CUL, 0x3FF000000020A0E9UL, 0xBE6ABAF3B436049EUL, 0x3FF000000F14B8E3UL,
            0xBECD4C18D3599CBEUL, 0x3FF0000421DE806FUL, 0xBF0607B67E03B83BUL, 0x3FF00031B7780FE5UL, 0xBF34A943C917ED26UL, 0x3FF0017504BC67C1UL,
            0xBF6106C2CD5EA6C3UL, 0x3FF0099B29FAB8CFUL, 0xBFBD4AF8ADB90116UL, 0x3FF20E8E5D1E73FFUL, 0xBFFF9A4A209CA0E4UL, 0x3FFFEAA166E384C9UL,
            0x3C8C5BF891B4EF6BUL, 0x3FEFFFFFFFFFFFFFUL, 0x3CBFE777A3EB8D58UL, 0x3FEFFFFFFFFFFFFBUL, 0x3CD29C5B1F9EBD1EUL, 0x3FEFFFFFFFFFFFF5UL,
            0x3CDD3ED8564296E6UL, 0x3FEFFFFFFFFFFFEFUL, 0x3CE3F0AAC6733857UL, 0x3FEFFFFFFFFFFFE9UL, 0x3CE941E961C5253BUL, 0x3FEFFFFFFFFFFFE3UL,
            0x3CEE9327FD17121FUL, 0x3FEFFFFFFFFFFFDDUL, 0x3D9B71F3A10691D9UL, 0x3FEFFFFFFFFF0841UL, 0x3D9DC87CB831C792UL, 0x3FEFFFFFFFFEF325UL,
            0x3DB52B18FE8FBAD1UL, 0x3FEFFFFFFFFD03A7UL, 0x3E3CF0ED5959B276UL, 0x3FEFFFFFFBEAFD79UL, 0x3E46AF79A30BBF3CUL, 0x3FEFFFFFF999BDD3UL,
            0x3E5DD48360DD7824UL, 0x3FEFFFFFEF2B8F0DUL, 0x3E740757FBA82477UL, 0x3FEFFFFFD2CCD30DUL, 0x3F68BC46E0D85524UL, 0x3FEFE416CFFA803DUL,
            0x3FBD4AF8ADB90116UL, 0x3FEBE2E345C31801UL, 0x3FD3229110BF9D66UL, 0x3FE5847806AEF94BUL, 0x3FEA93059AABE4BCUL, 0x3FCEBFA1229D0DCEUL,
            0x3FEBC466342A2296UL, 0x3FCC2153A8529156UL, 0x3FEEEF77C6CAAE18UL, 0x3FC5F61E96F60783UL, 0x3FEFD5D9D8C9EF66UL, 0x3FC468BA052C2FE0UL,
            0x3FF23C67FF8B8A0AUL, 0x3FBB640BE5EFA2E3UL, 0x3FF3A013A3C71E92UL, 0x3FB5329743C2C15CUL, 0x3FF589BBD3AE5489UL, 0x3FAD2847B1409248UL,
            0x3FF757FE152A87C9UL, 0x3FA402ACCE35D833UL, 0x3FF7749479E598D3UL, 0x3FA3891521AFE3E3UL, 0x3FF9A3A5F5F28F30UL, 0x3F980040C25BAB90UL,
            0x3FFA44869B34EA46UL, 0x3F94BB609C105C2DUL, 0x3FFAF08AE30C9364UL, 0x3F91AC47852096CBUL, 0x403A8F7BFBD15495UL, 0x000667BD620FD95BUL,
        ];

        for (var index = 0; index < rows.Length; index += 2)
        {
            // Act
            var sut = SpecialFunctions.Erfc(BitConverter.UInt64BitsToDouble(rows[index]));

            // Assert
            BitConverter.DoubleToUInt64Bits(sut).ShouldBe(rows[index + 1], $"the number of bits {rows[index]:X16}");
        }
    }

    [Theory]
    [InlineData(nameof(SpecialFunctions.Erf))]
    [InlineData(nameof(SpecialFunctions.Erfc))]
    public void Functions_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull(string name)
    {
        // Arrange
        var function = typeof(SpecialFunctions).GetMethod(name, [typeof(double)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    private static ulong FingerprintBetween(Func<double, double> function, ulong seed, double low, double high)
    {
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(function(low + ((high - low) * DrawUnit(ref state))))) * 1099511628211UL;
        }

        return fingerprint;
    }

    // Numbers of either sign whose sizes are spread evenly between two
    // powers of two.
    private static ulong FingerprintOfSizes(Func<double, double> function, ulong seed, int leastPower, int mostPower)
    {
        var state = unchecked(seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;
        for (var index = 0; index < 50_000; index++)
        {
            var exponent = leastPower + (int)(DrawUnit(ref state) * (mostPower - leastPower));
            var size = Math.ScaleB(1 + DrawUnit(ref state), exponent);
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(function((Draw(ref state) & 1) == 0 ? size : -size))) * 1099511628211UL;
        }

        return fingerprint;
    }

    private static double DrawUnit(ref ulong state) => (Draw(ref state) >> 11) * (1.0 / (1UL << 53));

    private static ulong Draw(ref ulong state)
    {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return state;
    }
}
