# Special functions

The functions of one number, in classes named by what mathematics
calls them: `ElementaryFunctions`, today the sine, the cosine and the
exponential, which the platform has but not with the same result on
every machine; and `SpecialFunctions`, today the error function, its
complement, the gamma function and its logarithm, which the platform
does not have.
Those two are of a number in double precision, and
`ElementaryFunctionsF` and `SpecialFunctionsF` of one in single
precision. Each decision is a heading that states it.

## A class is of one precision, and an F says single

`ElementaryFunctions` and `SpecialFunctions` take a `double` and give
one; `ElementaryFunctionsF` and `SpecialFunctionsF` take a `float` and
give one. It is the platform's own way, `Math` beside `MathF`.

- **Why not one class with a function of each**, as the library first
  had: the language picks the function by the kind of number given,
  and takes a whole number given as such to be of single precision. So
  `Gamma(170)` was the function of single precision, and infinity,
  where the caller meant a number of 305 digits; `Exp(1)` had seven
  digits of e. Nothing said so. With a class for each, `Gamma(170)` is
  the double there is to take.
- **A routine follows the same rule**: `GammaFunction` is of double
  precision and `GammaFunctionF` of single, `Exponential` and
  `ExponentialF`, `ErrorFunction` and `ErrorFunctionF`, each a class of
  the namespace `Functions`.
- **A test holds it**: each of the four classes has functions of its
  own precision alone.
- **A translator knows the kind of every number** and names the class
  that is of it.

## A function is the routine of a C library in long use, ported as it stands

