using System.Numerics;
using System.Reflection;
using Shouldly;

namespace Dracocephalum.Numerics.Tests;

/// <summary>
/// The gamma function against the routine it is ported from, which is
/// rounded correctly: a fingerprint of what the original gave over many
/// numbers made the same way here, of each stretch it has a way of its
/// own for; what it gives of the numbers that are no ordinary case; the
/// flags it raises; and, of whole numbers, the product of the whole
/// numbers below each, worked out exactly and rounded once.
/// </summary>
public class SpecialFunctionsGammaTests
{
    [Theory]
    [InlineData(1UL, -0.25, 0.25, 0xf06b869669db9e53UL)] // one over the number and a series
    [InlineData(2UL, -3.0, 4.0, 0x6542c0ca94477de4UL)] // the series about three and a half
    [InlineData(3UL, 4.0, 11.5, 0x8b229b5f16d90d59UL)] // the exponential of the logarithm, by the longer series
    [InlineData(4UL, 11.5, 171.6, 0xc26910f6607e6410UL)] // and by the shorter
    [InlineData(5UL, -170.0, -3.0, 0xda7c0a486d6016f9UL)] // pi over the gamma of one less the number and a sine
    [InlineData(6UL, -184.0, -170.0, 0x928863f9439b42faUL)] // the same, too small to hold in full
    public void Gamma_WhenGivenFiftyThousandNumbersBetweenTwoBounds_ShouldGiveTheBitsTheOriginalGave(ulong seed, double low, double high, ulong expected)
    {
        // Arrange
        var numbers = new Numbers(seed);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = SpecialFunctions.Gamma(numbers.Between(low, high));
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(expected);
    }

    [Fact]
    public void Gamma_WhenGivenFiftyThousandSmallNumbersOfEverySize_ShouldGiveTheBitsTheOriginalGave()
    {
        // Arrange: down past two to the minus 112th, below which gamma is
        // one over the number, and past where that is the largest number
        // there is.
        var numbers = new Numbers(7);
        var fingerprint = 14695981039346656037UL;

        // Act
        for (var index = 0; index < 50_000; index++)
        {
            var sut = SpecialFunctions.Gamma(numbers.AcrossMagnitudes(1e-320, 0.25));
            fingerprint = (fingerprint ^ BitConverter.DoubleToUInt64Bits(sut)) * 1099511628211UL;
        }

        // Assert
        fingerprint.ShouldBe(0x1d83e22e33d57601UL);
    }

