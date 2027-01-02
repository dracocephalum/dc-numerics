// SPDX-License-Identifier: Apache-2.0 AND MIT
// Part of Dracocephalum.Numerics. Ported from the CORE-MATH project's
// src/binary32/erf/erff.c and erfc/erfcf.c
// (https://core-math.gitlabpages.inria.fr/), whose notices follow and are
// kept with it:
//
// erff.c: Copyright (c) 2022-2025 Alexei Sibidanov.
// erfcf.c: Copyright (c) 2023-2025 Alexei Sibidanov.
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

#nullable enable

using System;
using System.Runtime.CompilerServices;

namespace Dracocephalum.Numerics.Functions;

/// <summary>
/// The error function and its complement in single precision, rounded
/// correctly: the number a <see cref="float"/> can hold that is nearest
/// the true value, for every number. <see cref="SpecialFunctionsF"/> is
/// what a caller uses.
/// </summary>
/// <remarks>
/// <para>
/// Each is worked out in double precision and rounded once. The error
/// function is a polynomial about nothing below seven sixteenths, and
/// from there one about the middle of each sixteenth, up to where it
/// rounds to one. The complement next to nothing is one less a
/// polynomial; elsewhere it is the exponential of minus the square,
/// which is the routine's own, by a table of two to each 128th, times
/// a polynomial in a quotient of the number; below nothing that is
/// taken from two.
/// </para>
/// <para>
/// A double has 29 bits more than the result, which settles every number
/// of the error function, and every one of the complement but one: what
/// that gives is written where it is met. There are few enough numbers
/// of single precision for every one to have been tried, which is how
/// that is known.
/// </para>
/// <para>
/// Each step is as the original writes it, none fused: with no exact way
/// behind it, the double worked out is to be the original's to the bit.
/// </para>
/// </remarks>
internal static class ErrorFunctionF
{
    // A part so small that one less it is one, rounded.
    private const double ErfTinyPart = 2.9802322387695312E-08;

    // Up to this in size the error function is too small to hold in full.
    private const double ErfUnderflowsUpTo = 1.0417547056468198E-38;

    // Below seven sixteenths: the terms of odd degree, in the square.
    private static ReadOnlySpan<double> ErfNearNothing =>
    [
        1.1283791670955126, -0.3761263890317818, 0.1128379167034242, -0.026866170388309935,
        0.0052239723351509325, -0.0008547734406051549, 0.00012018447509482211, -1.3721145267025539E-05,
    ];