The exponential in double precision is ported from FreeBSD's
`lib/msun/src/e_exp.c`. It is Sun's routine, the one most C libraries
descend from. The exponential in single precision and the error
function in both were ported so too, and are now the routines rounded
correctly:
[the exponential](#the-exponential-and-the-logarithm-in-single-precision-are-worked-out-in-double-and-rounded-once)
and
[the error function](#the-error-function-and-its-complement-in-double-precision-are-rounded-correctly-ported-from-the-core-math-project).

- **Why a port and not our own**: such a routine is a set of fitted
  polynomials whose every coefficient was chosen with its error in mind.
  Thirty years of use have found its faults; a new one would have its
  own to find.
- **Ported to the bit**: the coefficients are taken from the source by a
  script and not typed, and every expression is taken in the order the C
  takes it. Set beside the C routines compiled as they are, over 800,000
  numbers for each function in each precision, across every stretch and
  on either side of every place the formula changes, no result differed
  in any bit.
- **How near it is**: within one unit in the last place, which is the
  routine's own error, the same in the C.
- **The notice is kept**: each ported file opens with the notice of its
  source, and `NOTICE` at the root names the files, since the terms ask
  that the notice be preserved.
- **Not taken**: a routine built on a table and a short polynomial, which
  is faster and made to run over many numbers at once: [*No function of
  one number has a form over many
  numbers*](#no-function-of-one-number-has-a-form-over-many-numbers).

## The sine and the cosine are rounded correctly, ported from the CORE-MATH project

`Sin`, `Cos` and `SinCos`, in double precision, give the number a
`double` can hold that is nearest the true value, for every number there
is. They are ported from the [CORE-MATH
project](https://core-math.gitlabpages.inria.fr/), whose routines are
proven to round so, and are the first of the elementary functions to be
taken from it: [`PLANNED.md`](../../PLANNED.md) has the rest.

- **Why rounded correctly.** The standard for floating-point arithmetic
  recommends it of these functions, as it requires it of a sum or a
  square root: the true value, rounded once. It is then one answer
  whatever the machine, the method or the instructions used, where the
  systems' own libraries each give their own. Tried on eleven systems
  (Ubuntu 22.04 and 24.04 on x64 and 24.04 on Arm64, Alpine in the
  platform's image for .NET 10, FreeBSD 15.1, Windows Server 2022 and
  2025 and Windows 11 on Arm64, macOS 15 on Arm and on x64), the sine of
  50,000 numbers differed from the correctly rounded one in 1 of 1,000
  on Ubuntu, 3 of 100 on Windows, on Alpine and on FreeBSD, 4 of 100 on
  macOS on Arm and 16 of 100 on macOS on x64, never by more than three
  steps, and no two families of system agreed.
- **Why this source.** It is the one whose every function is proven to
  round correctly, with the numbers hardest to round found by search and
  kept beside each function; it is under the MIT licence; and built in
  its own C it is as fast as the systems' own or faster, where the
  processor has a fused multiply-add: its sine in 0.45 of the time of
  Linux's on x64, 0.67 on Arm64, and 0.61 of macOS's.
- **How it works.** A number is brought to within a small step of a
  multiple of pi over two to the 14th. The sine and the cosine of the
  multiple are read from two tables, each entry two doubles, and those
  of the step are two terms of a series. The sum comes with a bound on
  its error, and where the two ends of the bound round to one number,
  which is nearly always, that is the answer; otherwise it is worked out
  again in whole numbers of 128 bits.
- **Ported to the bit.** The tables are taken from the source by a
  tool, each double as a decimal that reads back to the same bits, and
  every sum and product is in the order the C writes it. Set beside the
  original
  built as it is, on Linux on x64 and on Arm64 and on macOS on Arm, on
  every number of the original's own lists of the hardest and each with
  the other sign, 3,951,850 for the sine, 2,215,484 for the cosine and
  163,094 for the two at once, no result differed in any bit. The check
  is [`tools/function-porting`](../../tools/function-porting/README.md)'s,
  started by hand and run again after any change to a port.
- **One class for three source files.** The original keeps the tables
  in each of `sin.c`, `cos.c` and `sincos.c`; here they are once, in
  `Functions/Trigonometric.cs`, with what the three
  share: the two ways a number is brought down, and the working out
  again. The file opens with the notices of all three.
- **The arithmetic of a number held as two doubles is a class of its
  own**, `PairArithmetic`: a sum that keeps what it leaves out, the sum
  of two such numbers and their product. The original writes them out
  in each source file; every port takes them from the one class, each
  written into its caller.
- **How a function is ported is written down**, as a rule of the
  repository: [`docs/rules/porting-a-function.md`](../rules/porting-a-function.md)
  has the steps, what holds a port to its original, and what was found
  to make one fast.
- **`SinCos` gives what `Sin` and `Cos` give.** Each being the one
  correct answer, the two at once cannot differ from each alone, where
  the platform's own call for both differs from its two calls on some
  systems. It costs about four fifths of the two.
- **How fast**, against each system's own on hosted machines, 50,000
  numbers between -10 and 10, the middle of nine rounds in turn, each
  function called outright with every method compiled in full: the sine
  and the cosine in half the time on Linux on x64, 0.6 on macOS on x64,
  and 0.7 to 0.9 on Linux on Arm64, on Windows on x64 and on Arm64 and
  on macOS on Arm. The two at once in 0.45 to 0.75 of the system's call
  for both on Linux on x64, by the processor, about 0.75 on Windows,
  0.85 on macOS and 0.9 on Linux on Arm64.
- **What made it so was found in the compiled code**, and none of it
  changes a bit of a result:
  - *The sign by a multiplication.* A result is negative for about every
    other number, so a jump on the sign is guessed wrong half the time,
    which cost more than all the arithmetic saved elsewhere. The result
    is multiplied by one or by one below nothing, taken from a table by
    the sign.
  - *One call.* The public function holds the quick way itself, where
    it was a stub that called it.
  - *One table.* The two tables of the quick way and the two signs are
    one after another, so the code holds one address and moves an index
    once to reach a row.
  - *Fused steps in the quick way.* A C compiler makes one fused step of
    a product and the sum it goes into, about fifteen times in the quick
    way, and the original is written to be right with or without that.
    The quick way here writes each of those steps fused, which took a
    fifth of its instructions away. What it gives is still held against
    the original on every one of the hardest numbers.
  - *Nothing kept across a call.* The two at once ask together whether
    the quick way has the sine and has the cosine, and the slow way is
    one call made last. Were each asked and mended in turn, what the
    quick way holds would have to outlast a call, and the compiler
    would save registers for it on the way in, on every call.
- **Each is compiled in full at its first call**, the public function
  and each method of the rare work. The platform first compiles a
  method quickly and without optimization, and in full only once it has
  been called thirty times and a tenth of a second has then passed with
  nothing new compiled. A program that runs briefly, or keeps meeting
  new code, runs that first form for most of its life, and a system's
  own function, which the platform's is, was compiled before the
  program began.
  - *Seen in a translated library's tests*, a few hundred short
    programs: with these functions in place of the system's, the whole
    took 1.045 of its time, and one program 1.66.
  - *Measured on four hosted machines*, each function called from a
    method the platform had not yet compiled in full, against the
    system's own called the same way: the sine took 2.2 to 6.3 times
    as long and the two at once 2.9 to 6.7 times; marked so, 0.74 to
    1.20 and 0.97 to 1.52.
  - *It costs a program that runs long nothing.* A caller compiled in
    full still has the function written in line, the same code as
    before: 0.47 to 0.72 of the system's for the sine on those
    machines, with or without the mark.
- **The sine and the cosine of a small number have quick ways that are
  the library's own**, below two to the minus 5th, about a thirtieth of
  a radian. They are the one place the routine is not the original's.
  - *Why.* The original settles a result by a bound on its error that
    is a fixed share of one. A sine as small as its number is settled
    the less often the smaller it is: three times in a hundred it is
    not at two to the minus 5th, and never below two to the minus
    10th, so every such sine was worked out the slow, exact way. On
    three hosted machines the original takes 3.6 to 6.4 times a
    system's own over numbers of sizes spread evenly from two to the
    minus 26th to two to the minus 5th. A translated library's tests
    that search by small steps took up to 1.46 of their time for it.
    Numbers spread evenly between -10 and 10 are nearly all of the
    largest size, and never showed it.
  - *How.* The sine is the number and a correction, the number cubed
    times four terms of the series; the cosine is one and a correction,
    the square times four terms. The bound is a share of the
    correction, eight parts in two to the 53rd, and where the two ends
    of it round to one number, that is the result. Where they do not,
    under three times in a thousand for the sine and eight for the
    cosine at the top of the range and hardly ever lower, the original's
    exact ways settle it as before.
  - *Why the bound holds* is written where each is worked out: what
    the series leaves out, and each rounded step, come to under five
    and a hundredth of those parts for the sine and three and a
    hundredth for the cosine, and the sum with the bound rounds away
    one more at most. The largest seen over 880,000 numbers of every
    size in the range, against the series summed exactly, was 3.73 for
    the sine and 2.38 for the cosine.
  - *What holds it.* A result is still the original's to the bit: the
    hardest cases of the three functions, 6.3 million, none differ.
    And a test holds the sine and the cosine of 235,000 small numbers
    against their series summed in whole numbers of 300 bits and
    rounded once, with none of the library's arithmetic; with either
    bound taken away it fails.
  - *What it gives.* Over those sizes the sine takes 0.22 to 0.92 of a
    system's own on the three machines, the cosine 0.24 to 0.74 and the
    two at once 0.36 to 0.96. On x64 and on macOS that is less than
    every other library of the suite; on Linux on Arm64 one of them
    takes 0.73 for the sine where this takes 0.92.
- **So has one of the two next to a multiple of a quarter turn**, of a
  number of any size: the sine next to a multiple of pi, the cosine
  next to an odd multiple of pi over two.
  - *Why, and where.* It is the same fault as a small number's. A
    bound that is a fixed share of one cannot settle a result below
    two to the minus 10th, whatever the number: the slow set of such a
    routine is the neighbourhood of every nought of its function. A
    count of how often the quick way gives up, by the size of the
    number and how far it is from the nearest multiple, showed that
    and nothing else: half of all sines and cosines within two to the
    minus 11th of a multiple at every size, one of the two every time,
    eleven in a hundred at two to the minus 8th, and three in a
    thousand far from every multiple. A search that closes on such an
    angle asks for little else. In a translated library's tests, one
    pair of lines that takes the sine and the cosine of a number a
    search is closing on made 22 million calls, 38 in a hundred of them
    with a result below two to the minus 10th.
  - *How.* What is left of the number after the multiple is kept in two
    doubles, with pi over two in three: the first product is exact in
    one fused step, the second is taken with what it leaves out, and
    the third makes the multiple itself, as nearly as a double holds
    it, no harder than its neighbours. The sine of what is left is its
    high part and a correction, the series as for a small number and
    the low part, with a bound that is a share of each and of what the
    reduction leaves unknown. The cosine of what is left, which the two
    at once want, is the small number's over again.
  - *Of a number of two to the 31st and over*, what is left comes from
    the original's exact way of bringing a number into range, which
    gives it within two to the minus 128th of a turn: its first 53
    bits and its next 53 are two doubles, and those times two pi in
    two doubles are what is left. The sine of that is worked out as for
    a smaller number.
  - *A number next to a multiple is not tried the first quick way.* One
    test of its index sends it to the call made last, which is the one
    call the quick way makes, so a number next to no multiple pays the
    test and no more. Tried the other ways round first: with a call of
    its own in the middle of the quick way, every number took a sixth
    longer; tried only after the quick way had given up, a number next
    to a multiple took half as long again, to twice as long.
  - *What holds it.* The hardest cases, none differ. A test holds the
    sine and the cosine next to multiples of every size up to two to
    the 30th, at every distance down to the multiple itself, and of
    numbers from two to the 31st to two to the 1,000th, against exact
    arithmetic: the multiple taken from the number with pi to 1,700
    bits and the series summed in whole numbers, rounded once. With the
    bound taken away, or the third double of pi, or a sign turned, or
    half of what is left of a large number, it fails. The largest error seen over 96,000 such numbers was 0.44 of
    the bound for the sine and 0.50 for the cosine.
  - *What it gives*, on three hosted machines, over a system's own: of
    whole multiples of a quarter turn the sine takes 0.73 to 1.23,
    where the original takes 2.1 to 2.8; next to one, 0.74 to 1.40,
    where the original takes 2.2 to 2.9; the two at once next to one,
    0.88 to 1.29 against 3.0 to 3.1. Numbers spread evenly take what
    they took. After it, the count of how often the quick way gives up
    is one in a thousand next to a multiple.
  - *Beside another library rounded correctly*, LLVM's C library, which
    keeps what is left in two doubles everywhere and bounds its error
    by a share of what the series adds: it takes 0.51 to 0.86 of a
    system's own for numbers spread evenly, where this takes 0.32 to
    0.82; 1.02 to 1.37 of whole multiples and 0.63 to 1.14 next to
    one. Its second try is in a number of 128 bits of its own. Of the
    original's hardest cases of the sine and the cosine, three
    million, it gives the bits the original gives of every number.
    The original's exact way is the one kept: it comes with its
    authors' proof and their list of those cases.
- **The exact way is one method, and its whole numbers of 128 bits a
  type of the library's**, `UInt128`, two halves with every operation
  written into its caller. The platform has such a type, and each of
  its operations is a call: some twenty in one sine, none written in
  line, and each run in its first, unoptimized form until a program has
  run a while. A test holds each operation against the platform's type.
  - *It has the platform's name on purpose.* Inside the library the
    name is the library's type, so the platform's is not come by
    unawares in the next port, and an operation the library's has none
    of does not compile where the platform's would quietly be slow.
  - *It stays internal*, since a caller that names both namespaces
    could not tell the two apart, and it is no whole replacement: it
    has what the exact way asks for and nothing else.

### Where the sine and the cosine in double precision stand

The two, and the two at once, are held to be done: what is left is
named under the trade-offs below, and each is a way of its own to
come and no mending of these.

- **A number goes one of five ways**, by its size and by how near a
  multiple of pi over two it is:

  | A number | Goes | Whose |
  |---|---|---|
  | below two to the minus 26th | given outright | the original's |
  | below two to the minus 5th | a few terms of the series | the library's |
  | next to a multiple of pi over two, of any size | the series of what is left, kept in two doubles | the library's |
  | any other below two to the 31st | two tables and two terms of a series | the original's |
  | any other of two to the 31st and over | the same, brought into range by a table of one over two pi | the original's |

  and what none of them settles, a few in a thousand, goes to the
  original's exact way, which settles every number there is.
- **How often the exact way is taken is counted**, by the library
  itself where the exact way begins, for each thread. The porting
  tool's `map` draws it: one or two in a thousand next to a multiple
  at every size from two to the minus 4th to two to the 44th, where it
  was one in two; three to five in a thousand of numbers of any size
  spread evenly, up to two to the 1,000th; and fifteen in a thousand
  just outside the reach of the way for a number next to a multiple,
  a sixty-fourth to a thirty-second of a radian from one, which is
  left. A test holds each kind under one in a hundred.
- **The bits are held three ways**: the original's lists of the
  hardest cases, 6.3 million; exact arithmetic, for each of the
  library's own ways; and two libraries rounded correctly, the
  original and LLVM's C library, over 321 million numbers of seven
  kinds a function, on three hosted machines, in which no block of
  numbers differs from either.
- **Against every other library the suite has**, on hosted machines:
  the quickest of numbers spread evenly of every size and of small
  numbers, and of whole multiples of a quarter turn; level with LLVM's
  C library next to one for the two at once, and behind it for one of
  the two alone in a case where every other number is next to a
  multiple; and behind it, half as long again, of a number of two to
  the 31st and over next to a multiple.

- **In nanoseconds a call**, on three hosted machines, 50,000 numbers a
  case and the fastest of several rounds, each function compiled in
  full. The tables elsewhere give each library over the system's own,
  and the systems' own differ: Linux's takes twice as long as Windows'
  over a very large number, so the same time reads as a smaller share
  there. Each cell is the system's own, the library's, LLVM's C
  library's and the original's, in that order.

  | The sine of | Linux on Arm64 | Linux on x64 | Windows on x64 |
  |---|---|---|---|
  | numbers spread evenly, -10 to 10 | 15.0, 12.2, 12.9, 9.6 | 15.0, 6.6, 9.7, 6.9 | 12.9, 8.6, 11.3, 8.1 |
  | the same, to a million | 16.0, 12.1, 17.6, 9.4 | 15.5, 6.5, 14.0, 6.8 | 13.2, 8.6, 16.1, 8.2 |
  | numbers of two to the 32nd and over | 60.5, 17.5, 17.5, 11.5 | 47.2, 10.8, 14.2, 9.4 | 26.4, 14.0, 16.1, 10.8 |
  | small numbers, sizes spread evenly | 4.5, 3.4, 4.1, 26.0 | 3.1, 1.8, 2.7, 23.8 | 7.2, 2.3, 2.4, 28.4 |
  | whole multiples of a quarter turn | 13.0, 15.4, 17.8, 28.9 | 12.6, 11.5, 14.9, 30.7 | 13.2, 15.4, 17.4, 37.2 |
  | numbers next to one | 11.3, 15.3, 12.9, 29.7 | 12.6, 11.4, 9.7, 31.6 | 13.0, 15.5, 11.3, 38.4 |
  | quarter turns of two billion and over | 55.5, 26.6, 17.8, 32.8 | 42.8, 21.4, 14.1, 33.8 | 23.5, 27.7, 16.0, 39.6 |

  The cosine takes what the sine takes, to within a nanosecond, but of
  small numbers, where the original's was never slow: 8.9, 6.2 and 7.6
  on the three. The two at once take 18.7, 11.5 and 15.2 of numbers
  spread evenly, against 19.9, 19.5 and 19.4 for the systems' own, and
  18.2, 14.3 and 18.8 next to a multiple, against LLVM's 18.3, 14.3
  and 16.6.
- **What is the platform's compiler and what is the routine** shows in
  the first row: the library over the original is 1.27 on Arm64 and
  0.96 and 1.06 on x64. The routine is the original's there; the rest
  is what the platform's compiler makes of it on a processor of the
  Arm kind.

### The sine and the cosine in single precision are worked out in double and rounded once

`Sin` and `Cos` of a number of single precision are the routines of
the project's `sinf.c` and `cosf.c`, in one class, `TrigonometricF`:
the two sources hold the same polynomials and the same table, the
cosine's turned by a quarter.

- **What the routine does.** The number is taken in sixteenths of a
  half turn. The whole sixteenths choose a sine and a cosine from a
  table of 32; what is left, below half a sixteenth, goes into two
  polynomials of four terms. All of it is in double precision, and the
  result is that double rounded once.
- **Three ways to the sixteenths, by the size of the number.** Up to
  nine and a half for the sine and thirteen for the cosine, one
  product with 32 over pi. Up to two to the
  26th, that constant in two parts, the product with the first exact.
  Past it, the number's 24 bits times 256 bits of one over pi in whole
  numbers, of which the whole turns fall away: the platform's product
  of two numbers of 64 bits, and the carries added by hand.
- **A very small number has a formula of its own in single
  precision**: the number less a sixth of its cube, and below two to
  the minus 25th the number less the smallest part; for the cosine,
  one less half the square.
- **No exact way**, as the other routines of single precision have
  none; so every step is the original's, none fused but the two it
  writes so.
  - *The original keeps eight numbers apart, and the library four.*
    Each was tried without: one of the sine's three and three of the
    cosine's five give the neighbour of the nearest, and are kept; the
    other four give the same, and are there for the other ways of
    rounding. Leaving them out takes three comparisons off every call.
- **Held on every number of single precision there is**,
  4,294,967,296 of each, against the original: none differs, with the
  eight kept apart and again with the four.
- **The two at once are the routine of `sincosf.c`**, which shares
  what is left of the number and the two polynomials between the sine
  and the cosine, and writes its sums another way than the two apart:
  the doubles differ, and both round to the nearest, so the two at
  once are what the sine and the cosine give, of every number. It
  keeps the same four numbers apart, of the original's six.
- **The tangent is the routine of `tanf.c`**, in the same class for the
  bits of one over pi it shares. It takes the number in quarter turns,
  by two of the three ways with constants an eighth the size, and is a
  quotient of two polynomials of four terms, or less one over it where
  the quarter turns are odd: chosen by a product with one and nothing,
  and no jump. Past 1.57 it is large next to every odd quarter turn,
  and still the nearest.
  - *The original keeps eight numbers of the tangent apart, and the
    library none.* Each was tried without: all eight give the same
    rounding to nearest. So the test of the result's last bits that
    sends a number to that table is left out too.
- **Both are held on every number there is**, none differing, with
  the numbers kept apart as the original has them and again as the
  library does. The check of every number takes a function of two
  results for it: both are taken in, the first before the second.

### The exponential and the logarithm in single precision are worked out in double and rounded once

`Exp` and `Log` of a number of single precision are the routines of
the project's `expf.c` and `logf.c`, each a class of its own,
`ExponentialF` and `LogarithmF`: the two sources share no table.

- **What the exponential does.** The number over the logarithm of two
  is rounded to a whole number of 64ths by adding a large number and
  taking it away, and the bits of the sum hold that whole number. Two
  to the 64ths is read from a table of 64, as bits, and the whole part
  is added to its power; two to what is left is a polynomial of degree
  three.
- **What the logarithm does.** A number is a power of two times a
  number between one and two, which is multiplied by one over the 64th
  nearest it, from a table of 65, leaving one and a little. The result
  is the power times the logarithm of two, the logarithm of the 64th
  from a second table, and a polynomial of degree three in the little.
  A number too small to hold in full has its bits moved up first, and
  its power taken down by as much.
- **Each has a second way, still in double precision**, and no exact
  way behind that. The quick result has a bound on its error, a share
  of the result for the exponential and a fixed size for the logarithm;
  where the two ends of the bound round to one number, that is the
  result.
  - *The exponential, where they do not*, works what is left out
    again from one over the logarithm of two in two parts, and takes a
    polynomial of degree five: 654,345 numbers of the four thousand
    million, and for 136,860 of them the result is another than the
    quick one.
  - *The logarithm, where they do not*, takes a polynomial of degree
    seven and adds the parts smallest first: 762,499 numbers, and for
    317,372 the result is another. Within two to the minus tenth of
    one, the power and the 64th are nothing and the polynomial is all.
  - *Eight numbers of the logarithm have a closer sum that a double
    holds as midway between two numbers of single precision.* What the
    last addition lost is then made large enough to be seen and added,
    which moves the sum to its side: for five of the eight the result
    is another for it. The tests name all eight.
- **A bound of fixed size does not make the logarithm slow next to
  one**, as it would a routine of double precision: the second way
  costs a few more products, where an exact way costs many times the
  quick one.
- **The exponential far below nothing falls along a line.** Below
  minus 103.28 the result is the smallest number there is or nothing,
  and a line through where the one becomes the other, rounded, gives
  which.
- **Every step is the original's, none fused**, as with the other
  routines of single precision.
- **Neither keeps a number apart**: the originals have no table of
  exceptions.
- **Held on every number of single precision there is**,
  4,294,967,296 of each, against the original: none differs.
- **The flags are the original's**, read from the processor after the C
  routine ran, of each number that is no ordinary case: inexact for
  every result but one that is exact, underflow from minus 87.34 down,
  overflow above 88.72, division by nothing for the logarithm of
  nothing, invalid for the logarithm of a number below nothing.
- **Tried by breaking it**: the second way of each taken out, the low
  part of one over the logarithm of two, the floor of the line, the
  way next to one, the mending of the midway sums and the excess of
  the logarithm of two, each in turn. A test failed for each.

### Trade-offs taken with a function rounded correctly

- **A result next to nothing of a number of two to the 31st and over
  takes half as long again as another library rounded correctly takes
  over it.** The multiple of such a number is too large to be taken
  away in doubles, so what is left is taken from the original's exact
  way of bringing a number into range, a whole number of 128 bits made
  two doubles, after the quick way has found the number to be next to
  a multiple. The suite has the case, quarter turns of two billion and
  over: the sine takes 0.42 to 1.23 of a system's own there, where it
  took 0.89 to 2.69 worked out the exact way and the original takes
  0.56 to 1.96; LLVM's C library, which brings every large number into
  range in two doubles, takes 0.28 to 0.74. Of large numbers spread
  evenly the library is the quicker of the two, 0.22 to 0.56 against
  0.25 to 0.66. An angle that size is rare in a program, and the
  original's way of bringing it into range is kept.
- **A part of the routine is the library's to keep right**, the quick
  ways for a small number and for one next to a multiple. A new
  version of the original is taken as it comes everywhere else; there
  it is laid beside what the library has, and the library's is dropped
  if the original has grown one.
- **A processor with no fused multiply-add works it out by the
  platform's stand-in**, which gives the same bits and is many times
  slower. Every Arm64 processor has one, and every x64 processor since
  about 2013.
- **About one and a quarter times the original C**, each on the same
  hosted machine: a sine in 10.2 ns against 8.3 on x64, 12.4 against 9.6
  and 6.2 against 5.1 on Arm64. What is left is the compiler's: a copy
  of a register before each fused step, a constant loaded by a step of
  its own, and a register saved on the way in.
- **A value that is no number is what each original gives of it**: one
  fixed quiet value from `Sin`, the number itself made quiet from `Cos`
  and `SinCos`. Each is some value that is no number, and no more is
  promised.
- **It no longer gives what a program built with a system's library
  gives.** A caller that is to match such a program to the bit, a
  translation checked against the reference compiler's build among them,
  differs from it in the last place of about one sine in a thousand on
  Linux, unless that build is linked with the original's C.
- **The exponential in double precision is still the older port**,
  within one unit in the last place and not rounded correctly, until
  it is taken from the same source.
- **The exponential in single precision no longer gives what the older
  library gives.** It was that library's routine for single precision,
  for a caller that was to match a program built with it; it is now
  the nearest number, as every other function is to be, and differs
  from the older one in the last place of some results.
- **The exponential and the logarithm in single precision are not yet
  timed.** The suite of benchmarks has no function of single
  precision.

## The gamma function in double precision is rounded correctly, ported from the CORE-MATH project

`Gamma` of a double is the routine of the project's `tgamma.c`, and
gives the number a `double` can hold that is nearest the true value,
for every number. The platform has no gamma function, so until this
one a program had the system's C library's or none.

- **What the routine does.** Each stretch of numbers has a quick way,
  worked in numbers held as two doubles, that gives its result with a
  bound on its error; where both ends of the bound round to one double
  that is the answer, and where they do not it is worked out again in
  three doubles.
  - *Below a quarter in size*: one over the number and a series. Below
    two to the minus 112th it is one over the number outright.
  - *From minus three to four*: a series about three and a half, of the
    number brought there a whole step at a time, over the product of
    the numbers it stepped across.
  - *Past four*: the exponential of the logarithm of gamma, which is a
    series in one over the number, longer up to eleven and a half.
  - *Below minus three*: pi over the gamma of one less the number and
    the sine of pi times it.
  - *A whole number above nothing*: the product of the whole numbers
    below it, read from a table.
  - *What has no ordinary result*: from a little over 171 it is past
    the largest number; below minus 184 it is nothing, with the sign
    gamma has there; nothing has the infinity of its sign; a whole
    number below nothing has none.
- **The logarithm, the exponential and the sine in it are the
  routine's own**, each to more bits than a function of a double gives,
  and none is a function a caller has. Porting `Log`, `Exp` or `SinPi`
  later replaces nothing here.
- **Where it is slow was told before it was measured, and it is
  nowhere.** Every bound of the routine is a share of its result, and
  the function has no nought, only poles, where its result is large.
  Counted over 20,000 numbers of each of nine kinds, the exact way is
  taken for 6 or 7 in a thousand below a quarter in size and for at
  most 5 in ten thousand of every other kind, next to a whole number and half way
  between two among them. A test holds each kind under one in a
  hundred.
- **The tests name the numbers a quick way gives up on.** A quick way
  settles all but one number in some tens of thousands, so 50,000
  numbers spread evenly hold none, and a fingerprint of them passed
  with a stretch's giving up taken out. Sixty numbers of the original's
  hardest cases, ten of each stretch, are held with what the original
  gives of them, and so is every one of the 57 numbers the original
  keeps in a table because its exact way cannot settle them. Each
  place a quick way gives up, and the table, was broken in turn and a
  test failed.
- **Gamma of a whole number is read from a table, which is the
  library's and not the original's.** The original multiplies its way
  up to the number in two doubles, a hundred nanoseconds and more, and
  a program that wants the product of whole numbers asks for little
  else. There are 171 such results below the largest number, so they
  are a table: each the product worked out in whole numbers of any
  size and rounded once, written by a script and not typed.
  - *It settles only what is proven*: the product of whole numbers is
    exact in whole numbers, and rounding it once is what rounding
    correctly is. A test works each out again, with none of the
    library's arithmetic, and fails with one digit of the table
    changed.
  - *It gives what the original gives*: the original's hardest cases
    and the numbers next to whole ones hold whole numbers, and none
    differs.
  - *When the original changes* there is nothing to lay it beside: the
    table is of mathematics and not of the routine.
- **A value that is no number has one sign here.** Of a whole number
  below nothing and of the infinity below nothing the original divides
  nothing by nothing, and the processor sets the sign of what that
  gives: set on x64, clear on Arm. The library gives the one with its
  sign clear on both, and the checks hold such a value as one value.
- **What the source writes out in its file is `PairArithmetic`'s**:
  the sum of two pairs whichever is the larger, the product of a pair
  and a double, the product of two pairs in full, and a polynomial
  whose terms are pairs, of a double and of a pair. The next source
  that writes them out takes them from there.
- **Held to the original** on three hosted machines, Linux on x64 and
  on Arm64 and macOS on Arm: its 1,091,076 hardest cases, of which none
  differs, and 412,876,800 numbers of nine kinds, in 6,300 blocks of
  which none differs. Two kinds were added for it, numbers spread over
  where gamma is neither past the largest number nor nothing, and
  numbers next to a whole one there. LLVM's C library has no gamma
  function of a double, so there is no second library to hold it
  against, as the sine and the cosine have.
- **How fast it is**, by the suite `functions` on hosted machines: the
  nanoseconds one call takes, and that over the original's built by
  the C compiler for the same processor. The system's own is its C
  library's, which is rounded correctly nowhere.

  | Numbers | Linux x64 | Linux Arm64 | Windows x64 |
  |---|---|---|---|
  | between one and three | 50, 1.20 | 45, 1.22 | 39, 0.97 |
  | between minus three and four | 53, 1.13 | 49, 1.18 | 41, 1.08 |
  | between four and twelve | 60, 0.99 | 46, 1.20 | 51, 1.39 |
  | between twelve and 171 | 54, 1.00 | 41, 1.24 | 43, 1.22 |
  | between minus 170 and minus three | 71, 1.14 | 59, 1.24 | 57, 1.23 |
  | small, of sizes spread evenly | 27, 1.25 | 25, 1.38 | 20, 1.32 |
  | whole, from one to 171 | 5, 0.05 | 4, 0.03 | 5, 0.04 |

  - *The bits are the original's* in every case on every machine: the
    suite's sums of the two's results are one.
  - *Against each system's own*: on Linux it takes 0.35 to 0.74 of the
    time on x64, and on Arm64 0.50 to 1.22 of it. On Windows the
    system's is quicker for a number up to twelve, where the library
    takes 1.27 to 1.56 of its time, and is some thirty times slower
    past that. Of a whole number the library takes a twentieth of any
    system's time and under.

### The gamma function in single precision is worked out in double and rounded once

`Gamma` of a number of single precision is the routine of the
project's `tgammaf.c`.

- **What the routine does.** Below two to the minus 18th it is one
  over the number and two terms of a series; elsewhere a series about
  two and seven eighths, of the number brought there by whole steps,
  times or over the product of the numbers it stepped across. All of
  it is in double precision, which has 29 bits more than the result,
  and the result is that double rounded once. It is past the largest
  number from a little over 35, and nothing below minus 42.
- **It has no exact way, and needs none**: there are few enough
  numbers of single precision for each to be tried. Three are so near
  half way between two numbers that the double cannot tell which way
  they round, and a table keeps what each gives.
  - *So every step is the original's, none fused.* With nothing to
    work a doubtful result out again, the double is to be the
    original's to the bit, on every machine.
  - *The original's table holds ten numbers, and the library's
    three.* Each was tried with the table taken out: seven give the
    same without it. They are there for the ways of rounding that are
    not to nearest, and one of them holds what would be wrong here.
- **Held on every number of single precision there is**,
  4,294,967,296 of them, against the original, on Linux on x64 and on
  Arm64 and on macOS on Arm: none differs, where the original is built
  fused and where it is not. The porting tool's `every` does that, and
  the workflow `Function check` runs it.
- **Gamma of a whole number is read from a table** of the 35 products
  of whole numbers below the largest number, each worked out exactly
  and rounded once, as in double precision; the original multiplies
  its way up in doubles, which gives the same for each.

### The logarithm of the gamma function is rounded correctly, and gives the sign of gamma where it is asked

`LogGamma` of a double is the routine of the project's `lgamma.c`: the
number nearest the logarithm of the size of gamma, for every number.

- **Two functions, as other libraries have them.** `LogGamma` gives the
  logarithm and nothing else, which is what the plain function gives in
  C, and in the libraries of most languages. Gamma is below nothing
  between some whole numbers below nothing, where its size alone has a
  logarithm, so `LogGammaWithSign` gives the sign with it, as a pair.
  The routine works the sign out either way. Where the original leaves
  it in a variable every caller shares, here it is in what is returned.
- **What the routine does.** Below a half in size, a series less the
  logarithm of the number. From a half to eight and a little, one of
  nineteen polynomials, each about the middle of its own stretch. Past
  that, the number less a half times its logarithm less one, and a
  series in one over the number. Below nothing, that of the number's
  size, less the logarithm of the size times the sine of pi times the
  number over pi. Where a quick way's bound does not settle a result it
  is worked out again in three doubles.
- **The logarithm in it is shared with the gamma function**:
  `PairLogarithm`, in two doubles and in three. The two sources write
  the first out alike, but for what the second does for a number too
  small to have an exponent of its own. The gamma function was held to
  its original again with the shared one: nothing differs.
- **The seventeen stretches about the noughts below nothing are one
  loop.** The function is nothing once between each two whole numbers
  from minus two down, and the original's exact way has a series about
  each of seventeen, written out seventeen times with other numbers.
  The numbers are tables here, lifted from the source by a script.
- **Held to the original** on three hosted machines, Linux on x64 and
  on Arm64 and macOS on Arm: its 3,236,318 hardest cases, of which none
  differs, and 412,876,800 numbers of nine kinds, in 6,300 blocks of
  which none differs. LLVM's C library has no such function of a
  double.
- **How fast it is**, by the suite `functions` on hosted machines: the
  nanoseconds one call takes, and that over the original's. The bits
  are the original's in every case.

  | Numbers | Linux x64 | Linux Arm64 | Windows x64 |
  |---|---|---|---|
  | between one and eight | 13, 1.24 | 23, 1.41 | 13, 1.09 |
  | between eight and a thousand | 9, 1.06 | 22, 1.21 | 10, 0.87 |
  | large, of sizes spread evenly | 7, 1.22 | 13, 1.28 | 11, 2.07 |
  | between minus a hundred and nothing | 31, 1.22 | 55, 1.27 | 27, 1.18 |
  | small, of sizes spread evenly | 8, 1.20 | 17, 1.23 | 9, 1.25 |
  | next to one and to two | 64, 1.25 | 107, 1.42 | 59, 1.17 |

  - *Against each system's own C library*, which is rounded correctly
    nowhere: from 0.34 to 1.8 of its time for every kind but the last,
    quicker than Windows' everywhere and slower than Linux's for a
    number past eight. Next to one and to two the library takes 8.3 to
    8.7 times Linux's own and 2.5 times Windows'.
- **Where it is slow was told beforehand in part.** Counted over 20,000
  numbers of a kind, the exact way is taken for at most 4 in a thousand
  of every ordinary kind. Two kinds were otherwise in the original:
  - *Next to a nought below nothing*, every number within some two to
    the minus 10th of it: what was foretold, since the result there is
    what is left of two that all but cancel. The quick way still gives
    such a number up, and what it goes to is shorter, below.
  - *Next to one and next to two*, where the function is nothing too:
    every number within some two to the minus 27th, and half of those
    from an eighth down to two to the minus 50th. That was not
    foretold: the original's bound there has a part that is no share
    of the result. The library has a bound of its own there, below.

### Next to one and to two the bound on the error is the library's own

The function is nothing at one and at two. About each, the routine
works out a polynomial of the function over the distance from the
nought, in two doubles, and multiplies it by the distance, which is
exact. The original's bound on the error of the product is a share of
the result and a part that is no share of it, which a result next to
nothing never gets under: such a number went the slow, exact way every
time, 59 to 107 nanoseconds where another number takes 13 to 23, and up
to nine times a system's own.

- **What the library does.** Within two to the minus 12th of one or of
  two, for a number above nothing, the bound is a share of the result
  alone: four times the share the original's bound has. Everything
  else is the original's, the polynomial, the product and the exact
  way a doubtful result goes to.
- **What it rests on.** The part of the original's bound that is no
  share of the result is for the polynomial, which is then multiplied
  by the distance: its error comes down with the result.
  - *This is an argument and a measurement, and no proof*, which the
    bounds of the sine next to nothing are: the polynomial's own error
    is not published with it, so what it is was measured.
  - *Measured against the exact way's result in three doubles*, over
    48 million numbers within two to the minus 12th of one and of two,
    of every distance down to two to the minus 52nd and up to the edge:
    the largest error seen is a fiftieth of the bound about one, and a
    thirteenth of it about two.
  - *Further out than two to the minus 12th the original's bound is
    kept*: its authors set it with little to spare, the error seen
    there being four fifths of it, and it settles such a number well
    enough.
- **Held to the original where it acts**: a fingerprint of 50,000
  numbers next to each nought, which fails with a bound a thousandth
  of this one; and a kind of number of its own in the check over many
  numbers, next to one and to two.
- **How often the exact way is taken there now**: 4 in a thousand,
  where it was one in two. A test holds it under one in a hundred. On
  the hosted machines a call there takes 16 to 27 nanoseconds, a third
  of the original's time, and the bits are the original's.
- **When the original changes**, this is laid beside its bound for the
  stretches about one and about two, `MiddleBoundShare` and
  `MiddleBoundFixed`: if its authors bring the fixed part down with
  the distance themselves, theirs is taken and this goes.

### Next to a nought below nothing the series about it is taken at once

Below nothing the function is nothing twice between each two whole
numbers from minus two down. The quick way cannot settle a number next
to such a nought, and the original's exact way then does two things: it
works the result out in three doubles, with three logarithms and a
sine to as many; finds the result small; and works it out afresh from
the number's distance from the nought and a series about it, for the
seventeen noughts it has such a series for. The first is then for
nothing, and is most of the time.

- **What the library does.** The quick way's result, with all it may
  be out by, says already whether the exact way would find the result
  under the size that sends it to the series. Where it does, the
  series is taken at once.
- **It is the original's result to the bit, by what it is**: the same
  series, of the same number, with the same table looked in after.
  Nothing new is worked out and no bound is the library's; the quick
  way's own bound, which is the original's, says which way the exact
  way would go. The quick result is taken a little larger than it is,
  so that a number at the very edge of that size goes the long way
  round, as it always did.
- **Held to the original where it acts**: a fingerprint of 50,000
  numbers next to the seventeen noughts, the doubles nearest each and
  their neighbours, and a kind of number of its own in the check over
  many numbers. With the series taken for numbers it is not for, 39
  tests fail.
- **Tried first, and not enough**: the gamma function's own result in
  two doubles, whose size is next to one where its logarithm is next
  to nothing. It is good to two to the minus 66th, which is less than
  the quick way here has already.
- **What is left**: a nought below minus ten and a half has no series,
  in the original or here. There the function is so steep that few
  doubles, or none, have a small result.

### The logarithm of the gamma function in single precision is worked out in double and rounded once

`LogGamma` and `LogGammaWithSign` of a number of single precision are
the routine of the project's `lgammaf.c`.

- **What the routine does.** Below a little under two thirds in size
  it is a quotient of two products less the logarithm of the number;
  from there to a little over three and a third, a quotient of two
  products times the distances from one and from two, where the
  function is nothing; past that, the formula for a number far out
  with up to eight terms of its series. Below nothing it is that of
  the number's size, less the logarithm of the size times the sine of
  pi times it. The logarithm and the sine in it are the routine's own,
  in double precision: it calls nothing of the library's.
- **It has no exact way**, as the gamma function in single precision
  has none, and for the same reason; so every step is the original's,
  none fused.
  - *The original's table holds 27 numbers, and the library's three.*
    Each was tried with the table taken out: 24 give the same without
    it, and are there for the ways of rounding that are not to
    nearest.
- **Held on every number of single precision there is**,
  4,294,967,296 of them, against the original: none differs, with the
  table of three as with the table of 27.
- **Next to three noughts between minus two and a little below minus
  three** the original has a series about each, and the library has
  them as it does. A test holds every number each is used for, some
  86,000 in all.

### Trade-offs taken with the gamma function

- **The sign given for a whole number below nothing is one, which in
  double precision is not the original's.** Gamma has no number there
  and so no sign. The original in single precision gives one, as musl's
  library does; the original in double precision gives one
  below nothing, but one again for such a number past where the result
  is a number. The library gives one in both precisions. No result is
  other for it, and the checks against the original hold results and
  not signs.
- **Parts of the routine in single precision change no result.** Over
  every number they are used for, the result is the same with the
  series about the third nought left out, with what the size of each
  nought leaves out dropped, and with the last term of a series
  dropped: double precision has enough to spare there. They are kept,
  the routine being the original's step for step; so a test cannot
  tell whether they are right, and what holds them is that they are
  read against the source.

- **Next to a nought below nothing a call still takes several times
  an ordinary one**: the quick way, which gives up, and then a series
  of some twenty-five terms in two doubles. A quick way that settled
  such a number outright would want a shorter series of its own about
  each nought, which is the library's to write and is not written.

- **The bound next to one and to two is the library's to keep, and
  rests on a measurement.** A result there is the original's so long
  as the bound holds, and what holds the bound is named above; a proof
  of it wants the polynomial's error, which its source does not give.
- **The original's table of numbers its exact way cannot settle is
  kept, and is not read.** Rounding to nearest, none of its nineteen
  numbers reaches it, and with the table left out none of the 3,236,318
  cases differs; it is there for the other ways of rounding. In single
  precision such entries are left out, every number being tried; in
  double precision there is no trying every number, so the table stays
  as the original has it.
- **The series about the noughts below nothing change no result that
  was tried**, the doubles nearest each nought among them: the three
  doubles of the exact way are enough there without them. They are
  kept, being part of what the original's authors prove it by, and the
  tests hold that they give what the original gives.

- **The function in single precision is not yet timed.** The suite
  `functions` takes numbers of double precision alone; `TODO.md` has
  what would close it.

- **The table of whole numbers is the library's to keep**, 171 doubles
  that the original has not: taken since it is of mathematics alone,
  proven by working each out, and many times quicker.
- **The port takes up to two fifths longer than the original**: a
  fifth to two fifths on Arm64, and on x64 from level to two fifths. It is what the platform's
  compiler leaves of it, as of the sine, and is the round of tuning's.
- **The quick ways call the routine's logarithm, exponential and sine
  as the original does**, each a call, where the rule of porting has
  nothing kept across a call. Writing them into their callers is the
  round of tuning's too.
- **One product of a pair and a double serves the quick ways and the
  exact one**, with its sum fused as a C compiler makes of it, where
  the rule has an exact way fused only as the original writes it. The
  original built for a processor that fuses is built so throughout,
  and the port is held to it on such a one.
- **Nothing holds it but the original**: no other library rounded
  correctly has the function in this precision.

## The error function and its complement in double precision are rounded correctly, ported from the CORE-MATH project

`Erf` and `Erfc` of a double are the routines of the project's `erf.c`
and `erfc.c`. They took the place of the routine of an older C
library, which was within one unit in the last place: of 63 numbers
the tests held that one to, 13 had a result one unit from the nearest.

- **The two are one class**, `ErrorFunction`: the complement's source
  holds the error function's tables and its ways again, to the letter,
  for where it is one less the error function.
- **What the error function does.** It is odd, so it is worked out of
  the size of the number: below two to the minus 61st it is the number
  times two over the square root of pi, in two doubles; below a
  sixteenth a polynomial about nothing; from there a polynomial about
  the middle of each sixteenth, 94 of them; past 5.92 it rounds to
  one.
- **What the complement does.** Below nothing it is one and the error
  function of the size; up to 2.88 one less the error function; past
  that the exponential of minus the square times a polynomial in one
  over the number, six of them, which is where it is small and one
  less a number next to one would have nothing left. Past 27.23 it is
  nothing. The exponential is the routine's own, in two doubles, by
  tables of two to each 64th and each 4,096th.
- **Each has an exact way** for what its quick way cannot settle, in
  two doubles good to some hundred bits, and six tables in all of the
  numbers that even it cannot: 245 of them.
  - *The tables are read*: with any one left out a test fails. That is
    not so of the logarithm of the gamma function, whose table changes
    nothing rounding to nearest.
- **Held against the original** on its own lists of the cases hardest
  to round, 131,910 for the error function and 237,272 for its
  complement, and over numbers of every kind: none differs. A kind was
  added for them, numbers spread evenly between minus six and 28,
  where the complement is neither two nor nothing.
- **The bound of the error function is a share of the result**, so it
  is taken the exact way as seldom next to nothing as anywhere: fewer
  than one number in 20,000, of every size.
- **The flags are those the older routine raised**, on every number
  the tests held it to.
- **How fast**, on hosted machines, a call in nanoseconds on Linux on
  x64, on Linux on Arm64 and on Windows, with the same bits as the
  original in every case:
  - *The error function* takes 8, 16 and 11 for a number between minus
    six and six, which is 1.1 to 1.2 of the original's time and 0.7 to
    1.1 of each system's own. For a number between minus one and one
    the systems' own take three to four tenths of that: they have a
    short way there, and rounding correctly has none.
  - *The complement up to two* takes 14, 23 and 19, and 10, 18 and 15
    below nothing: 1.0 to 1.4 of the original's, and from 0.9 to 1.9
    of each system's own.
  - *The complement far out* takes 34, 58 and 54, which is 1.2 to 1.5
    of the original's on Linux and 0.6 of it on Windows, and two to
    four times each system's own: the exponential in two doubles and
    a polynomial of degree 23 are what rounding correctly costs there.
  - *Between two and three*, where the exact way is taken often, 27,
    42 and 39: less than far out.

### The error function and its complement in single precision are worked out in double and rounded once

`Erf` and `Erfc` of a number of single precision are the routines of
the project's `erff.c` and `erfcf.c`. They took the place of the
older library's routines for single precision: of 69 numbers the tests
held those to, 12 had a result one unit from the nearest. The flags
are the same on every row.

- **What the error function does.** Below seven sixteenths a
  polynomial about nothing; from there one of degree seven about the
  middle of each sixteenth, 56 of them; past 3.92 it rounds to one.
- **What the complement does.** Next to nothing it is one less a
  polynomial. Elsewhere it is the exponential of minus the square,
  which is the routine's own by a table of two to each 128th, times a
  polynomial in a quotient of the number, one up to 2.08 and another
  past it; below nothing that is taken from two. Past 10.05 it is
  nothing.
- **Neither has an exact way**, as the gamma function in single
  precision has none: a double has 29 bits more than the result. So
  every step is the original's, none fused.
  - *One number of the complement is kept apart*, which the double
    cannot settle. It was tried without: the result is then the
    neighbour of the nearest, so it is kept.
- **Held on every number of single precision there is**,
  4,294,967,296 of each, against the original: none differs.
- **No level of accuracy chooses between two routines any longer.** A
  caller that was to give what a compiled program gives had the older
  routine, and one that wanted the nearest converted the function of
  double precision. There is now one result, the nearest, and a
  translation has no choice to make.

### Trade-offs taken with the error function

- **Between two and 2.88 the complement takes its exact way often**:
  for two numbers in a hundred up to two and a half, and one in five
  from there. It is still one less the error function there, with a
  bound that is a share of the error function, and so of one, while
  the complement has fallen to some two to the minus 14th: the bound
  is wide beside the result. It is the original's, and a way of the
  library's own there would want polynomials of its own. A test holds
  the two shares from both sides.
- **From 25.86 to 27.23 the complement is always worked out the exact
  way**, its result being too small to hold in full: the original's
  too.
- **One number the original keeps apart changes nothing here**: the
  one whose complement is too small for a table. Rounding to nearest,
  the exact way gives the same without it. It is kept, as the original
  has it.
- **The quick ways are fused only where the original writes it so.**
  The sine's and the gamma function's were fused further, as a C
  compiler makes of them; whether that pays here is the round of
  tuning's.
- **The port takes up to half as long again as the original on
  Arm64**, and up to two fifths on x64: the round of tuning's, as of
  the gamma function.
- **The complement far out takes two to four times a system's own**,
  which is not rounded correctly. Most of it is the original's.
- **The original is held with a scaling of the tool's own, since one
  system's rounds twice.** Where the complement is too small to hold
  in full the original scales its result by a power of two with the
  system's `ldexp`, which is to round once. On macOS 15 on Arm it
  rounds twice there, and the original built on that machine gave four
  results of its 237,272 hardest cases that are not the nearest; the
  same source on Linux gave the nearest, and so did the library on
  every machine, the platform's own scaling being one piece of code
  everywhere. The four were worked out in 120 digits apart from both.
  So every build of an original for a check takes
  `tools/function-porting/native/scaling.h` in place of the system's:
  one product, one rounding. It changes what the original is held by,
  and nothing of the library.

## A routine is a class of the namespace `Functions`, which no caller sees

Each ported source file is one internal class of
`Dracocephalum.Numerics.Functions`, in a file of its name in the folder
`Functions`: `Exponential.cs`, `GammaFunctionF.cs`. Each file opens with
the notice of the source it is ported from. The four classes a caller
uses are in the library's own namespace, each a thin front over the
routines.

- **What the routines share lies with them**: the arithmetic of a
  number held as two doubles, the whole number of 128 bits, and the
  count of the exact way. The library's `UInt128` has the platform's
  name on purpose, and is now taken for it in that namespace alone.
- **Why not nested in the class a caller uses**, as they were: a
  routine then had two names, `ElementaryFunctionsF.ExponentialF`, and
  one routine reached another through a class meant for callers, as
  the error function reaches the exponential.
- **A routine may now be reached from anywhere in the library**, where
  most were private to their class. Nothing outside the library sees
  one either way.

## A function tells the flags it raises to a struct given by its type

A processor notes five things of an operation, as flags that stay
raised: invalid, divide by zero, overflow, underflow and inexact. A C
routine raises them as it computes, and some on purpose, `1 - tiny` for
inexact. The platform gives no way to raise or to read the processor's
flags, so a routine here tells them: `flags.Raise(...)`, where the
original raises.

- **What is told is a struct the routine takes by its type**,
  `Exp<TFlags>(x, ref flags)`. The compiler writes the routine once for
  each such type. For `NullFloatingPointStatusFlagSink`, whose `Raise` does
  nothing, every call of it is written out of the routine: the function
  a caller takes for its value alone, `Exp(x)`, is that one.
- **Not a callback and not a flag kept for the thread**: a callback is
  a call through an address at each raise and keeps the routine from
  being written in line; a flag kept for the thread is looked up at
  each raise, wanted or not.
- **What a routine raises is what the original does, to the flag.** The
  C routines were run with the processor's flags read after each call,
  over 400,000 numbers in each precision: across every stretch, among
  the numbers too small to hold in full, and at what is not a number,
  quiet and signaling. No flag differed, for any of the three
  functions. The tests hold 218 such rows.
- **Inexact is raised for every number but nothing**, since no other
  result of these functions is exact; **underflow** where a result too
  small to hold in full lost bits on the way, which is not every such
  result; **invalid** for a signaling value that is not a number.
- **It is not public yet.** The flags, what is told them and the
  functions that take them are internal: nothing outside the library
  reads a flag, and a type is made public for a caller that exists.
- **Measured once, roughly**: on a machine whose timings swing by a
  fifth from run to run, the function that tells flags and the one that
  does not took the same time within that swing, 45 to 55 ns a call for
  the exponential.

## A function is built on the library's own elementary functions, never the platform's

The tails of the error function, from 1.25 on, take an exponential. It
is `ElementaryFunctions.Exp`, the port, and not `Math.Exp`.

- **Why**: the platform takes `Math.Exp` from the system's own library,
  which is not the same one on every system. A function built on it has
  results that differ in the last place from one machine to another,
  and is not what the C library gives.
- **Measured**: the C routines of the error function were built twice,
  on this system's exponential and on the original's. About two results
  in a hundred differed, in each precision, over 800,000 numbers.
- **So a result has the same bits on every machine**, and is what a
  program built with that C library gets. The tests hold every row to
  the bit.
- **What it costs is measured only roughly**: on the same machine and
  in the same run, about twice the platform's a call for the
  exponential. [`TODO.md`](../../TODO.md) has that to be measured
  properly, with the elementary functions not ported yet.

## No function of one number has a form over many numbers

Every function here takes one number and gives one. The function of a
whole array is a loop over the function of one, the caller's to write,
and each element then has the bits the function of one gives.

- **Why none is taken**: a program calls these functions a few times,
  not in a loop over an array. What would change it is a program seen
  to spend its time there.
- **Where one would belong**: with the kernels, under the function's
  own name, taking addresses and lengths as the product of matrices
  does.
- **What one would have to hold**: at the first level of accuracy, the
  bits of the function of one number, element by element; above it, a
  faster routine made for vectors may be taken, with its error stated.
- **Only a function the library has ported could keep its bits so.**
  The sine, the cosine, the exponential and the error function are the
  library's own; the logarithm and the rest are still the platform's, whose results are
  the system's and differ from one machine to another.