    [Theory]
    [InlineData(0x0000000000000000UL, 0x7FF0000000000000UL)] // nothing: infinity
    [InlineData(0x8000000000000000UL, 0xFFF0000000000000UL)] // nothing, with its sign
    [InlineData(0x0000000000000001UL, 0x7FF0000000000000UL)] // the least number there is
    [InlineData(0x0004000000000000UL, 0x7FF0000000000000UL)] // two to the minus 1,024th
    [InlineData(0x8004000000000000UL, 0xFFF0000000000000UL)]
    [InlineData(0x3FE0000000000000UL, 0x3FFC5BF891B4EF6BUL)] // a half: the square root of pi
    [InlineData(0x3FF0000000000000UL, 0x3FF0000000000000UL)] // one
    [InlineData(0x4000000000000000UL, 0x3FF0000000000000UL)] // two
    [InlineData(0x4038000000000000UL, 0x4495E5C335F8A4CEUL)] // 24, the first whose gamma is not held in full
    [InlineData(0x4065766666666666UL, 0x7FF0000000000000UL)] // 171.7, past the largest number
    [InlineData(0xBFF0000000000000UL, 0x7FF8000000000000UL)] // a whole number below nothing
    [InlineData(0xC069000000000000UL, 0x7FF8000000000000UL)] // minus 200, one too
    [InlineData(0xC067100000000000UL, 0x8000000000000000UL)] // minus 184.5: nothing, below it
    [InlineData(0xC067300000000000UL, 0x0000000000000000UL)] // minus 185.5: nothing
    [InlineData(0x7FF0000000000000UL, 0x7FF0000000000000UL)] // infinity
    [InlineData(0xFFF0000000000000UL, 0x7FF8000000000000UL)] // the infinity below nothing
    [InlineData(0x7FF8000000000000UL, 0x7FF8000000000000UL)] // not a number
    [InlineData(0xFFF8000000000001UL, 0xFFF8000000000001UL)]
    [InlineData(0x7FF0000000000001UL, 0x7FF8000000000001UL)] // a signaling one
    public void Gamma_WhenTheNumberIsNoOrdinaryOne_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Act
        var sut = SpecialFunctions.Gamma(BitConverter.UInt64BitsToDouble(number));

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x3950007B472CCAEFUL, 0x468FFF097911E012UL)] // below a quarter in size
    [InlineData(0xB95011036AE459FDUL, 0xC68FDE1D326E9F39UL)] // below a quarter in size
    [InlineData(0x395022B41EA3FC00UL, 0x468FBB2D09CC5481UL)] // below a quarter in size
    [InlineData(0xB950336BB9031966UL, 0xC68F9A6EF81364F9UL)] // below a quarter in size
    [InlineData(0x3950515555450400UL, 0x468F60801F7FE0A0UL)] // below a quarter in size
    [InlineData(0xB9506766C0A528BAUL, 0xC68F364A114AD7D8UL)] // below a quarter in size
    [InlineData(0x395079E26B74326FUL, 0x468F13467A0EDE79UL)] // below a quarter in size
    [InlineData(0xB9509107683EE29EUL, 0xC68EE7DC735D7D29UL)] // below a quarter in size
    [InlineData(0x3950A4344AC3DFFFUL, 0x468EC43FE38F8EF3UL)] // below a quarter in size
    [InlineData(0xB950B1C758807525UL, 0xC68EAB3BA1013D6BUL)] // below a quarter in size
    [InlineData(0x40100393749A93ACUL, 0x40181B0568285758UL)] // between four and eleven and a half
    [InlineData(0x40102DE8DCBF89AEUL, 0x401965C84629DF4FUL)] // between four and eleven and a half
    [InlineData(0x40106AF070338F6AUL, 0x401B67F7BC29E567UL)] // between four and eleven and a half
    [InlineData(0x4010B26C5E9ADB0AUL, 0x401DFFB8F1003B5EUL)] // between four and eleven and a half
    [InlineData(0x40111BCAA0619283UL, 0x40212DAC8FF86AAFUL)] // between four and eleven and a half
    [InlineData(0x40115F4A89CE2D03UL, 0x4022C3F1654B700BUL)] // between four and eleven and a half
    [InlineData(0x4011B3385E5B0923UL, 0x4024FA3BF3BABAF6UL)] // between four and eleven and a half
    [InlineData(0x4011F5367B365737UL, 0x4026ED06EB2B6ABFUL)] // between four and eleven and a half
    [InlineData(0x401241D5B81461A2UL, 0x402973052F252F8FUL)] // between four and eleven and a half
    [InlineData(0x401271AFA1D48A6CUL, 0x402B2EE30A36A120UL)] // between four and eleven and a half
    [InlineData(0x402702C0522E0909UL, 0x4166FDA2735367F8UL)] // past eleven and a half
    [InlineData(0x402742EBF9661BF3UL, 0x416F1382B46908F0UL)] // past eleven and a half
    [InlineData(0x402775A3FC915C4AUL, 0x4173BC90C8AF0377UL)] // past eleven and a half
    [InlineData(0x4027B1B3C0608027UL, 0x417A3A731D7D71AFUL)] // past eleven and a half
    [InlineData(0x4027D956D7A18069UL, 0x417FA9E3D8F5F7BAUL)] // past eleven and a half
    [InlineData(0x40281B4BB7D98681UL, 0x4185AF0B05886777UL)] // past eleven and a half
    [InlineData(0x402845C324F2EFA8UL, 0x418A92565B78D5CEUL)] // past eleven and a half
    [InlineData(0x40287E3DE81F692AUL, 0x41916D16413EFF9FUL)] // past eleven and a half
    [InlineData(0x4028B014AB822589UL, 0x419628814DA86F35UL)] // past eleven and a half
    [InlineData(0x4029023EE72D448DUL, 0x41A07DE6F9D1BB4AUL)] // past eleven and a half
    [InlineData(0xC0257EABE44EE4BBUL, 0xBE8B63415271D3B5UL)] // between minus 170 and minus three
    [InlineData(0xC06487A4546FEA89UL, 0x83052B48AF08C8D2UL)] // between minus 170 and minus three
    [InlineData(0xC0644D0E384881A7UL, 0x83D4D250D0DEB6FBUL)] // between minus 170 and minus three
    [InlineData(0xC064FEE4A4F7962EUL, 0x0177797CE1EEDAADUL)] // between minus 170 and minus three
    [InlineData(0xC06474819B2E935CUL, 0x03451A918C71CC60UL)] // between minus 170 and minus three
    [InlineData(0xC063F8606D879269UL, 0x051386551E476F40UL)] // between minus 170 and minus three
    [InlineData(0xC063AB2E19D73816UL, 0x06274DEC80FB1D19UL)] // between minus 170 and minus three
    [InlineData(0xC06380DBE6C3CE71UL, 0x86F8259A30EF3C66UL)] // between minus 170 and minus three
    [InlineData(0xC0634B69DC563553UL, 0x87843C5D306B7519UL)] // between minus 170 and minus three
    [InlineData(0xC062F97523374633UL, 0x08B7104CF655CD98UL)] // between minus 170 and minus three
    [InlineData(0x3FF0074DC07EE941UL, 0x3FEFF7981586391CUL)] // between minus three and four
    [InlineData(0x3FF046823959315AUL, 0x3FEFB0F75BFDDA64UL)] // between minus three and four
    [InlineData(0x3FF0979AA53051A7UL, 0x3FEF5BB8892CC66CUL)] // between minus three and four
    [InlineData(0x3FF0F9241B23B7F1UL, 0x3FEEFCCA884FBB2CUL)] // between minus three and four
    [InlineData(0x3FF1400D50FD1F1EUL, 0x3FEEBCB8E98DDD6AUL)] // between minus three and four
    [InlineData(0x3FF1569BC757955CUL, 0x3FEEA92EA99C6CA0UL)] // between minus three and four
    [InlineData(0x3FF1A66F0B21E931UL, 0x3FEE672DF1276B98UL)] // between minus three and four
    [InlineData(0x3FF1B298600DCFDFUL, 0x3FEE5D8B9A549370UL)] // between minus three and four
    [InlineData(0x3FF1FF5A7ECBDF53UL, 0x3FEE233ABA3C7993UL)] // between minus three and four
    [InlineData(0x3FF23C60418ADC3BUL, 0x3FEDF7DA95529999UL)] // between minus three and four
    [InlineData(0xC065483A2424B27DUL, 0x803CB9D279AEF30CUL)] // below minus 170, too small to hold in full
    [InlineData(0xC065BC2D8AF4C8A2UL, 0x000000001DD077D7UL)] // below minus 170, too small to hold in full
    [InlineData(0xC065BA82D7F04A7CUL, 0x000000001BDC1E16UL)] // below minus 170, too small to hold in full
    [InlineData(0xC065DFFEEA5277B7UL, 0x800000005115CC56UL)] // below minus 170, too small to hold in full
    [InlineData(0xC0659D29D5DC21D8UL, 0x8000001708C5B502UL)] // below minus 170, too small to hold in full
    [InlineData(0xC0659ABCC485DD14UL, 0x80000012F2E3AFFDUL)] // below minus 170, too small to hold in full
    [InlineData(0xC0659FF68A9ABFD7UL, 0x80000457DE5E1A62UL)] // below minus 170, too small to hold in full
    [InlineData(0xC0657B323CD05BCCUL, 0x00000CEB6DADD0C4UL)] // below minus 170, too small to hold in full
    [InlineData(0xC0657E24DAA11F6EUL, 0x00001428011D10A8UL)] // below minus 170, too small to hold in full
    [InlineData(0xC0655E2A3931F6CCUL, 0x800DA5160FB324CEUL)] // below minus 170, too small to hold in full
    public void Gamma_WhenTheQuickWayCannotSettleTheNumber_ShouldGiveWhatTheOriginalGives(ulong number, ulong expected)
    {
        // Arrange: numbers of the original's list of the cases hardest to
        // round, each so near half way between two doubles that its
        // stretch's quick way gives it up. A quick way settles all but
        // one number in some tens of thousands, so numbers spread evenly
        // hardly hold one.
        var x = BitConverter.UInt64BitsToDouble(number);

        // Act
        var sut = SpecialFunctions.Gamma(x);

        // Assert
        BitConverter.DoubleToUInt64Bits(sut).ShouldBe(expected);
    }

    [Fact]
    public void Gamma_WhenTheExactWayCannotSettleTheNumber_ShouldGiveWhatTheOriginalGives()
    {
        // Arrange: each number the original keeps the gamma of in a table,
        // since its exact way cannot tell which way it rounds, and what
        // the original gives of it.
        ReadOnlySpan<ulong> cases =
        [
            0xC0648BA8E27D09ADUL, 0x82F0B34F909C5C92UL,
            0xC061FE464BBE8B7AUL, 0x0C5F6E94380A86BFUL,
            0xC05DFE438A574B34UL, 0x16FE0EFC1FFA409EUL,
            0xC05C008ED7E2BE92UL, 0x9A82820DD1286D5EUL,
            0xC05BCC2B6AF0EBAEUL, 0x1A95742E6CA2FE43UL,
            0xC052C0358D14DACEUL, 0x29BC8E82E0E0A4F6UL,
            0xC04F126EDDE91B5BUL, 0xAE4F4CDD1A52B2E3UL,
            0xC04D97DE88BDA2DFUL, 0x2F62227EB4F08B21UL,
            0xC04CE749A6427FDDUL, 0x2FE30D786820381FUL,
            0xC04CCB10C3D47943UL, 0x2FEB9E53A96C9939UL,
            0xC04C9CC11ABA9632UL, 0x301644A102FA86B0UL,
            0xC04B93B0669B1556UL, 0x30E03A95AAB1BC81UL,
            0xC0467893C596EF0CUL, 0xB491BD662D0BC936UL,
            0xC03AE39C32C36E42UL, 0xBA582B46D1BABD86UL,
            0xC038D5826734A060UL, 0xBAEAE95B301E8BF3UL,
            0xC03849B47BDA8526UL, 0xBB08C2973252464CUL,
            0xC030BA2ACF2DE6B2UL, 0xBD1CA9739FD7435EUL,
            0xC02F49BB1A25A54EUL, 0x3D5FBF8E7755E967UL,
            0xC029057EDE749837UL, 0xBE1EB68BF9D04126UL,
            0xC0265509F6AED026UL, 0x3E7C3791F14051E1UL,
            0xC025F353A2D26238UL, 0xBEB20E6A9093E033UL,
            0xC023BE29766CCCACUL, 0x3EC8FAD89ADE334BUL,
            0xC01E33CFDFB73BCDUL, 0x3F2ABE0430ABE7DEUL,
            0xC01E11A9D07E14AAUL, 0x3F2C58EE82102E50UL,
            0xC019945148859D80UL, 0xBF61D4187D2D1E32UL,
            0xC013FC07C80057FDUL, 0xC0014FD6B28FB843UL,
            0xC00CA5042FD026BEUL, 0x3FCFE72B07F8530AUL,
            0xC004F977A4A186E9UL, 0xBFEC7082ECDE156AUL,
            0xC002DB99B79DFE45UL, 0xBFF394DA6C1B5E01UL,
            0xBFFD71C18BBA5E34UL, 0x400E1E710F476C6BUL,
            0xBFF9B4CF5C6B37EDUL, 0x400285A86B08ACA2UL,
            0xBFF4C20C91B866FFUL, 0x400AD49175AE3FA8UL,
            0xBFF3DEA2DB193059UL, 0x40102D76EC3DA035UL,
            0xBFF2147794F4B43BUL, 0x401DCAA532EA5C3BUL,
            0xBFEF4180137777F0UL, 0xC045BAB35FF72E22UL,
            0xBFE89C1327CD62E6UL, 0xC01481A01786E770UL,
            0xBFE74A9509402866UL, 0xC012378573C2914EUL,
            0xBFE0AA724E38E0C9UL, 0xC00C648650A45953UL,
            0xBFDEE9A5AC162DC1UL, 0xC00C69D8A8FA985EUL,
            0xBFDDE31773767DB1UL, 0xC00C883C55F5D3A2UL,
            0xBFD0E17B51A5C1CBUL, 0xC012DE378F77FF2DUL,
            0x3FDC05AA42CB27FEUL, 0x40002F80F15C9486UL,
            0x3FE38828FBBE1340UL, 0x3FF774353BE6BFA6UL,
            0x3FE5F35406CD1260UL, 0x3FF522440EDB9679UL,
            0x3FF09EF8F46EE74BUL, 0x3FEF5443DA4BC3BEUL,
            0x3FF0A9070C11F0C7UL, 0x3FEF4A2ABF00601AUL,
            0x3FF94FCB07AB7F61UL, 0x3FEC88182E08D193UL,
            0x3FFBCA8EA6404514UL, 0x3FED512DC4822B38UL,
            0x3FFE0C9A45452D7CUL, 0x3FEE8ACD192E461EUL,
            0x400616CD9EA484ABUL, 0x3FF9F85CCE39E731UL,
            0x401A1D899263D9A1UL, 0x4072F2FB8E4D1274UL,
            0x401B163C719149AFUL, 0x407D76E1EDE08821UL,
            0x40543714B74FE055UL, 0x588ECC3784CE1FF0UL,
            0x405676921A72FECFUL, 0x5C276E0E21EE3989UL,
            0x405F3505BA057812UL, 0x6AE068712884FB42UL,
            0x406303ED951D4340UL, 0x76FFB70D4503E49BUL,
            0x4063A0B358E9E93BUL, 0x79381A5FA517374FUL,
        ];

        for (var index = 0; index < cases.Length; index += 2)
        {
            // Act
            var sut = SpecialFunctions.Gamma(BitConverter.UInt64BitsToDouble(cases[index]));

            // Assert
            BitConverter.DoubleToUInt64Bits(sut).ShouldBe(cases[index + 1], $"gamma of the number of bits {cases[index]:X16}");
        }
    }

    [Fact]
    public void Gamma_WhenTheNumberIsWhole_ShouldGiveTheProductOfTheWholeNumbersBelowItRoundedOnce()
    {
        // Arrange: the products in whole numbers of any size, so with none
        // of the library's arithmetic. Gamma of 172 is past the largest
        // number there is.
        var product = BigInteger.One;

        for (var whole = 1; whole <= 171; whole++)
        {
            // Act
            var sut = SpecialFunctions.Gamma((double)whole);

            // Assert
            sut.ShouldBe(RoundOnce(product), $"gamma of {whole}");
            product *= whole;
        }
    }

    [Fact]
    public void Gamma_WhenGivenAWholeNumberAsSuch_ShouldBeTheFunctionOfDoublePrecision()
    {
        // Act: the language picks a function by the kind of number given.
        // With a function of single precision beside this one it took a
        // whole number for one of single precision, and gave infinity.
        var sut = SpecialFunctions.Gamma(170);

        // Assert: the product of the whole numbers up to 169, which only
        // a double holds.
        sut.ShouldBeOfType<double>();
        sut.ShouldBe(4.269068009004705E+304);
    }

    [Fact]
    public void Gamma_WhenFirstCalled_ShouldBeMarkedToBeCompiledInFull()
    {
        // Arrange: the platform runs a method without the mark in a first,
        // unoptimized form until it has been called often and the program
        // has gone quiet, which a short program never does.
        var function = typeof(SpecialFunctions).GetMethod(nameof(SpecialFunctions.Gamma), [typeof(double)]);

        // Act
        var marks = function.ShouldNotBeNull().MethodImplementationFlags;

        // Assert
        marks.HasFlag(MethodImplAttributes.AggressiveOptimization).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0x3FF0000000000000UL, (int)FloatingPointStatusFlags.None)] // of one, exact
    [InlineData(0x4037000000000000UL, (int)FloatingPointStatusFlags.None)] // of 23, the last whole number whose gamma is
    [InlineData(0x4038000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of 24
    [InlineData(0x3FE0000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of a half
    [InlineData(0x3FB999999999999AUL, (int)FloatingPointStatusFlags.Inexact)] // of a tenth
    [InlineData(0x4024800000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of ten and a quarter
    [InlineData(0xC024800000000000UL, (int)FloatingPointStatusFlags.Inexact)] // and of that below nothing
    [InlineData(0x3800000000000000UL, (int)FloatingPointStatusFlags.Inexact)] // of two to the minus 127th, a power of two
    [InlineData(0x0000000000000000UL, (int)FloatingPointStatusFlags.DivideByZero)] // of nothing
    [InlineData(0x0000000000000001UL, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))] // of the least number there is
    [InlineData(0x0004000000000000UL, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))] // of two to the minus 1,024th
    [InlineData(0x8004000000000000UL, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))]
    [InlineData(0x4065766666666666UL, (int)(FloatingPointStatusFlags.Overflow | FloatingPointStatusFlags.Inexact))] // of 171.7
    [InlineData(0xC067100000000000UL, (int)(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact))] // of minus 184.5
    [InlineData(0xC066300000000000UL, (int)(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact))] // of minus 177.5, too small to hold in full
    [InlineData(0xBFF0000000000000UL, (int)FloatingPointStatusFlags.Invalid)] // of a whole number below nothing
    [InlineData(0xFFF0000000000000UL, (int)FloatingPointStatusFlags.Invalid)] // of the infinity below nothing
    [InlineData(0x7FF0000000000000UL, (int)FloatingPointStatusFlags.None)] // of infinity
    [InlineData(0x7FF0000000000001UL, (int)FloatingPointStatusFlags.Invalid)] // of a signaling value
    [InlineData(0x7FF8000000000000UL, (int)FloatingPointStatusFlags.None)] // of a quiet one
    public void Gamma_WhenToldWhereToTellFlags_ShouldRaiseThoseTheOriginalRaises(ulong number, int expected)
    {
        // Arrange
        var flags = default(StickyFloatingPointStatusFlagSink);

        // Act
        _ = SpecialFunctions.Gamma(BitConverter.UInt64BitsToDouble(number), ref flags);

        // Assert
        ((int)flags.Value).ShouldBe(expected);
    }

    // The double nearest a whole number of any size, a tie going to the
    // one whose last bit is clear.
    private static double RoundOnce(BigInteger value)
    {
        var length = (int)value.GetBitLength();
        if (length <= 53)
        {
            return (double)(ulong)value;
        }

        var shift = length - 53;
        var kept = (ulong)(value >> shift);
        var rest = value & ((BigInteger.One << shift) - 1);
        var half = BigInteger.One << (shift - 1);
        if (rest > half || (rest == half && (kept & 1) == 1))
        {
            kept++;
        }

        return Math.ScaleB((double)kept, shift);
    }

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