    // From there, a polynomial of degree seven about the middle of each
    // sixteenth, 56 of them of eight numbers.
    private static ReadOnlySpan<double> ErfPolynomials =>
    [
        0.4926134732179379, 0.905793136775116, -0.4245905328608717, -0.16924650407296887, 0.18119731439766232, 0.016799455750244524, -0.05092353101494468, 0.0028189848078158763,
        0.5475284453995446, 0.8509139048933373, -0.4520480119724041, -0.12353763072512959, 0.18349734265047696, -0.001931893142801651, -0.04857222055475334, 0.00782890459292042,
        0.5989173865943507, 0.7931389715344578, -0.47092626434679835, -0.07797134420899338, 0.1801231551170506, -0.01938784142771208, -0.04418068310751306, 0.012105413837424785,
        0.6466327080067081, 0.7335336365391646, -0.48138144897751484, -0.03390682825393348, 0.1715861542963612, -0.03486931103952922, -0.03811764092997663, 0.01544200123525656,
        0.6905924687003268, 0.6731283024985062, -0.4838109674200044, 0.007449987720410431, 0.15859297905578715, -0.04783047088142809, -0.030825391703067067, 0.01771005274651081,
        0.7307772924108472, 0.6128902939630438, -0.47882054215834935, 0.04508893438412494, 0.14199398096472582, -0.057899791962494104, -0.022784650917334715, 0.018862586408709678,
        0.7672256612323416, 0.5537002382507722, -0.4671845760242959, 0.07822457792771331, 0.12272719925514923, -0.06488779565448986, -0.014479299072080593, 0.018931025659311967,
        0.8000278941642333, 0.4963336857804947, -0.449802402739206, 0.10631105639249756, 0.10176194005833371, -0.06878201302498596, -0.0063639259802374245, 0.018015881670963955,
        0.8293191505933152, 0.44144831841852705, -0.42765305846892365, 0.12904316078625924, 0.08004574347896558, -0.06973066731435396, 0.0011634788440777004, 0.016272717737345847,
        0.8552718104429171, 0.3895767736555283, -0.40175104783348586, 0.14634492083187892, 0.05845792239887568, -0.06801736362057527, 0.0077819357929112525, 0.01389503862883128,
        0.87808757515181, 0.3411248209397411, -0.37310527290420986, 0.15834765451127528, 0.03777205774476212, -0.0640295670749994, 0.013260088620566789, 0.011095990722926325,
        0.8979896092070179, 0.29637438049741344, -0.34268287745155, 0.16535992453533385, 0.018628926693587164, -0.058223852582126694, 0.017460853750747827, 0.008090554623560873,
        0.9152150038717323, 0.25549068578278905, -0.31137927329914933, 0.16783209762723653, 0.0015204136487839254, -0.05109082874887952, 0.020338670246721237, 0.00507974412321688,
        0.9300077967861196, 0.21853276425487753, -0.2799951042028229, 0.1663182300879168, -0.013215908292348482, -0.043122314960366406, 0.021930485566038334, 0.0022379234421607075,
        0.9426127272442785, 0.18546634817174804, -0.24922040535687803, 0.16143783040824267, -0.025392568264442042, -0.03478284363015723, 0.022342010346704643, -0.00029606380825509344,
        0.9532698510280231, 0.15617832355458153, -0.21962576749951612, 0.15383971584616857, -0.034959956502336915, -0.0264869400348791, 0.021730977365108452, -0.002423714217684135,
        0.9622100841994912, 0.13049187367280624, -0.191659939457597, 0.14416973282841652, -0.04198799766641671, -0.018582972719691608, 0.020289153123537188, -0.004087805040330698,
        0.9696516951398423, 0.10818156296067474, -0.16565301828397275, 0.13304360184528274, -0.04664383265090778, -0.011343735055122334, 0.018224699511709484, -0.00526995971729982,
        0.9757977205900914, 0.08898772635666947, -0.1418241888811723, 0.1210256252347472, -0.049167564302606825, -0.004963367644346534, 0.015746207347497786, -0.005985576790581464,
        0.980834245966551, 0.07262966550325474, -0.12029288348981136, 0.10861350368635604, -0.04984792967583504, 0.00044019984475663525, 0.01304936946272983, -0.006276985496513256,
        0.9849294635082112, 0.05881729557689575, -0.10109222677268306, 0.09622907798551632, -0.048999455515149566, 0.004818399805752653, 0.010306874047771723, -0.0062056917467217644,
        0.9882334039122952, 0.04726102471937749, -0.08418370028116746, 0.08421446917817692, -0.04694227933010032, 0.008182030920952888, 0.007661736915695447, -0.005844578427291459,
        0.9908782275068627, 0.03767977408681662, -0.06947208347226315, 0.07283284457307204, -0.043985418995012925, 0.010589390996004632, 0.0052239404602482855, -0.005270641284931981,
        0.9929789587439347, 0.029807154664801713, -0.05681988857942559, 0.062272890182024226, -0.04041388740060916, 0.012133720215707683, 0.0030700270046512936, -0.004558840500791748,
        0.9946345516338942, 0.023395903761608296, -0.046060685530295575, 0.05265601517182094, -0.03647970498958211, 0.012930961556340355, 0.0012450878786196438, -0.0037773205965664566,
        0.995929182294753, 0.018220748170203777, -0.03701089472036193, 0.04404533721083494, -0.03239658256412336, 0.013108620909804976, -0.00023348258575818946, -0.0029841309437353475,
        0.9969336766479545, 0.014079902896030661, -0.029479796688224556, 0.036455581912286546, -0.028337840157266567, 0.012796265600024895, -0.0013711206608561846, -0.0022254020682695714,
        0.997706995124218, 0.010795436020481278, -0.023277658918860803, 0.029863156022595917, -0.024436996993197537, 0.01211796242092659, -0.002190720108715517, -0.0015348170953254647,
        0.9982977108714055, 0.008212734636995222, -0.018222004975576418, 0.02421580414752295, -0.02079040738204356, 0.011186744874436792, -0.0027272679424444036, -0.0009341362483086961,
        0.9987454324070189, 0.006199297344630813, -0.014142147067230512, 0.0194414162166166, -0.017461317417300278, 0.010101027053041023, -0.0030228888430427073, -0.0004344927763390742,
        0.999082135181434, 0.004643059175781691, -0.010882169943077325, 0.015455704144156798, -0.01448476413726484, 0.008942755077485971, -0.0031225730415550134, -3.817543522747409E-05,
        0.9993333785911928, 0.0034504285962259303, -0.008302593809551756, 0.012168601370730614, -0.011872817852758623, 0.007777006842302898, -0.0030707423369344036, 0.00025936263705818297,
        0.9995193952912413, 0.0025441865040150146, -0.006280960431709117, 0.009489351875802042, -0.009619765643548576, 0.00665271317263209, -0.002908703855881307, 0.0004674865761667974,
        0.9996560480693127, 0.0018613666092925042, -0.004711584229726473, 0.007330342851164416, -0.007706937325735031, 0.005604171409808525, -0.0026729573762086668, 0.0005985179132377602,
        0.999755656079938, 0.0013512072527286062, -0.003504693811745942, 0.005609797298487618, -0.0061069746975710324, 0.0046530473160884, -0.002394262167101102, 0.0006661379181482972,
        0.999827697014685, 0.0009732380744602357, -0.0025851636352860526, 0.004253481245918434, -0.004787433562402309, 0.0038106040477139265, -0.0020973327307732058, 0.0006841185047966412,
        0.9998793950076307, 0.0006955418854786037, -0.0018910045011603846, 0.0031955983631085285, -0.0037136816121056512, 0.003079949511136694, -0.0018010186419316083, 0.0006653656152865374,
        0.9999162059806266, 0.0004932130511370424, -0.0013717487984997085, 0.0023790465467580144, -0.0028511118775535536, 0.002458148252430024, -0.0015188199114472608, 0.0006213464495050986,
        0.9999422129760188, 0.00034701872224903227, -0.0009868344914258187, 0.001755200815837088, -0.002166731175259081, 0.0019380966981796372, -0.0012596119625042153, 0.0005617107762629116,
        0.9999604440533668, 0.00024225811122990498, -0.0007040626357942019, 0.0012833686530412333, -0.0016302073633598833, 0.0015101056693959851, -0.0010284637718540465, 0.0004942024239780144,
        0.9999731247687527, 0.00016780728923366131, -0.0004981778899445417, 0.0009300413107125055, -0.0012144706095426547, 0.0011631716338346787, -0.0008274657795117954, 0.0004247146969207602,
        0.9999818763079931, 0.00011533215079327046, -0.00034960058212242, 0.0006680404593916813, -0.0008959651386624035, 0.0008859457441433629, -0.0006565046313891318, 0.00035746461922862524,
        0.9999878691717033, 7.864969354836071E-05, -0.00024332248944276653, 0.0004756360699180941, -0.0006546419082469353, 0.0006674286665156035, -0.00051394552630094, 0.0002952337204821917,
        0.9999919410390806, 5.321704464506805E-05, -0.00016796629718520607, 0.000335690068744768, -0.00047377200005840116, 0.0004974302325766282, -0.0003972019337063714, 0.00023963641078976976,
        0.999994686164009, 3.5728233590487455E-05, -0.00011500025189011397, 0.0002348619626231739, -0.0003396474476539814, 0.0003668375830754914, -0.0003031874090858513, 0.0001913865559115603,
        0.9999965224480856, 2.380013452802453E-05, -7.809419143742666E-05, 0.0001628976655714613, -0.00024122249662388096, 0.00026773529294131634, -0.0002286549771307885, 0.0001505422894208187,
        0.9999977412324873, 1.57309283495336E-05, -5.260029168296787E-05, 0.00011201117407626997, -0.00016973517832097345, 0.0001934175001772904, -0.0001704364415821619, 0.00011671731569916309,
        0.9999985438768699, 1.031659468378863E-05, -3.51409006530862E-05, 7.636026365851498E-05, -0.0001183373819677336, 0.00013832664342989577, -0.00012559762473224564, 8.925352677013104E-05,
        0.9999990683566102, 6.713136195683939E-06, -2.3286191187812652E-05, 5.1611605046464615E-05, -8.17517675216287E-05, 9.794712602521396E-05, -9.152666900249411E-05, 6.735466331930696E-05,
        0.9999994084071948, 4.334326492452907E-06, -1.5305590433498795E-05, 3.4587135307086044E-05, -5.5966011335462916E-05, 6.867587301443768E-05, -6.597187588899757E-05, 5.018403856437541E-05,
        0.9999996271670344, 2.776673790460282E-06, -9.97867143984561E-06, 2.298167572213864E-05, -3.796894721119876E-05, 4.768587565057889E-05, -4.7043770337430147E-05, 3.69312731667477E-05,
        0.9999997668041688, 1.7649612458156294E-06, -6.4531395590728805E-06, 1.5141207255800815E-05, -2.5528952211500767E-05, 3.279374270214562E-05, -3.3193703352104246E-05, 2.6853795581592947E-05,
        0.999999855243107, 1.1131471046973298E-06, -4.139515798614595E-06, 9.891500546139689E-06, -1.7012154759834782E-05, 2.2338138923730696E-05, -2.3178752814561998E-05, 1.929891129454339E-05,
        0.9999999108201417, 6.96589658457181E-07, -2.6339796482601615E-06, 6.407627141663835E-06, -1.1236415488351412E-05, 1.5072796640709194E-05, -1.6020238500711028E-05, 1.3711750607540815E-05,
        0.9999999454743899, 4.32522354646929E-07, -1.6625078022828812E-06, 4.116002123591578E-06, -7.356264077611018E-06, 1.0075459881387709E-05, -1.0961006204555806E-05, 9.633629993370587E-06,
        0.9999999669144919, 2.6646929256788535E-07, -1.040895675245179E-06, 2.621842722345129E-06, -4.773815444797242E-06, 6.672536965258597E-06, -7.424843250365024E-06, 6.694478865307504E-06,
    ];

