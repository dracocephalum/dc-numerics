using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The logarithm of the gamma function against the routine it is ported
/// from, which is rounded correctly: a fingerprint of what the original
/// gave over many numbers made the same way here, of each stretch it has
/// a way of its own for; what it gives of the numbers that are no
/// ordinary case, and the sign of gamma with each; numbers of the
/// original's own list that its quick ways give up on, among them one next
/// to each nought of the function below nothing; every number of the
/// table the original keeps; and the flags it raises.
/// </summary>
public class SpecialFunctionsLogGammaTests
{
    [Theory]
    [InlineData(1UL, -0.5, 0.5, 0x1beb8fd41961fbc8UL)] // a series, less the logarithm of the number
    [InlineData(2UL, 0.5, 8.29, 0xb5bacdc48182bce6UL)] // the nineteen polynomials
    [InlineData(3UL, 8.3, 1000.0, 0xafde890ea3f0e6abUL)] // the formula for a number far out
    [InlineData(4UL, -10.0, -0.5, 0xb58392df955d0342UL)] // below nothing, by the sine
    [InlineData(5UL, -1000.0, -10.0, 0x203e64cf8074467dUL)] // and far out below nothing
    public void LogGamma_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var numbers = new Numbers(seed);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitsOf(SpecialFunctions.LogGamma(numbers.Between(low, high)))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(1.0, 21UL, 0x97faf0a8cffcd6e0UL)]
    [InlineData(2.0, 22UL, 0x667030090cd46bd4UL)]
    public void LogGamma_WhenGivenFiftyThousandNumbersNextToANoughtOfTheFunction_ShouldGiveTheBitsTheOriginalGave(double nought, ulong seed, ulong expected)
    {
        // Arrange: numbers away from one, or from two, by from an eighth
        // down to two to the minus 52nd, either side in turn. Within two
        // to the minus 12th the quick way's bound is the library's own,
        // where the original works every such number out the slow way;
        // with a bound a thousandth of it some twenty of these come out
        // another bit.
        var state = (seed * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            state ^= state << 13;
            state ^= state >> 7;
            state ^= state << 17;
            var away = Math.ScaleB(1 + ((state >> 11) * (1.0 / (1UL << 53))), -3 - (index % 50));
            fingerprint = (fingerprint ^ BitsOf(SpecialFunctions.LogGamma((index & 1) == 0 ? nought + away : nought - away))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Fact]
    public void LogGamma_WhenGivenFiftyThousandNumbersNextToTheNoughtsBelowNothing_ShouldGiveTheBitsTheOriginalGave()
    {
        // Arrange: numbers away from each of the seventeen noughts in
        // turn by from two to the minus 8th down to two to the minus
        // 47th, either side. There the quick way gives up, and the
        // result is the series about the nought: taken at once, where
        // the original first works out in three doubles a result it
        // then sets aside.
        ReadOnlySpan<double> noughts =
        [
            -2.4570247382208006, -2.7476826467274127, -3.14358088834998, -3.955294284858598,
            -4.039361839740537, -4.991544640560048, -5.0082181683225935, -5.998607480080875,
            -6.001385294453155, -6.999801507890638, -7.000198333407325, -7.999975197095821,
            -8.000024800270682, -8.999997244250977, -9.000002755714823, -9.99999972442663,
            -10.000000275573013,
        ];
        var state = unchecked(31UL * 0x9E3779B97F4A7C15UL) | 1;
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            state ^= state << 13;
            state ^= state >> 7;
            state ^= state << 17;
            var away = Math.ScaleB(1 + ((state >> 11) * (1.0 / (1UL << 53))), -8 - (index % 40));
            var nought = noughts[index % 17];
            fingerprint = (fingerprint ^ BitsOf(SpecialFunctions.LogGamma((index & 1) == 0 ? nought + away : nought - away))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(0x9cd4a6b0c88d1ae5UL);
    }

    [Theory]
    [InlineData(7UL, 1e-300, 0.5, 0xdba74fc095dc5af0UL)] // small, down to where the series adds nothing
    [InlineData(8UL, 1e3, 1e300, 0xbf92181836a7a327UL)] // large, up to where no number is not whole
    public void LogGamma_WhenGivenFiftyThousandNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave(ulong seed, double least, double most, ulong expected)
    {
        // Arrange
        var numbers = new Numbers(seed);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            fingerprint = (fingerprint ^ BitsOf(SpecialFunctions.LogGamma(numbers.AcrossMagnitudes(least, most)))) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x0000000000000000UL, 0x7FF0000000000000UL, 1)] // nothing: infinity
    [InlineData(0x8000000000000000UL, 0x7FF0000000000000UL, -1)] // nothing, with its sign
    [InlineData(0x0000000000000001UL, 0x40874385446D71C3UL, 1)] // the least number there is
    [InlineData(0x3FE0000000000000UL, 0x3FE250D048E7A1BDUL, 1)] // a half: half the logarithm of pi
    [InlineData(0x3FF0000000000000UL, 0x0000000000000000UL, 1)] // one: nothing
    [InlineData(0x4000000000000000UL, 0x0000000000000000UL, 1)] // two: nothing
    [InlineData(0x4008000000000000UL, 0x3FE62E42FEFA39EFUL, 1)] // three: the logarithm of two
    [InlineData(0x4024000000000000UL, 0x40299A8921A7F7CFUL, 1)] // ten
    [InlineData(0xBFE0000000000000UL, 0x3FF43F89A3F0EDD6UL, -1)] // minus a half, where gamma is below nothing
    [InlineData(0xBFF8000000000000UL, 0x3FEB858151820F86UL, 1)] // minus one and a half, where it is above
    [InlineData(0xC004000000000000UL, 0xBFACCBF9F5ED0F16UL, -1)] // minus two and a half
    [InlineData(0xBFF0000000000000UL, 0x7FF0000000000000UL, 1)] // a whole number below nothing, whose sign is given as one
    [InlineData(0xC000000000000000UL, 0x7FF0000000000000UL, 1)]
    [InlineData(0xC059000000000000UL, 0x7FF0000000000000UL, 1)]
    [InlineData(0x7F5754D9278B51A6UL, 0x7FEFFFFFFFFFFFFEUL, 1)] // the last two numbers whose result is a number
    [InlineData(0x7F5754D9278B51A7UL, 0x7FEFFFFFFFFFFFFFUL, 1)]
    [InlineData(0x7F5754D9278B51A8UL, 0x7FF0000000000000UL, 1)] // and the first past them
    [InlineData(0xFF5754D9278B51A8UL, 0x7FF0000000000000UL, 1)] // which below nothing is whole
    [InlineData(0x7FF0000000000000UL, 0x7FF0000000000000UL, 1)] // infinity
    [InlineData(0xFFF0000000000000UL, 0x7FF0000000000000UL, 1)] // the infinity below nothing
    [InlineData(0x7FF8000000000000UL, 0x7FF8000000000000UL, 1)] // not a number
    [InlineData(0x7FF0000000000001UL, 0x7FF8000000000001UL, 1)] // a signaling one
    public void LogGammaWithSign_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGivesAndTheSignOfGamma(ulong number, ulong expected, int expectedSign)
    {
        // Arrange
        var x = BitConverter.UInt64BitsToDouble(number);

        // Act
        var (sut, sign) = SpecialFunctions.LogGammaWithSign(x);

        // Assert: the function alone gives the same number.
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
        sign.ShouldBe(expectedSign);
        BitConverter.DoubleToUInt64Bits(SpecialFunctions.LogGamma(x)).ShouldBe(expected);
    }

    [Theory]
    [InlineData(-0.5, -1)]
    [InlineData(-1.5, 1)]
    [InlineData(-2.5, -1)]
    [InlineData(-3.5, 1)]
    [InlineData(-100.25, -1)]
    [InlineData(-101.25, 1)]
    [InlineData(0.25, 1)]
    [InlineData(100.25, 1)]
    public void LogGammaWithSign_WhenTheNumberIsBelowNothing_ShouldGiveASignThatTurnsWithEachWholeNumber(double x, int expected)
    {
        // Act
        var (logarithm, sign) = SpecialFunctions.LogGammaWithSign(x);

        // Assert: the sign is that of the gamma function, and the
        // logarithm that of its size, where gamma is a number.
        sign.ShouldBe(expected);
        if (Math.Abs(x) < 170)
        {
            Math.Sign(SpecialFunctions.Gamma(x)).ShouldBe(expected);
            logarithm.ShouldBe(Math.Log(Math.Abs(SpecialFunctions.Gamma(x))), 1e-12);
        }
    }

    [Theory]
    [InlineData(0x00000B7751DFAAFAUL, 0x40865232C555D8F8UL)] // below a half in size
    [InlineData(0x8000680B6A87725AUL, 0x4086408E0F4A3C89UL)] // below a half in size
    [InlineData(0x000084B5D75DB711UL, 0x40863E9BAE48313FUL)] // below a half in size
    [InlineData(0x8000B430E8BB09F6UL, 0x40863C294D52FFE1UL)] // below a half in size
    [InlineData(0x0000D9A779960996UL, 0x40863AA674A0E507UL)] // below a half in size
    [InlineData(0x8000F1AEE6980C72UL, 0x408639CFFD0FDDD8UL)] // below a half in size
    [InlineData(0xC02D2AEB80D68210UL, 0xC039959881ECC211UL)] // below nothing
    [InlineData(0xC17A2B2091ABB574UL, 0xC1BA6082AD5C3735UL)] // below nothing
    [InlineData(0xC26D613C9A002832UL, 0xC2B87589A2135DF5UL)] // below nothing
    [InlineData(0xBFEF8772FEC7BCABUL, 0x4010E6C21CCB767DUL)] // below nothing
    [InlineData(0xBFEF0BCE7D0212D6UL, 0x400C36BDCB92B182UL)] // below nothing
    [InlineData(0xBFEEE474A50E05B1UL, 0x400B09BFF029A1F6UL)] // below nothing
    [InlineData(0x401045C137E50130UL, 0x3FFE0C352B6E8EC1UL)] // between a half and eight
    [InlineData(0x4010A3F046573359UL, 0x3FFFF16E3107FD1FUL)] // between a half and eight
    [InlineData(0x401105E85E6B3C4CUL, 0x4000FA11865DC530UL)] // between a half and eight
    [InlineData(0x40118576BAA56ED3UL, 0x4002508FEAD7170BUL)] // between a half and eight
    [InlineData(0x4011F16521D39E8DUL, 0x400378BC4F0679C5UL)] // between a half and eight
    [InlineData(0x40126AF85E0C9805UL, 0x4004CD24CE2A39CFUL)] // between a half and eight
    [InlineData(0x3FF000E784F59886UL, 0xBF20B306B7DDBBE5UL)] // next to one
    [InlineData(0x3FEFE5BFA5F7BB50UL, 0x3F5E71AA13F0B261UL)] // next to one
    [InlineData(0xC023FFFFF6C0D7BFUL, 0xBE341334D2C3CCAAUL)] // next to the nought between -10..-9.5
    [InlineData(0xC0240000093F2776UL, 0x3E409030274615CDUL)] // next to the nought between -10.5..-10
    [InlineData(0xC003D8ACA73D238FUL, 0xBFA10CE052395D70UL)] // next to the nought between -2.61..-2
    [InlineData(0xC003CC9A3C7FC5E0UL, 0xBF9A2A263088F342UL)] // next to the nought between -2.61..-2
    [InlineData(0xC0061F1D17F158FEUL, 0x3FA2B930E274392AUL)] // next to the nought between -3..-2.61
    [InlineData(0xC005C3B12364FFB4UL, 0xBFA72C1FA0C570A8UL)] // next to the nought between -3..-2.61
    [InlineData(0xC0092B72CB3FC68FUL, 0xBF94CF287B64968CUL)] // next to the nought between -3.5..-3
    [InlineData(0xC00FA2AF4EB7A611UL, 0xBF92075DB78470A2UL)] // next to the nought between -4..-3.5
    [InlineData(0xC010284E78599580UL, 0x3D1469A8DE064512UL)] // next to the nought between -4.5..-4
    [InlineData(0xC013F7577A6EEAFCUL, 0xBD38280D0BA86861UL)] // next to the nought between -5..-4.5
    [InlineData(0xC014086A57F0B6D8UL, 0x3D402ED31813B874UL)] // next to the nought between -5.5..-5
    [InlineData(0xC017FE92F591F40CUL, 0xBD6EBA91213A30F9UL)] // next to the nought between -6..-5.5
    [InlineData(0xC018016B25897C8CUL, 0x3D64FBA77AD2FA59UL)] // next to the nought between -6.5..-6
    [InlineData(0xC01BFFCBF76B86EFUL, 0xBD937025EF974731UL)] // next to the nought between -7..-6.5
    [InlineData(0xC01C0033FDEDFE1EUL, 0x3D8C4B93F316A422UL)] // next to the nought between -7.5..-7
    [InlineData(0xC01FFFF97F8159CEUL, 0xBDC4DA03232A93F0UL)] // next to the nought between -8..-7.5
    [InlineData(0xC02000034028B3F8UL, 0x3DD8842DD6AA9111UL)] // next to the nought between -8.5..-8
    [InlineData(0xC021FFFFA3884BCFUL, 0xBE08EA11C9A7C552UL)] // next to the nought between -9..-8.5
    [InlineData(0xC02200005C7768FAUL, 0x3E075507EDFED1D0UL)] // next to the nought between -9.5..-9
    [InlineData(0x3FFFDAE50A2B40EDUL, 0xBF6F286BD161A725UL)] // next to two
    [InlineData(0x402095F6374AB961UL, 0x40223E09D85758A5UL)] // past eight
    [InlineData(0x40210AE4B82B86D4UL, 0x40232FE60C40CE07UL)] // past eight
    [InlineData(0x40217C0CCE1ED5BBUL, 0x40241D1E18F58C41UL)] // past eight
    [InlineData(0x4021B7DAC9C3F322UL, 0x40249BB84FD853C2UL)] // past eight
    [InlineData(0x40225536AC07D86FUL, 0x4025ECCBDA04CD4EUL)] // past eight
    [InlineData(0x4022AC14AF2E8A23UL, 0x4026A9463B2342CCUL)] // past eight
    public void LogGamma_WhenTheQuickWayCannotSettleTheNumber_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Arrange: numbers of the original's own list of the cases hardest
        // to round, each of which its stretch's quick way gives up on. One
        // at least is next to each of the seventeen noughts below nothing
        // that the exact way has a series about.
        var x = BitConverter.UInt64BitsToDouble(number);

        // Act
        var sut = SpecialFunctions.LogGamma(x);

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0xC003A7FC9600F86BUL, 0x3CCA4630D4535078UL)]
    [InlineData(0xC003A7FC9600F86CUL, 0x3C90323B6D1FE86DUL)]
    [InlineData(0xC003A7FC9600F86DUL, 0xBCC639A1F90B5649UL)]
    [InlineData(0xC005FB410A1BD900UL, 0xBCC8624C5CD613DFUL)]
    [InlineData(0xC005FB410A1BD901UL, 0x3CA8FB8530BA7689UL)]
    [InlineData(0xC005FB410A1BD902UL, 0x3CD270077A99A7A5UL)]
    [InlineData(0xC009260DBC9E59AEUL, 0x3CF735D4A88374D0UL)]
    [InlineData(0xC009260DBC9E59AFUL, 0x3CDE9605E3AE7A62UL)]
    [InlineData(0xC009260DBC9E59B0UL, 0xBCDFAB46DAB0DE47UL)]
    [InlineData(0xC00FA471547C2FE4UL, 0xBD05A87DB021167FUL)]
    [InlineData(0xC00FA471547C2FE5UL, 0xBCBDDC0336980B58UL)]
    [InlineData(0xC00FA471547C2FE6UL, 0x3D03CABD7CB79608UL)]
    [InlineData(0xC010284E78599580UL, 0x3D1469A8DE064512UL)]
    [InlineData(0xC010284E78599581UL, 0xBCF982D05A2F456BUL)]
    [InlineData(0xC010284E78599582UL, 0xBD209588858EF393UL)]
    [InlineData(0xC013F7577A6EEAFCUL, 0xBD38280D0BA86861UL)]
    [InlineData(0xC013F7577A6EEAFDUL, 0x3D13E8F4CD45EA7BUL)]
    [InlineData(0xC013F7577A6EEAFEUL, 0x3D410E43B925B084UL)]
    [InlineData(0xC014086A57F0B6D8UL, 0x3D402ED31813B874UL)]
    [InlineData(0xC014086A57F0B6D9UL, 0x3CF867827FDC0E93UL)]
    [InlineData(0xC014086A57F0B6DAUL, 0xBD3D50B5E02BEB78UL)]
    [InlineData(0xC017FE92F591F40CUL, 0xBD6EBA91213A30F9UL)]
    [InlineData(0xC017FE92F591F40DUL, 0xBD50B134F9FFC148UL)]
    [InlineData(0xC017FE92F591F40EUL, 0x3D5C12B84E74FEDDUL)]
    [InlineData(0xC018016B25897C8CUL, 0x3D64FBA77AD2FA59UL)]
    [InlineData(0xC018016B25897C8DUL, 0xBD2A23D2367FF1E9UL)]
    [InlineData(0xC018016B25897C8EUL, 0xBD684021C1A2E8AFUL)]
    [InlineData(0xC01BFFCBF76B86EFUL, 0xBD937025EF974731UL)]
    [InlineData(0xC01BFFCBF76B86F0UL, 0x3D2DE8DB1B9953D0UL)]
    [InlineData(0xC01BFFCBF76B86F1UL, 0x3D93E7C95C060D53UL)]
    [InlineData(0xC01C0033FDEDFE1EUL, 0x3D8C4B93F316A422UL)]
    [InlineData(0xC01C0033FDEDFE1FUL, 0xBD7638F6C2B4FB95UL)]
    [InlineData(0xC01C0033FDEDFE20UL, 0xBD9942455AE56EE1UL)]
    [InlineData(0xC01FFFF97F8159CEUL, 0xBDC4DA03232A93F0UL)]
    [InlineData(0xC01FFFF97F8159CFUL, 0xBD82A8C24E015BF0UL)]
    [InlineData(0xC01FFFF97F8159D0UL, 0x3DC284EAD96D6F8FUL)]
    [InlineData(0xC02000034028B3F8UL, 0x3DD8842DD6AA9111UL)]
    [InlineData(0xC02000034028B3F9UL, 0x3DB34E935F3E5A5DUL)]
    [InlineData(0xC02000034028B3FAUL, 0xBDCDB9C84E0AAAA9UL)]
    [InlineData(0xC021FFFFA3884BCFUL, 0xBE08EA11C9A7C552UL)]
    [InlineData(0xC021FFFFA3884BD0UL, 0xBDD6211E6B51DB52UL)]
    [InlineData(0xC021FFFFA3884BD1UL, 0x3E0361CA2F10A000UL)]
    [InlineData(0xC02200005C7768FAUL, 0x3E075507EDFED1D0UL)]
    [InlineData(0xC02200005C7768FBUL, 0x3DC2EF5EA4B4DD94UL)]
    [InlineData(0xC02200005C7768FCUL, 0xBE04F71C192AE437UL)]
    [InlineData(0xC023FFFFF6C0D7BFUL, 0xBE341334D2C3CCAAUL)]
    [InlineData(0xC023FFFFF6C0D7C0UL, 0x3E1E71234A0C85F6UL)]
    [InlineData(0xC023FFFFF6C0D7C1UL, 0x3E41A5E33D64465AUL)]
    [InlineData(0xC0240000093F2776UL, 0x3E409030274615CDUL)]
    [InlineData(0xC0240000093F2777UL, 0x3E15C377C9A79B5AUL)]
    [InlineData(0xC0240000093F2778UL, 0xBE363EA466B9E05CUL)]
    public void LogGamma_WhenTheNumberIsTheNearestToANoughtBelowNothing_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Arrange: the double nearest each of the seventeen noughts the
        // exact way has a series about, and the one on either side. The
        // result there is what is left of two numbers that all but
        // cancel, and the series about the nought is what gives it.
        var x = BitConverter.UInt64BitsToDouble(number);

        // Act
        var sut = SpecialFunctions.LogGamma(x);

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Fact]
    public void LogGamma_WhenTheExactWayCannotSettleTheNumber_ShouldGiveWhatTheOriginalGives()
    {
        // Arrange: each number the original keeps the result of in a
        // table, and what the original gives of it.
        ReadOnlySpan<ulong> cases =
        [
            0xC021B649EB4316FBUL, 0xC0250332A035AF1FUL,
            0xC01808D3E2F56B4FUL, 0xBFFD779A9AB6CBFFUL,
            0xC00D02B2008D5BF5UL, 0xBFF67CF93DB4863EUL,
            0xC00A123D403647D7UL, 0xBFE530824FF0740AUL,
            0xC0090404F46978B6UL, 0x3FC189E211CEBCE7UL,
            0xC0075692939B3DEFUL, 0x3FEA11A8B4DD58BBUL,
            0xC0064CC652D46A2DUL, 0x3FB7C2FD07E26D78UL,
            0xC00593AE533139C1UL, 0xBFB316F7A9BB3E4EUL,
            0xC00549CDE4F1FD16UL, 0xBFBAB1280C638ADAUL,
            0xC0053712A3A51156UL, 0xBFBBEDF4564C976DUL,
            0xC0051333E5A494F7UL, 0xBFBD93A67F2AD756UL,
            0xC00504F0B5B9D1F9UL, 0xBFBDFA224BC3435EUL,
            0xC004C213B7FA02DCUL, 0xBFBE051AE181BAABUL,
            0xBFF75824F4F0C7C8UL, 0x3FECB23F1FC0296EUL,
            0xBFF667CB87BCFA0FUL, 0x3FEF478A478204C5UL,
            0xBFF51668B6AF122DUL, 0x3FF2728422577E00UL,
            0xBFF50B41410187C1UL, 0x3FF290131F9D5FEAUL,
            0xBFD307EB80D114AFUL, 0x3FF7870D113B3FEBUL,
            0xBFD26923AC1F7C10UL, 0x3FF7DF2C32CF08A3UL,
        ];

        for (var index = 0; index < cases.Length; index += 2)
        {
            // Act
            var sut = SpecialFunctions.LogGamma(BitConverter.UInt64BitsToDouble(cases[index]));

            // Assert
            BitConverter.DoubleToUInt64Bits(sut).ShouldBe(cases[index + 1], $"the number of bits {cases[index]:X16}");
        }
    }

    [Theory]
    [InlineData(nameof(SpecialFunctions.LogGamma))]
    [InlineData(nameof(SpecialFunctions.LogGammaWithSign))]
    public void Functions_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull(string name)
    {
        // Arrange
        var function = typeof(SpecialFunctions).GetMethod(name, [typeof(double)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0x3FF0000000000000UL, (int)FloatingPointStatusFlags.None)] // of one, exact
    [InlineData(0x4000000000000000UL, (int)FloatingPointStatusFlags.None)] // of two
    [InlineData(0x4008000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of three
    [InlineData(0x3FE0000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of a half
    [InlineData(0xC004000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of minus two and a half
    [InlineData(0x0000000000000000UL, (int)FloatingPointStatusFlags.DivideByZero)] // of nothing
    [InlineData(0xBFF0000000000000UL, (int)FloatingPointStatusFlags.DivideByZero)] // of a whole number below nothing
    [InlineData(0xFF5754D9278B51A8UL, (int)FloatingPointStatusFlags.DivideByZero)] // of a number so large it is whole, below nothing
    [InlineData(0x7F5754D9278B51A7UL, (int)FloatingPointStatusFlags.Inexact)] // of the last number whose result is one
    [InlineData(0x7F5754D9278B51A8UL, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))] // past it
    [InlineData(0x7FF0000000000000UL, (int)FloatingPointStatusFlags.None)] // of infinity
    [InlineData(0x7FF0000000000001UL, (int)FloatingPointStatusFlags.Invalid)] // of a signaling value
    [InlineData(0x7FF8000000000000UL, (int)FloatingPointStatusFlags.None)] // of a quiet one
    public void LogGamma_WhenToldWhereToTellFlags_ShouldRaiseThoseTheOriginalRaises(ulong number, int expected)
    {
        // Arrange
        var flags = default(StickyFloatingPointStatusFlagSink);

        // Act
        _ = SpecialFunctions.LogGamma(BitConverter.UInt64BitsToDouble(number), out _, ref flags);

        // Assert
        ((int)flags.Value).ShouldBe(expected);
    }

    // The bits of a result, with one value for all that is no number.
    private static ulong BitsOf(double value) => double.IsNaN(value) ? 0x7ff8000000000000UL : BitConverter.DoubleToUInt64Bits(value);

    // Numbers made from one whole number by shifts alone, so that the
    // same numbers are made everywhere.
    private sealed class Numbers(ulong seed)
    {
        private ulong _state = (seed * 0x9E3779B97F4A7C15UL) | 1;

        public double Between(double low, double high) => low + ((high - low) * NextUnit());

        public double AcrossMagnitudes(double low, double high)
        {
            var lowExponent = Math.ILogB(low);
            var highExponent = Math.ILogB(high);
            var exponent = lowExponent + (int)(NextUnit() * (highExponent - lowExponent));
            var size = Math.ScaleB(1 + NextUnit(), exponent);
            return (Next() & 1) == 0 ? size : -size;
        }

        private double NextUnit() => (Next() >> 11) * (1.0 / (1UL << 53));

        private ulong Next()
        {
            _state ^= _state << 13;
            _state ^= _state >> 7;
            _state ^= _state << 17;
            return _state;
        }
    }
}