    // The one number the double cannot settle gives this and a little.
    private const double ErfcHardResult = 1.0000158548355103;

    // What is added to one next to nothing: below nothing, and above it.
    private const double ErfcAboveOne = 2.9802322387695312E-08;

    // And above nothing.
    private const double ErfcBelowOne = -1.4901161193847656E-08;

    // The smallest number of single precision.
    private const double SmallestSingle = 1.401298464324817E-45;

    // From this the complement is too small to hold in full.
    private const double ErfcUnderflowsFrom = 9.194549560546875;

    // Next to nothing the complement is one less an odd polynomial.
    private static ReadOnlySpan<double> ErfcNearNothing =>
    [
        1.1283791670955126, -0.37612638903148427, 0.11283791635934358, -0.02686604912025618,
        0.005206760160490499,
    ];

    // The exponential of minus the square: one over the logarithm of two.
    private const double OneOverLogOfTwo = 1.4426950408889634;

    // What is taken from the square over the logarithm of two, so that the
    // bits of the difference hold the power as a whole number of 128ths.
    private const double PowerShift = 1024.00390625;

    // The logarithm of two over 128, in two parts.
    private const double LogOfTwoOver128High = 0.005415212348111709;

    // Its low part.
    private const double LogOfTwoOver128Low = 1.2864023133262396E-14;

    // Two to each 128th.
    private static ReadOnlySpan<double> PowersOfTwoBy128ths =>
    [
        1.0, 1.0054299011128027, 1.0108892860517005, 1.016378314910953,
        1.0218971486541166, 1.0274459491187637, 1.0330248790212284, 1.0386341019613787,
        1.0442737824274138, 1.0499440858006872, 1.0556451783605572, 1.061377227289262,
        1.0671404006768237, 1.0729348675259756, 1.0787607977571199, 1.0846183622133092,
        1.0905077326652577, 1.0964290818163769, 1.102382583307841, 1.1083684117236787,
        1.1143867425958924, 1.1204377524096067, 1.1265216186082418, 1.1326385195987192,
        1.1387886347566916, 1.1449721444318042, 1.1511892299529827, 1.1574400736337511,
        1.1637248587775775, 1.1700437696832502, 1.1763969916502812, 1.182784710984341,
        1.189207115002721, 1.1956643920398273, 1.202156731452703, 1.2086843236265816,
        1.215247359980469, 1.2218460329727576, 1.22848053610687, 1.2351510639369334,
        1.241857812073484, 1.2486009771892048, 1.255380757024691, 1.2621973503942507,
        1.2690509571917332, 1.275941778396392, 1.2828700160787783, 1.2898358734066657,
        1.2968395546510096, 1.3038812651919358, 1.3109612115247644, 1.318079601266064,
        1.3252366431597413, 1.3324325470831615, 1.339667524053303, 1.3469417862329458,
        1.3542555469368927, 1.3616090206382248, 1.3690024229745905, 1.3764359707545302,
        1.383909881963832, 1.3914243757719262, 1.3989796725383112, 1.4065759938190154,
        1.4142135623730951, 1.4218926021691656, 1.42961333839197, 1.4373759974489824,
        1.4451808069770467, 1.4530279958490526, 1.460917794180647, 1.4688504333369818,
        1.4768261459394993, 1.4848451658727524, 1.4929077282912648, 1.5010140696264256,
        1.5091644275934228, 1.5173590411982147, 1.5255981507445384, 1.533881997840956,
        1.5422108254079407, 1.550584877685, 1.559004400237837, 1.567469639965553,
        1.5759808451078865, 1.5845382652524937, 1.593142151342267, 1.6017927556826934,
        1.6104903319492543, 1.6192351351948637, 1.6280274218573478, 1.6368674497669644,
        1.645755478153965, 1.6546917676561943, 1.6636765803267364, 1.6727101796415966,
        1.681792830507429, 1.6909247992693053, 1.7001063537185235, 1.709337763100463,
        1.718619298122478, 1.7279512309618377, 1.7373338352737062, 1.746767386199169,
        1.7562521603732995, 1.7657884359332727, 1.7753764925265212, 1.785016611318935,
        1.7947090750031072, 1.804454167806624, 1.8142521755003989, 1.8241033854070534,
        1.8340080864093424, 1.843966568958626, 1.8539791250833855, 1.864046048397789,
        1.8741676341103, 1.8843441790323345, 1.8945759815869656, 1.9048633418176741,
        1.9152065613971474, 1.925605943636125, 1.9360617934922943, 1.9465744175792332,
        1.9571441241754002, 1.9677712232331759, 1.978456026387951, 1.9891988469672663,
    ];

    // The exponential of what is left, less one.
    private static ReadOnlySpan<double> ExpSeries =>
    [
        -0.4999999999998181, 0.16666666666681407, -0.04166669845578799, 0.008333328785338493,
    ];

    // Two stretches, up to a little over two and past it, of 16 numbers: two
    // that turn the number into one between minus one and one, a term, and a
    // polynomial of degree twelve in that.
    private static ReadOnlySpan<double> ErfcRationals =>
    [
        0.8777023949849978, 3.7, 0.4634594459136497, -1.4411533473283251, 2.4804529237471646, -3.2268872806885516, 3.1822789433641323, -2.3097311555393483, 1.120893497742982, -0.24054063081368343, -0.0923431569772441, 0.07445755843308839, 0.001303398643906896, -0.016107485379421634, 0.0011106794945719596, 0.003590883161041724,
        4.304476145626969, 2.95, 0.1277870732084466, -0.2050575647371633, 0.11677187850253941, -0.05604779654508989, 0.021876078119428374, -0.006440300708301159, 0.0011412012141349293, 3.8348710612507015E-05, -8.722199940010998E-05, 1.5843323715748103E-05, 4.583168277792045E-06, -2.13078125377227E-06, -2.1255636530549933E-07, 2.2754647679221864E-07,
    ];

    /// <summary>Gives the error function of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest erf(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float Erf<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        var size = MathF.Abs(x);
        var bits = BitConverter.SingleToUInt32Bits(size);
        if (bits > 0x407ad444u || bits < 0x3ee00000u)
        {
            return GiveErfOfAFarOrSmallNumber(x, size, bits, ref flags);
        }

        // The sixteenth the number is in, and how far it is from the
        // middle of it.
        flags.Raise(FloatingPointStatusFlags.Inexact);
        double z = size;
        var v = Math.Floor(16.0 * z);
        var i = (int)(16.0f * size);
        z = (z - 0.03125) - (0.0625 * v);
        var c = ErfPolynomials.Slice((i - 7) * 8, 8);
        var z2 = z * z;
        var z4 = z2 * z2;
        var c0 = c[0] + (z * c[1]);
        var c2 = c[2] + (z * c[3]);
        var c4 = c[4] + (z * c[5]);
        var c6 = c[6] + (z * c[7]);
        c0 += z2 * c2;
        c4 += z2 * c6;
        c0 += z4 * c4;
        return (float)Math.CopySign(c0, (double)x);
    }

    /// <summary>Gives the complement of the error function of a number in single precision, rounded correctly, and tells the flags it raises.</summary>
    /// <typeparam name="TFlags">What is told the flags.</typeparam>
    /// <param name="x">The number.</param>
    /// <param name="flags">Is told each flag raised.</param>
    /// <returns>The number nearest erfc(x) that the type can hold.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float Erfc<TFlags>(float x, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        var bits = BitConverter.SingleToUInt32Bits(x);
        var size = bits & (~0u >> 1);
        if (bits > 0xc07547cau || size >= 0x4120ddfcu || size <= 0x3db80000u)
        {
            return GiveErfcOfAFarOrSmallNumber(x, bits, size, ref flags);
        }

        flags.Raise(x >= (float)ErfcUnderflowsFrom
            ? FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact
            : FloatingPointStatusFlags.Inexact);
        var sign = bits >> 31;
        double axd = MathF.Abs(x);
        var x2 = axd * axd;

        // The exponential of minus the square: the power of two is read
        // off the bits of the square over the logarithm of two, as a
        // whole number of 128ths, and is below nothing; below nothing
        // the result takes its sign with it.
        var shifted = BitConverter.DoubleToUInt64Bits((x2 * OneOverLogOfTwo) - PowerShift);
        var j = (long)(shifted << 12) >> 48;
        var scale = BitConverter.UInt64BitsToDouble((ulong)((j >> 7) + (0x3ff | (sign << 11))) << 52);
        var series = ExpSeries;
        var d = (x2 + (LogOfTwoOver128High * j)) + (LogOfTwoOver128Low * j);
        var d2 = d * d;
        var e0 = PowersOfTwoBy128ths[(int)(j & 127)];
        var f = d + (d2 * ((series[0] + (d * series[1])) + (d2 * (series[2] + (d * series[3])))));

        // The polynomial, in a quotient that brings the number between
        // minus one and one.
        var row = size > 0x40051000u ? 16 : 0;
        var t = ErfcRationals.Slice(row, 16);
        var z = (axd - t[0]) / (axd + t[1]);
        var z2 = z * z;
        var z4 = z2 * z2;
        var z8 = z4 * z4;
        var c = t[3..];
        var s = (((c[0] + (z * c[1])) + (z2 * (c[2] + (z * c[3])))) + (z4 * ((c[4] + (z * c[5])) + (z2 * (c[6] + (z * c[7])))))) +
            (z8 * (((c[8] + (z * c[9])) + (z2 * (c[10] + (z * c[11])))) + (z4 * c[12])));
        s = t[2] + (z * s);
        var r = (scale * (e0 - (f * e0))) * s;

        // Below nothing the complement is two less that of the size, and
        // the product above is below nothing there.
        return (float)((sign * 2.0) + r);
    }

    // The error function past where it rounds to one, of an infinity and
    // of what is no number; and below seven sixteenths, a polynomial
    // about nothing.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveErfOfAFarOrSmallNumber<TFlags>(float x, float size, uint bits, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (bits > 0x407ad444u)
        {
            var one = MathF.CopySign(1.0f, x);
            if (bits > 0xffu << 23)
            {
                if (bits < 0x7fc00000u)
                {
                    flags.Raise(FloatingPointStatusFlags.Invalid);
                }

                return x + x;
            }

            if (bits == 0xffu << 23)
            {
                return one;
            }

            flags.Raise(FloatingPointStatusFlags.Inexact);
            return one - ((float)ErfTinyPart * one);
        }

        if (x != 0)
        {
            flags.Raise(size <= (float)ErfUnderflowsUpTo
                ? FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact
                : FloatingPointStatusFlags.Inexact);
        }

        var c = ErfNearNothing;
        double s = x;
        var z2 = s * s;
        var z4 = z2 * z2;
        var z8 = z4 * z4;
        var c0 = c[0] + (z2 * c[1]);
        var c2 = c[2] + (z2 * c[3]);
        var c4 = c[4] + (z2 * c[5]);
        var c6 = c[6] + (z2 * c[7]);
        c0 += z4 * c2;
        c4 += z4 * c6;
        c0 += z8 * c4;
        return (float)(s * c0);
    }

    // The complement where it rounds to two or to nothing, of an
    // infinity and of what is no number; and next to nothing, one less
    // a polynomial.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static float GiveErfcOfAFarOrSmallNumber<TFlags>(float x, uint bits, uint size, ref TFlags flags)
        where TFlags : struct, IFloatingPointStatusFlagSink
    {
        if (size > 0x7f800000u)
        {
            if (size < 0x7fc00000u)
            {
                flags.Raise(FloatingPointStatusFlags.Invalid);
            }

            return x + x;
        }

        if (bits > 0xc07547cau)
        {
            if (bits == 0xff800000u)
            {
                return 2.0f;
            }

            flags.Raise(FloatingPointStatusFlags.Inexact);
            return 2.0f - (float)ErfTinyPart;
        }

        if (size >= 0x4120ddfcu)
        {
            if (size == 0x7f800000u)
            {
                return 0.0f;
            }

            flags.Raise(FloatingPointStatusFlags.Underflow | FloatingPointStatusFlags.Inexact);
            return (float)SmallestSingle * 0.25f;
        }

        if (size == 0)
        {
            return 1.0f;
        }

        flags.Raise(FloatingPointStatusFlags.Inexact);

        // The one number whose result in double precision is too near
        // half way between two numbers to round.
        if (bits == 0xb76c9f62u)
        {
            return (float)ErfcHardResult + (float)ErfcAboveOne;
        }

        // So near nothing that the complement is one.
        if (size <= 0x32e2dfc4u)
        {
            return 1.0f + (bits >> 31 == 0 ? (float)ErfcBelowOne : (float)ErfcAboveOne);
        }

        var c = ErfcNearNothing;
        double axd = MathF.Abs(x);
        var x2 = axd * axd;
        var f0 = (double)x * (c[0] + (x2 * (c[1] + (x2 * (c[2] + (x2 * (c[3] + (x2 * c[4]))))))));
        return (float)(1.0 - f0);
    }
}
