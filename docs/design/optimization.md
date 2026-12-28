# Optimization

What of the library is written for speed over many elements at once: its
kernel, and of it what is built. One of the parts of the design, which
[`DESIGN.md`](../../DESIGN.md) lists. What it does at the levels whose
order of a sum is its own is in
[`fused-arithmetic.md`](fused-arithmetic.md). The rest is planned in
[`docs/planned/optimization.md`](../planned/optimization.md).

## The kernel's routines give the textbook's bits at their first level, as fast as that allows

The kernel is this library, `Dracocephalum.Numerics`: the routines that
work over many elements at once, entered by its class `Kernel`, which a
caller makes of its options and keeps. Its routines of the product of
matrices are `MatrixProduct`. Its first caller is the runtime of
[Fortrania](https://github.com/fortrania/dc-fortrania), a translator of
Fortran, which holds a kernel in each of its contexts and takes the
language's `MATMUL` by it. The kernel was written there, and where a
figure below is given as through a context, it was taken through one
of those.
At their first level, `Basic`, its routines take strict
arithmetic: every operation rounded where the program writes it, and
every sum taken from nothing in the definition's order. The levels
above it take fused arithmetic, below. So under
it they work on many results at once and never on the terms of one
result at once; a product and a sum are two instructions, never one.

- **Each routine has a body for each backend, and takes its arithmetic
  as a type.** The backends are nested classes: `MatrixProduct.Simd`, with
  the platform's vectors, and `MatrixProduct.Scalar`, one element at a
  time, which says what a result is and which a processor without vectors
  runs. A routine of `MatrixProduct` itself dispatches: it chooses the
  arithmetic and the backend and calls that backend's routine; each
  family of routines has a file of its own, `MatrixProduct.Matrices.cs` for
  `MATMUL`, with the sizes it is tuned by.
- **The arithmetic is a structure the routine is given as a type
  argument**, one of `IKernelArithmetic<T>`, which holds the operations
  whose rounding it decides, a product added to a sum among them, of one
  value and of vectors of each width: `StrictArithmetic<T>` and
  `FusedArithmetic<T>`. The platform's compiler builds a routine once for each structure
  and writes its operations in line, so the arithmetic costs nothing: the
  machine code of `MATMUL`'s tiles under strict arithmetic has the same
  instructions as when they were written with the operators, twelve
  products and twelve sums of vectors, and no call to the structure.
  Fused arithmetic, which changes bits, is another structure, and the
  same loops: [*Fused arithmetic rounds a product and its sum once, and
  takes a long sum in
  parts*](fused-arithmetic.md#fused-arithmetic-rounds-a-product-and-its-sum-once-and-takes-a-long-sum-in-parts).
- **The tests hold `Simd` to `Scalar`, under each arithmetic built, byte
  for byte**: at every size around the width of the processor's vectors and
  around the kernel's blocks, with columns further apart than their rows
  need, with values over sixty powers of two, and with values that are no
  number, infinite, or zeros of either sign. They call `Simd` whether or
  not the platform has vectors, which it then works one element at a
  time, so its loops are held to `Scalar` on any machine. Taking the order
  of one block's additions back to front fails them, which is what they
  are for.
- **The vectors are the platform's own types**, which the platform's
  compiler turns into the processor's instructions: of the widest the
  processor has, 512, 256 or 128 bits, or of fewer where a caller says
  so, `KernelOptions.MaxVectorBitWidth`. Which is taken, and what
  the wider gain, is [*The kernel takes vectors of 512 bits where the
  processor has
  them*](#the-kernel-takes-vectors-of-512-bits-where-the-processor-has-them).
  The first caller's settings for the width are in its design, under
  [the same
  heading](https://github.com/fortrania/dc-fortrania/blob/main/docs/design/optimization.md#the-kernel-takes-vectors-of-512-bits-where-the-processor-has-them).
  A narrower or a wider vector changes the speed and not a bit.
- **No vectors at all gives the same bits**: a kernel held to none by
  that option has the dispatch take `Scalar`, and so has
  the platform's `DOTNET_EnableHWIntrinsic=0` for a whole process. That
  is how a result is diagnosed: a difference that stays is not the
  kernel's. The kernel's tests pass so too.
- **Each routine is compiled for speed at its first call**, with
  `MethodImplOptions.AggressiveOptimization`: a routine called once on a
  large product would otherwise run its long loops in code compiled for
  starting quickly. What copies has it as what multiplies does: the
  packers, what brings rows together, what converts single precision,
  and the copy onto lines of the cache. Without it a copy ran as it was
  first compiled for its first thirty calls and more, and a product of
  100 a side took half as long again through them.
- **The names.** `Simd` is what the processors' makers, the compilers
  and the platform's documents call work on many elements by one
  instruction. Not "vectorized", since in Fortran a vector is an array of
  one dimension, as in "a vector given first"; not "tensor", which in
  the platform's routines over spans names the data and not the
  technique, and on a graphics processor names its units for products
  of matrices; not "accelerated", which elsewhere means a device beside
  the processor. `Scalar` and not "plain", since scalar against SIMD is
  the pair the processors' makers use, and a scalar in Fortran is a
  single value, which is what it works on; and it is a backend, not an
  arithmetic, since fused arithmetic has a scalar backend too, its
  definition. The arithmetic that keeps the textbook's bits is strict,
  as Java's `strictfp` is, every operation rounded as IEEE 754 has it
  in the order written, and as the strict models of Intel's and
  Microsoft's compilers are, which promise the flags of floating-point
  exceptions and modes of rounding besides, as this does not. Not
  "standard": here that is the standard of the language, which lets a
  compiler take a sum in any order that is the same in mathematics, the
  very freedom strict arithmetic refuses. Not "tier" for the two kinds of
  arithmetic, which reads as a rank and is also the name of the
  platform compiler's levels of compiling; and not "path" for the
  backends, which in a runtime of files is a file's. The words are in
  the first caller's
  [`GLOSSARY.md`](https://github.com/fortrania/dc-fortrania/blob/main/GLOSSARY.md).

## The kernel takes vectors of 512 bits where the processor has them

`KernelVectors`, which every plan asks with the most bits its kernel's
options allow.

- **The platform's preference is not the processor's ability.** On
  processors that slow their clock a little under vectors of 512 bits
  the platform prefers 256, and `Vector512.IsHardwareAccelerated` says
  no; `Avx512F.IsSupported` says yes, and code that asks for vectors of
  512 bits is compiled to them all the same: the fused micro-kernel of
  28 sums came out as 28 fused operations on registers of 512 bits with
  no setting made.
- **The kernel asks the processor**, `KernelVectors.HasWide`: the
  reference compiler's library and the libraries of linear algebra take
  512 bits there unasked, and a product of matrices is no scattered use
  of a vector. Through a context, the same source translated and
  compiled, a large fused product took 1.7 times the reference
  compiler's time by the platform's preference and 0.7 by the
  processor's.
- **What the wider vectors gain**, no option set, against those the
  platform prefers: 0.42 to 0.58 of the time for every arithmetic at
  64 by 56 by 64 and at 256 by 252 by 256.
- **A caller's cap is compared as one number**,
  `KernelOptions.MaxVectorBitWidth`: 512 or more is vectors of 512
  bits where the processor has them; 256 up to 512, those of 256 where
  it has those; 128 up to 256, those of 128, which every processor of
  the x64 and Arm64 architectures has, so that the micro-kernels a
  processor of Arm takes can be tried on any machine; and less than
  128, zero among them, no vector at all, the scalar backend. A cap
  below zero is refused as the kernel is made.

## A large product is packed and taken by micro-kernels

`MatrixProduct.Simd.MultiplyPacked`, taken where a product is large enough
to pay for packing: from 192 by 192 by 192 products in vectors of 512
bits, and from 352 by 352 by 352 in narrower ones. Its loops are BLIS's,
around micro-kernels a tool of this repository writes,
[`tools/micro-kernel-generator`](../../tools/micro-kernel-generator/README.md);
what is planned of them is in
[`docs/planned/planner.md`](../planned/planner.md).

- **The loops.** The product's columns 4,096 at a time, the shared
  dimension 128 at a time and the rows 512 at a time. Each block of the
  second matrix is copied, once for each block of the shared dimension,
  into panels as wide as a tile, each step its columns' values one after
  another; each block of the first into panels as tall as a tile, each
  step its rows one after another; and the micro-kernel is then run over
  each tile of the product. The panels are in the workspace the caller
  brings: a plan says how many bytes, `MatrixProductPlan.WorkspaceBytes`,
  and the kernel takes no memory of its own. Where the first caller
  gets them is [*The kernel's workspace is the caller's, and a context
  takes it from its
  heap*](https://github.com/fortrania/dc-fortrania/blob/main/docs/design/optimization.md#the-kernels-workspace-is-the-callers-and-a-context-takes-it-from-its-heap).
- **The blocks' sizes were measured**, 128 of the shared dimension by
  512 rows, `BlockDepth` and `BlockHeight`, against 128 by 256, 256 by
  64, 512 by 32 and 128 by 1,024: each was slower on the largest
  product, by up to half, and none clearly faster on the smaller ones.
- **A micro-kernel calls nothing.** The platform's compiler gives a
  routine that calls nothing every register the processor has; in one
  that makes a call, values kept through a loop stay in the registers a
  call preserves, ten on Windows, and the rest go to the stack. Each
  micro-kernel keeps every sum in a variable of its own and calls
  nothing: in its machine code the 4 by 6 tile of 512 bits takes its 24
  fused operations in registers up to the 32nd, and the 3 by 4 tile of
  256 bits its 12, and neither loop touches the stack.
- **Their shapes are the kernel's list, `MicroKernelShape.Tiles`**: 4
  vectors of rows by 6 columns in vectors of 512 bits, 24 sums, which came
  nearest the processor's peak; 3 by 4 in vectors of 256 and of 128
  bits, 12 sums, as fast as larger tiles in vectors of 256 bits and
  within the 16 registers of a processor that has no more. Each tile has three more: one vector by as
  many columns, for the rows the tiles leave; as many vectors by one
  column, for the columns; and one by one, for what both leave.
- **Rows past the last whole vector are taken under a mask**, every
  column of them, four columns at a time, where the platform has masks
  and the rows lie together; the tiles that read the matrices where
  they lie take theirs so too. Each element's products are added in the
  order a single element's are, so the mask changes no bit. One element
  at a time, as they were, the 7 such rows of a product of 199 by 200 by
  200 took longer than all the rest of it: two and a half to four times
  the time of the product of 200 rows beside it, which the two now
  share. Singles met it oftenest, 16 to a vector of 512 bits, and it is
  what a first timing of them found: 200 rows of singles took four
  times 200 of doubles, and now take 0.6 of it.
- **They are written by a tool, not by hand**: one of this
  repository writes them from the list into `MatrixProduct.MicroKernels.g.cs`, with
  the routines that choose among them by the kind of vector, and its
  tests hold the file in the tree to what it writes. A tile of 24 sums is
  some 90 lines that differ only in their numbers.
- **Strict arithmetic keeps its bits**: packing moves values, the blocks
  and tiles divide the product by its elements, and a micro-kernel adds
  each block's products to an element's sum so far, in order. A fused
  sum has micro-kernels of its own, which take its order: [*A fused
  product takes each sum in the order its level
  names*](fused-arithmetic.md#a-fused-product-takes-each-sum-in-the-order-its-level-names).
- **Tested as the rest of the kernel**: on each path, the tiles and the
  packed micro-kernels of each width whatever the platform has, at
  every shape the tests take and around the blocks and tiles, for every
  type, against the scalar backend's bytes. A fault put into a tile on
  purpose failed 28 of them.
- **Where packing starts was measured** in one process, the tiles and
  the packed micro-kernels taken in turn at each size: in vectors of 512
  bits the packed came even at about 192 by 192 by 192 and took half the
  time from 512; in vectors of 256 bits it came even at about 320 and
  took half the time at 768. Below, it costs up to five times as much, as
  what the tiles read fits the caches and copying it gains nothing.
- **A thin product is not packed under fused arithmetic, however many
  products it takes.** Its volume passes where packing begins while
  it has a few rows or columns, and packing then copies matrices it
  reads little of: 6 rows by 608 by 608 took 1.5 times a library's
  time, where 6 by 512 by 512, below the volume, took 0.87. In vectors
  of 512 bits a product is packed from 128 rows and 64 columns; in
  narrower ones from 32 rows, whatever its columns. Found on hosted
  machines with the ways of planning as contenders of one run, since
  two runs there are two machines: 12 and 24 rows by 704 by 704 went
  from 1.67 and 1.57 times the faster library's time to 0.94 and 0.80
  in vectors of 512 bits, 704 by 16 by 704 from 1.42 to 0.75, and on a
  processor of Arm 6 by 608 by 608 from 1.50 to 0.87. It changes no
  bit: the tiles and the packed micro-kernels give one order's sums.
- **In the narrowest vectors a micro-kernel multiplies by a value where
  it lies**, `MultiplyAddByScalar`, and spreads none over a vector. On
  an Arm processor spreading one takes a place a product and its sum
  are worked in, and a tile of twelve sums spread four values a step,
  a quarter of its work; with the instruction that takes the value as
  it is, nothing is spread. On a Neoverse-N2 `Medium` took 0.93 of the
  reference compiler's time at 200 a side, from 1.72, where a library
  of linear algebra took 0.87; and `Higher`, whose tiles read the
  matrices where they lie, 0.93 at 64 a side, from 1.53. The tile
  stayed three vectors by four columns: with nothing to spread, its
  twelve sums already fill the two places the processor has. A
  processor of wider vectors spreads a value for nothing, and its
  micro-kernels are as they were. No bit changes.

## A very small product is taken by plain loops

A fused product whose order is its parts in turn, below the size at
which packing begins on a processor with 32 registers for vectors, 176
by 176 by 176 in vectors of 512 bits and 128 by 128 by 128 in narrower
ones, and up to 24 by 24 by 24 on one with 16; and a strict one,
further down.

- **A short sum's order is its parts added one after another**: one
  block; within it one group of tiers; or a cascade of three parts at
  most, which a cascade folds in that very order. `IsPartsInTurn` says
  so of an order and a length: up to 256 products at `Medium`, 64 at
  `High`, 24 at `Higher`.
- **Such a product needs no tile, no scratch and no padding**, which
  were most of its time: `MultiplyOrderedSmall` is loops, a vector of
  rows at a time and then single rows, each sum a part at a time. It
  gives the order's bits, held to the scalar backend's as every other
  path is.
- **Four columns are taken at once**, or eight sums, below. One sum
  under way waits out each operation before the next begins, and a
  product of 16 by 16 by 16 took four times as long that way as with
  four.
- **The loops are written once and built for each width**, 128, 256 and
  512 bits: `IKernelVector` is the vectors of one width as a loop uses
  them, a type argument as the arithmetic is, so that the platform's
  compiler writes its operations in line. The platform's vectors of
  each width have the same operations and share no interface a program
  may use.
- **The rows that fill no vector are read and stored under a mask**, as
  a vector all the same, the processor touching nothing past them:
  where it has such instructions, as every one of the x64 architecture
  with vectors of 256 bits does, for reals and for integers of 32 and of
  64 bits. Elsewhere they are taken one element at a time. A
  row's sum is its own, so no bit changes. OpenBLAS's routines for small
  matrices do the same, and were what showed it. Whether a width has
  masks is known as a loop is compiled, `HasMasks` of the width's
  type, and no loop asks it by a call: asked so in every loop that
  has leftover rows, it took a twentieth of the time of 24 by 24 by
  2 and of 7 by 7 by 7, in three runs of each build in turn.
- **The vectors are the narrowest that hold every row**, of those the
  plan allows: four rows fill a vector of four, which one of eight
  would take under a mask, a little slower.
- **Columns that make no four are taken as four**, the first standing in
  for those not there, whose sums are worked out and not stored. It
  costs no time, since the sums wait on one another and not on the
  processor, and one loop serves where there were two.
- **A product of few elements takes every order of one block by such
  loops**, sixteen elements at most: tiers of several groups and a
  cascade of many parts, each part summed as above and then added to its
  group, or folded into the sums held as a counter in binary carries, as
  the scalar backend has it. The small tiles spend most of such a
  product's time setting up: by them `Higher`'s cascade took four to
  six times `Medium`'s time on one element of 32 products or more,
  about a microsecond, and by these loops 1.3 to 1.9 times. From 8 by
  8 elements the tiles are the faster for those orders, and keep them.
- **Strict arithmetic takes the same loops**, where the product has few
  rows, two vectors' worth at most, and few products, up to 16 by 16 by
  16: one sum from end to end is the textbook's order. Against the
  strict tiles, in vectors of 512 bits: two fifths of their time at 6
  by 6 by 6, 0.85 at 8 by 8 by 8, about theirs at 12 and at 16, and a
  quarter at 3 by 24 by 24. With 32 registers it takes the loops of
  eight sums for larger products too, up to 128 by 128 by 128, at nine
  tenths to four fifths of the tiles' time; a product of more rows and
  fewer products than the first limit, 17 by 5 by 9, took a sixth
  longer by them, and stays the tiles'.
- **A call does little before its loops**: nothing is divided, no list
  is gone through for a tile, and the small routines on the way are
  written in line. The smallest products do not come here at all, [*A
  small product is not charged for what it does not
  use*](#a-small-product-is-not-charged-for-what-it-does-not-use).
- **Eight sums are kept under way, on a processor with 32 registers.**
  A fused operation is finished four cycles after it starts and two
  can start in each, so eight sums that do not wait on one another are
  what keeps a processor at work; a vector of rows by four columns has
  four, and took twice the time of OpenBLAS's routine for small
  matrices from 12 to 32 a side, whose innermost loop is the kernel's
  own instruction for instruction but for having twelve.
  `MultiplySmallWide` takes the rows two vectors at a time by four
  columns, and a vector that makes no pair, whole or of the rows that
  fill none, by eight columns; four columns or fewer of such a vector
  keep four sums, since a stand-in's operations take the place of
  those that are stored.
  - **A vector that makes no pair has a loop for whole rows and one
    for rows under a mask.** One loop that asked at each turn which it
    had took a fifth longer.
  - **A pair with one of its vectors standing in for one not there was
    tried first, and lost**: half its operations were for nothing, and
    products of 18 to 24 rows took a twentieth to a seventh longer
    than by the loops of four sums.
  - **What a call costs before its loops is not in what it checks**:
    with the checks of the order taken out, nothing measurable
    changed. Where its 120 to 150 cycles go is not known:
    [`docs/planned/unexplained.md`](../planned/unexplained.md).
  - **Measured in cycles**, a cycle being a quarter of what one fused
    operation waits on the one before, timed beside each trial: the
    processor slows its clock under vectors of 512 bits, and gave
    about 1.2 such operations for each cycle so counted where its two
    units would give 2.
  - **What it gained**, through a context: `Medium` took 20 to 28
    hundredths less from 16 to 32 a side, half the time at 4 rows by
    64 by 64, and two thirds of it at 100 by 100 by 10; strict
    arithmetic, which has two operations for each product and was
    nearer what the processor can do, a twentieth to a sixth less.
    Products of 8 and of 12 a side did not change.
  - **A processor with 16 registers keeps the loops of four sums and
    the small tiles**: sixteen sums, their totals and the rows do not
    fit its registers. Not measured there.
- **Tested**: against the scalar backend's bytes, strict and fused, at
  each width and whatever registers the processor has, in every order
  that is its parts in turn and by the entry that chooses; every count
  of rows from one to two vectors and a row, with the first matrix
  ending where its storage ends and the product between two values
  that are to stay. A cascade of four parts let through fails five
  cases; the second of a pair stored over the first, 274; a wrong
  column among eight of a whole vector, 38, and of one under a mask,
  146; a vector that makes no pair left out, 320.
- **On an Arm processor the rows go four vectors at a time**, sixteen
  sums under way that share four values of the second matrix, each
  spread over a vector. Its vectors are of 128 bits and its registers
  32, and spreading a value takes one of the two places a product and
  its sum are worked in: with eight sums to four values a third of
  that work was the spreading, which the platform's own listing of
  the loop showed, and with sixteen a fifth. A part's sums go to the
  product as the part ends, since no register is left for a total.
  On a Neoverse-N2 the loops took some three quarters of their time
  so from 8 a side to 96, `Medium` going from 1.39 of the reference compiler's time to
  1.06 at 64 a side, where a library of linear algebra took 0.77.
  `KernelVectors.TakesFourVectorsOfRows` says where; the order of no
  sum changes, and the tests take the loops so in every width.
- **And there a value is multiplied by where it lies, not spread first.**
  An Arm processor has an instruction that multiplies a vector by one
  value in a register and adds, and one that multiplies so; the tall
  loops take them, `MultiplyAddByScalar`, and the spreading is gone
  from them altogether. The result is the same operation's, to the
  bit. With it `Medium` took 0.69 of the reference compiler's time at
  64 a side, from 1.06, and 0.30 at 24, from 0.45: under the library
  of linear algebra's from 8 a side to 96, where it had stood at
  nearly twice it. `Basic` gained a fifth from 20 a side to 128. On
  another processor the same call spreads the value as before.

## A thin product has loops of its own

A column by a row, a matrix of one row, and one column of a small
product, which loops made for products with more to them serve
badly. Figures are against the scalar backend in one process, in
turn, in vectors of 512 bits, by those loops and by its own.

- **A column by a row sums nothing.** Each element is one product, and
  every order of one block gives it as that product added to zero:
  `MultiplyColumnByRow`, a vector of the column by each value of the
  row, four vectors at a time, in place of the tiles and the plain
  loops, which begin and end a sum for every element.
  - **The arithmetic still tells.** A product too small to hold rounds
    to a zero of its own sign where it is fused with its sum, and to
    the zero it is added to where it is not; so the loop is built for
    each arithmetic and adds its zero as a sum does.
  - **The lanes and `Highest` are not given it**: lanes add such a
    product to several zeros and lose its sign, and every other order
    of one block keeps it. Their own routines take them, as before.
  - **What it gained**: 64 by 64 went from 0.20 to 0.22 of the scalar
    backend's time to 0.075, strict and fused alike; 200 by 200 from
    0.20 strict and 0.25 to 0.34 fused to 0.09; 16 by 16 from 0.27 to
    0.30 to 0.21; and 5 by 7 from 0.83 to 0.91 to 0.53 to 0.60.
- **One row takes eight columns at a time**, under strict arithmetic,
  and under fused where the order is its parts in turn and lanes are
  not taken. A row fills one element of a vector of rows, and a sum
  taken from end to end waits on its own last addition, so no vector
  serves it: `MultiplyRowInOrder` is plain loops, one element of the
  row after another, the sums of eight columns under way, which is
  about what a processor adds to at once.
  - **One part and several parts are two routines.** The one of
    several keeps a part's sums and the totals, twice the registers,
    and saving those at its entry cost a short product of one part a
    fifth of its time.
  - **Stand-ins to four or to eight, and no further**: a stand-in's
    additions take the place of one that is stored, so one column has a
    loop of one sum, up to four columns one of four.
  - **A row whose elements lie apart is read where it lies**, a row of
    a matrix of more rows; nothing is copied.
  - **What it gained**: 1 row by 64 columns by 64 products went from
    0.56 of the scalar backend's time to 0.37; 16 columns by 32 from
    0.70 to 0.42; 200 columns by 100 from the scalar backend's time to
    0.32, and 500 by 500 to 0.29; one element of 64 products from 2.2
    times it to 1.1.
  - **Vectors for the products were tried and left out.** Strict
    arithmetic rounds a product where it is written, so the products
    can be worked out ahead in vectors along the sums, stored, and
    added from there in order. It came to 0.30 at 64 columns by 64
    where the plain loops come to 0.35, and to 1.7 times the scalar
    backend on one element where they come to 1.1; it serves strict
    arithmetic alone, and is several times the code.
- **One column of a small product takes four vectors of rows at a
  time**, where its rows fill two and more: `MultiplySmallColumn`.
  Four columns at a time left three of its four sums to stand-ins, one
  vector of rows after another.
  - **What it gained**: a strict product of 16 rows by one column by 16
    went from 0.40 of the scalar backend's time to 0.28, and by 100
    products from 0.21 to 0.11. The orders of fused arithmetic that are
    their parts in turn take it too.
  - **With fewer rows it is not taken**: it gained nothing there, and
    its call cost a twentieth to a tenth of such a product's time.
  - **It is called beside the loops of four columns and not from within
    them.** A branch to it inside those loops cost a tenth of the time
    of a product of 16 by 16 by 16, which never takes it.
- **One vector of rows by five to seven columns has eight sums under
  way**, where the processor has registers for them, as eight columns
  and more had: the first column stands in for those not there. Taken
  four columns at a time, such a product had its last columns to
  themselves, one to three sums where the processor adds to eight. Found
  by the benchmarks beside the libraries, at 7 rows by 5 columns.
  - **What it gained**, against four at a time in one process, in turn:
    0.61 to 0.72 of the time under fused arithmetic at 1 to 8 rows by 5
    to 7 columns of 64 to 256 products, 0.77 to 0.89 at 8 to 40; and
    0.80 to 0.95 under strict, which is level at 8 products.
- **A sum of several blocks is taken by the plain loops a block at a
  time**, in a product of no more than 1,024 elements: each block a
  product of its own by the same loops, the first's the product so far
  and each later one's kept on the stack and added, as the order has
  blocks. The tiles took such a product before, since the loops knew
  one block, and have more to set up for every block of few rows and
  columns than the block has to do. It is `Medium`'s sums of 257 to
  1,792 products that gain: the other levels' blocks are not parts in
  turn, and longer sums have their blocks' additions compensated.
  - **What it gained**, against the tiles in one process, in turn: 7
    rows by 5 columns by 300 products, the benchmarks' case, took 0.49
    of their time; one row or one column by 7, 0.28 and 0.43; 3 by 3,
    0.28; 9 by 7, 0.37; 12 by 12 and 13 by 13, two thirds; 8 rows by 16
    to 100 columns, three quarters.
  - **Level where the rows fill the tiles**: 16, 24 and 32 rows by 4
    to 32 columns read 1.02 to 1.08, which is within what two runs
    differ by. One rule was kept for all.
  - **Beside the libraries**, the case of 7 by 5 by 300 went from 0.27
    of the reference compiler's time to 0.11, where OpenBLAS took 0.18
    and oneMKL 0.09 in the same run.
- **No bit changes**, each routine giving what the scalar backend gives.
- **Tested**: against the scalar backend's bytes, strict and fused, for
  reals of both precisions and integers; sums of several blocks by the
  loops at ten shapes, in seven orders, at each width, with rows by
  pairs of vectors and without, and what is planned so, what is left to
  the tiles and what the loops refuse; a column by a row at each
  width, with rows that fill no vector; one row with columns that make
  a group of eight, of four and neither, its elements together and
  apart; values that are no number, infinite, zeros of either sign and
  products too small to hold; and every order by the entry on a column
  by a row of such values. Giving the lanes to the routine of a column
  by a row fails 5 cases; a wrong vector of rows in the one column,
  138; a wrong column among four of one row, 8, and among eight, 22.

## A small product is not charged for what it does not use

A product of 3 by 3 spent more on being planned and reached than on its
27 products. Figures are through a context of the first caller, as code
translated from Fortran calls the kernel, against a plain loop written
in C#, in one process, in turn.

- **A caller keeps the plans of the products it asks for.** The first
  caller's context keeps eight, the last asked for, each shape in the
  place its sizes give it: a program takes the same few shapes over
  and over. A plan follows from the kernel's options, the type and the
  sizes alone, and a kernel's options never change.
- **Planning cost as much as a product of 3 by 3.** A plan and an order
  are small structures, and the code the platform's compiler writes for
  them stores one piece by piece and then reads it whole, which a
  processor waits out each time. Hence the plans kept; and hence that
  the routine a plan names is called with nothing asked of the order on
  the way, the plan having said which routine it is.
- **A product of 27 products or fewer goes one element at a time**, in
  either arithmetic: `Tiny`, the scalar backend's plain loop, and under
  fused arithmetic where the order is its parts in turn, with a loop of
  parts where a sum is several. Vectors cost more to set up for than
  they save there: against the plain loops in vectors of 512 bits, half
  their time at 2 by 2 by 2 and at 3 rows by one column by 3, two
  thirds at 4 by one by 4, about theirs at 3 by 3 by 3, and more than
  theirs from 4 by 3 by 4.
- **One element under strict arithmetic goes so at any length**: its
  sum is from end to end and waits on itself, whatever works it out.
- **A column by a row keeps its routine from 4 rows**, however few its
  products: 4 by 4 took a fifth longer one element at a time.
- **The routine is reached in line**, and no workspace is asked for
  where the plan wants none.
- **Where it stands**, time over the plain loop's:

  | Rows by columns by products summed | Strict | `Medium` | `Higher` |
  |---|---|---|---|
  | 2 by 2 by 2 | 1.6 | 1.6 | 1.6 |
  | 3 by 3 by 3 | 1.15 | 1.25 | 1.2 |
  | 3 by 1 by 3 | 1.55 | 1.5 | 1.5 |
  | 4 by 1 by 4 | 1.3 | 1.45 | 1.35 |
  | 1 by 1 by 8 | 1.6 | 1.7 | 1.75 |
  | 1 by 1 by 16 | 1.3 | 1.35 | 1.45 |
  | 4 by 4 by 4 | 0.62 | 0.59 | 0.61 |
  | 8 by 8 by 8 | 0.14 | 0.13 | 0.13 |

  Planned at each call, the first five took 1.7 to 4.6 times the plain
  loop's time. What is left over the plain loop is the
  call through the caller's context, the plan looked up, and the
  routine found.
- **Tested**: every shape of the kernel's tests by the entry that
  plans, the smallest among them with sums of one part and of several;
  and, among the first caller's tests, a context given products that
  take one place among its plans, and one of another type with the
  same sizes; and a plan kept, that it serves its type and sizes alone. A plan matched without the length
  of its sums fails 1 case; lanes from 8 products on one element, 1;
  the smallest products keeping the last part alone, 64; a wrong part
  for a column of one row, 112; and the smallest taken one element at a
  time whatever their order, 9.

## A first matrix read where it lies is copied onto lines of the cache, where that pays

`MatrixProduct.PlaceOnLines`, for the products that are not packed: the
plain loops and the tiles of both kinds of arithmetic.

- **A vector of 512 bits is a line of the cache.** Where the rows of
  the first matrix are no whole number of vectors, every column after
  the first starts within a line, and every vector read of it is of
  two lines; likewise where the matrix itself starts within one. A
  product of 73 by 80 by 80 took 0.69 of its time in fused arithmetic
  with the same 73 rows laid 80 apart, and 0.85 in strict; 100 a side
  0.82 and 0.92; and 50 a side, which the first cache holds, 0.96 and
  more.
- **So the matrix is copied once, with its columns on lines**, into
  the workspace, and the routine reads the copy. Copying moves values
  and changes no bit. A matrix that is on lines as it lies is read
  where it lies.
- **The copy is no cheap pass, and it is planned only where it is
  spread thin.** It goes through the second cache, 6 to 17 cycles a
  line where a vector multiplied and added takes half of one, and its
  cost moved by two and a half times from one moment to the next on
  the machine measured, which the arithmetic's did not. Planned where
  the product has 96 columns and more in fused arithmetic and 128 in
  strict, which gains less of the lines; a column of the matrix is
  eight lines and more; and the matrix is twice the first cache and
  more. With fewer columns, shorter columns or a smaller matrix the
  copy took up to three times the product's time at its worst.
- **What it gains**, each product with the copy against the same
  without, in one process and in turn, over some 300 shapes whose
  matrix lay off the lines: in fused arithmetic a median of 0.76 of
  the time from 64 kilobytes and 0.73 from 96, the best 0.67 and the
  worst 1.06; in strict arithmetic a median of 0.87 to 0.89, the best
  0.73 and the worst 1.05.
- **And only for vectors of 512 bits.** What a line costs is the
  processor's. A probe on hosted machines took the same product with
  its matrix on lines over the product with it as an array lies, of
  shapes the kernel does not copy:

  | Processor | Vectors | Fused arithmetic | Strict |
  |---|---|---|---|
  | Intel Xeon Gold 6230, the machine measured on | 512 bits | 0.65 to 0.77 | 0.86 to 0.89 |
  | Intel Xeon Platinum 8370C | 512 bits | 0.70 to 0.82 | 0.90 to 0.95 |
  | AMD EPYC 7763 | 256 bits | 0.91 to 1.05 | 0.95 to 1.01 |
  | AMD, family 25 model 17 | 512 bits | 0.93 to 1.00 | 0.97 to 1.02 |
  | Arm Neoverse-N2, and one a runner of Windows names by its model | 128 bits | 1.00 to 1.02 | 0.99 to 1.01 |

  Of vectors of 256 bits half the reads off the lines are of two, and
  of 128 a quarter; and what one of two costs is each maker's: the
  second of AMD's has vectors of 512 bits and gained nothing. Where
  the kernel did copy, the copy took one to four parts in a hundred
  and gained the two of Intel's the rest: 0.93 to 0.98. So a plan of
  narrower vectors asks for no copy, and one of 512 bits on a
  processor that gains nothing pays those few parts until the planner
  knows the maker. The row of AMD's first is of a run
  before the copy was compiled for speed at its first call, which
  does not touch the shapes that are not copied; a run on Apple's
  processor found no runner.
- **Found by the benchmarks' scans**, as a contender's own time that
  stood out from its neighbours' wherever the rows were no multiple of
  eight: the benchmarks of this repository,
  [`tools/benchmarking`](../../tools/benchmarking/README.md).
- **Tested** against the scalar backend's bytes, in strict arithmetic
  and two levels of fused, both precisions and each width of vector,
  with the matrix on a line and off it, its columns its own rows apart
  and further, and what is no number between its columns and in the
  workspace; and that a copy is planned where the three conditions
  hold and not where one fails.
- **Not given it**: a product whose rows lie apart, which is brought
  together off the lines and then copied again; single precision's
  highest level, whose doubles are written off the lines likewise; and
  the blocks of a long sum that is compensated. Each has a copy
  already that could be made on lines in the first place:
  [`docs/planned/optimization.md`](../planned/optimization.md).

## The kernel takes sections whose rows lie apart

`Kernel.MultiplyMatrices` with a step for the rows of each matrix,
the routines of `MatrixProduct.RowsApart.cs`: a product is the
kernel's, in the arithmetic and the order of the kernel's level,
wherever the rows and the columns of its matrices lie. What the first
caller hands it is in its design, [*`MATMUL` of arrays and sections is
the
kernel's*](https://github.com/fortrania/dc-fortrania/blob/main/docs/design/optimization.md#matmul-of-arrays-and-sections-is-the-kernels).

- **Blocks of the rows are brought together in the workspace**, half
  a megabyte of a matrix at a time, and the routine the plan names is
  run on each. A packed product reads with the step as it packs, and
  one taken an element at a time reads where it lies, so neither
  brings anything together: packing copies a block of each matrix
  whatever is done, and bringing nine elements together cost more
  than their product.
- **The plan is made from the whole product** and never again for a
  block, since an order goes by the whole shape. Dividing a product
  by its rows, or by the columns of the second matrix, changes no
  bit; a column of the second matrix longer than a block is brought
  together whole, since a sum is not to be split.
- **A long sum, whose blocks are added with their errors, is taken a
  block of its depth at a time**, each packed or brought together as
  the product it is.
- **Every other row, and rows taken backwards, are brought together a
  vector at a time**: steps of 2, -1 and -2, of elements of eight and
  of four bytes whatever they hold, where the platform has vectors of
  256 bits. Two vectors that share an element are read, and the
  elements wanted put in order, so that the last element read is the
  last one wanted; rows that fill no vector are taken as a vector
  that ends with the column's last row. Any other step, and a column
  shorter than a vector, is taken an element at a time, four to a
  turn.
  - **One element at a time took about two cycles each**, where a
    product takes eight elements in less than one; the processor's
    own instruction for elements that lie apart took eight.
  - **The vectors stored are as wide as the product reads**, for
    elements of eight bytes: a vector read from what two narrower
    ones have just stored waits for both to reach memory, which cost
    a product of 16 a side a third of its time.
  - **In vectors of 512 bits it is the processor's instruction that
    takes any eight elements of two vectors**: by the platform's
    shuffle of one vector, each vector's elements were checked and
    the halves joined, and a column waited on the one before.
  - **Which way is chosen once for a block**, not for each column:
    chosen for each, it cost a short column more than it saved.
- **A block of rows has its part of the product worked out beside and
  copied in**, since a routine stores columns as far apart as it has
  rows; a first matrix that fits one block has none.
- **Rows that lie together go the way they went**, and one row, or
  one product in each sum, has no next row to lie apart from.
- **Tested**: against the bytes of the same product of copies, in
  strict arithmetic and at each level, at a shape for every kind of
  routine, with steps of either sign for each matrix, in blocks small
  enough that a shape is taken in several; with narrower vectors and
  none, single precision and integers. A step left out of the
  bringing together fails 218 cases; a block of the product copied to
  the first rows, 127; a block of rows read from the wrong rows, 127;
  the second matrix's block read as it lay before, 23; and the blocks
  laid over one another in the workspace, 7. The packed routines of
  each width are held so too, with rows and a column their tiles
  leave and sums of several blocks: a step left out of one of their
  six readings fails 7 to 40 cases. Every length of column around the
  vectors' widths is taken with each of those steps, in both
  precisions and integers of both sizes: a wrong element in one of
  the vectors' orders fails 16 to 85 cases, one in the turn of four
  130, and a step left out of the smallest products' reading 37.
- **A section's product is the bits of the same product of a copy**, at
  every size and in either arithmetic: the bits are the order's, the
  order is the level's and the shape's, and every routine gives its
  order's bits. So each row of the product of every other row of a
  matrix is the same row of the whole matrix's product, bit for bit,
  wherever the two products take one order; which is everywhere but
  where one of them is a product of one row or one column that takes
  lanes and the other is not.
- **A whole copy is not it.** It serves a product of ordinary size and
  is what the language does of itself where storage that lies together
  is asked for; but a matrix can be too large to copy, and a limit past
  which another way is taken would be one more thing to hold the same
  everywhere.
- **Arrays that are not Fortran's want it too**: a view with a step for
  each dimension, as this library's own arrays are to have, which its
  first caller's
  [`ROADMAP.md`](https://github.com/fortrania/dc-fortrania/blob/main/ROADMAP.md)
  has.
- **Two compilers were tried on it**, 2026-12-21, 64 rows taken every
  other of 128, by 64 by 64, in microseconds:

  | Build | Rows apart | Rows together | Copied together, then taken | Rows apart and together give one result |
  |---|---|---|---|---|
  | The reference compiler at `-O2`, its library | 440 | 44 | 68 | No |
  | The reference compiler at `-O2`, written in line | 423 | 248 | 222 | Yes |
  | The reference compiler at `-O3 -march=native` | 539 | 95 | 71 | No |
  | The second compiler at `/O2 /fp:precise` | 269 | 183 | 274 | Yes |
  | The second compiler at `/O3 /QxHost` | 530 | 60 | 87 | Yes |

  Neither brings the rows together of itself, and each takes six to ten
  times as long as on rows that lie together where it is built for
  speed. The reference compiler's library gives other last bits for the
  two, taking each another way.
- **What is left of it** is a measurement, [`docs/planned/optimization.md`,
  *Measurements still to
  make*](../planned/optimization.md#measurements-still-to-make).

## Nothing that grows with the matrices is on the stack

- **What a routine keeps there is small whatever the product**: a
  tile's sums, what a cascade holds, a few rows padded to a vector
  where the processor reads none under a mask, one row brought
  together of up to 4,096 elements, and the sums of a block of a
  product of no more than 1,024 elements: some tens of kilobytes at
  most. The panels, the blocks brought together and every copy of a
  matrix are in the workspace, which is the caller's to bring.
- **A thread's stack is a megabyte on some systems**, and a caller
  does not always choose it.
- **The race of the contenders showed what that spares a program**:
  one compiler's code, built for speed, kept the product of two
  matrices of 1,024 by 1,020 on the stack before storing it, 8
  megabytes, and stopped the process on a thread with a stack of one
  megabyte and of four; it has an option that moves such a value to
  the heap. The kernel, and every other contender, ran every shape on
  a stack of one megabyte.

## Where the kernel stands beside compilers and libraries

A snapshot: one machine, one day, every contender as it was then and
built for speed on that machine. It is taken again when the kernel
changes much, and is where every comparison of the kernel with another
is kept: the sections above, and those of
[`fused-arithmetic.md`](fused-arithmetic.md), have what each choice
gained against the choice not taken, and no more.

- **What ran**, the large products on 2026-12-20, on an Intel Xeon Gold 6230 under Windows
  Server 2025, every contender held to one thread:

  | Contender | Version | Built or called with |
  |---|---|---|
  | The kernel | as it stood in the first caller's repository at that repository's commit `4d22285`, .NET SDK 10.0.404 and runtime 10.0.15, a release build | the default settings, which are strict arithmetic; and fused arithmetic at each level |
  | gfortran, the reference compiler | GNU Fortran 16.2.0, MinGW-W64 | `-O3 -march=native` |
  | ifx | Intel Fortran Compiler 2026.2.0 | `/O3 /QxHost`; and the same with `/Qopt-matmul`, which gives `MATMUL` to its library |
  | oneMKL | Intel oneMKL 2026.3 | `DGEMM`, its sequential layer |
  | BLIS | commit `1906115` | `DGEMM`, the configuration `skx`, without threads |
  | OpenBLAS | commit `586784f`, 0.3.34 in development | `DGEMM`, `TARGET=SKYLAKEX`, without threads |

- **What was timed** is the whole of each: one source,
  `C = MATMUL ( A, B )` in double precision, translated by Fortrania
  and compiled for the kernel, and compiled by each compiler, and each library called
  with the same matrices. In one process every contender runs in turn,
  fifteen rounds, and a contender's figure is the middle one of its
  times over the reference compiler's of the same round. Each
  configuration of the kernel had a process of its own beside all the
  others, and all of it was done twice: two runs of each configuration
  and ten of each outside contender.
- **The reference compiler's own time moved** from one process to the
  next, by up to a third on the larger products, and carried every
  figure of that process with it. So each figure is taken against the
  five other outside contenders of its process together, and brought
  back to the reference compiler by what those five came to over the
  ten runs. So taken, the kernel's two runs differ by 3 parts in 100 or
  less at most shapes and by 8 at the most; an outside contender's ten
  by up to 15. A difference smaller than that between two columns is
  not one.
- **Time, over the reference compiler's**, which is 1:

  | Rows by columns by products summed | Strict | `Medium` | `High` | `Higher` | `Highest` | ifx | ifx, to its library | oneMKL | BLIS | OpenBLAS |
  |---|---|---|---|---|---|---|---|---|---|---|
  | 256 by 252 by 256 | 1.1 | 0.65 | 0.71 | 0.83 | 6.4 | 1.5 | 0.60 | 0.53 | 0.58 | 0.55 |
  | 1,024 by 1,020 by 32 | 0.49 | 0.38 | 0.34 | 0.42 | 3.1 | 0.89 | 0.49 | 0.21 | 0.29 | 0.32 |
  | 1,024 by 1,020 by 1,024 | 1.1 | 0.60 | 0.66 | 0.79 | 6.6 | 1.7 | 0.56 | 0.52 | 0.56 | 0.53 |
  | 512 by 510 by 8,192 | 1.1 | 0.72 | 0.78 | 0.92 | 6.6 | 1.7 | 0.56 | 0.56 | 0.61 | 0.55 |

- **How near each comes**: the mean error of an element over the size
  of its products, a product of 32 rows by 28 columns, values from 0 to
  1, against each sum worked out exactly:

  | Products summed | Strict | `Medium` | `High` | `Higher` | `Highest` | gfortran | ifx | ifx, to its library | oneMKL | BLIS | OpenBLAS |
  |---|---|---|---|---|---|---|---|---|---|---|---|
  | 32 | 1.2e-16 | 1.2e-16 | 6.8e-17 | 6.3e-17 | 4.1e-17 | 6.1e-17 | 1.2e-16 | 1.2e-16 | 1.2e-16 | 1.2e-16 | 1.2e-16 |
  | 256 | 3.3e-16 | 1.7e-16 | 6.9e-17 | 6.4e-17 | 4.2e-17 | 7.5e-17 | 3.3e-16 | 3.3e-16 | 3.3e-16 | 3.3e-16 | 3.3e-16 |
  | 1,024 | 6.1e-16 | 1.0e-16 | 6.6e-17 | 6.3e-17 | 4.1e-17 | 6.6e-17 | 6.1e-16 | 2.5e-16 | 2.5e-16 | 1.8e-16 | 6.1e-16 |
  | 4,096 | 1.3e-15 | 5.6e-17 | 4.2e-17 | 4.1e-17 | 3.9e-17 | 8.5e-17 | 1.3e-15 | 1.4e-16 | 1.5e-16 | 1.2e-16 | 1.4e-16 |

  With values from -0.5 to 0.5 the columns stand in the same order, and
  `Highest` comes three to four times nearer than any other.
- **Strict arithmetic costs what the reference compiler's library
  does** on a large product, 1.1 of its time, and less than ifx's own
  loops, which take 1.5 to 1.7; it is the only column that gives the
  textbook's bits, and its error is the textbook's, growing with the
  length of a sum.
- **`Medium` is within 7 to 30 parts in 100 of the libraries** on the
  large products: 0.60 against 0.52 to 0.56 on the square one, 0.72
  against 0.55 to 0.61 on the deepest. From 256 products it is nearer
  than oneMKL, BLIS and OpenBLAS, by 2 times or so and by up to 6; at
  32 it has their error.
- **`High` and `Higher` have the reference compiler's error**, which is
  the least of the outside contenders at every length, at 0.66 to 0.92
  of its time on the large products. `Highest` is the nearest
  throughout, at 3.1 to 6.6 times its time.
- **The thin shapes**, on 2026-12-21, the same machine, contenders
  and way, three configurations of the kernel:

  | Rows by columns by products summed | Strict | `Medium` | `Higher` | ifx | ifx, to its library | oneMKL | BLIS | OpenBLAS |
  |---|---|---|---|---|---|---|---|---|
  | 64 by 64 by 1 | 0.37 | 0.36 | 0.35 | 1.6 | 2.0 | 0.37 | 5.6 | 0.39 |
  | 16 by 16 by 1 | 0.45 | 0.49 | 0.52 | 1.3 | 3.2 | 0.86 | 39 | 0.44 |
  | 200 by 200 by 1 | 0.096 | 0.094 | 0.094 | 0.41 | 0.43 | 0.10 | 0.34 | 0.12 |
  | 16 by 1 by 16 | 1.1 | 0.97 | 0.98 | 1.3 | 2.5 | 1.9 | 4.6 | 0.85 |
  | 16 by 1 by 100 | 0.57 | 0.35 | 0.31 | 1.1 | 0.87 | 0.62 | 1.8 | 0.43 |
  | 64 by 1 by 64 | 0.49 | 0.42 | 0.40 | 1.0 | 0.71 | 0.53 | 1.1 | 0.32 |
  | 2,000 by 1 by 100 | 0.14 | 0.14 | 0.15 | 0.24 | 0.12 | 0.12 | 0.12 | 0.13 |
  | 1 by 64 by 64 | 0.15 | 0.044 | 0.045 | 0.27 | 0.26 | 0.043 | 0.067 | 0.045 |
  | 1 by 16 by 32 | 0.17 | 0.10 | 0.099 | 0.30 | 0.47 | 0.13 | 0.23 | 0.13 |
  | 1 by 1 by 64 | 0.58 | 0.42 | 0.43 | 1.2 | 1.6 | 0.81 | 1.5 | 0.89 |
  | 1 by 200 by 100 | 0.15 | 0.053 | 0.053 | 0.26 | 0.22 | 0.039 | 0.044 | 0.039 |

  - **A column by a row** is level with oneMKL and OpenBLAS at 64 by
    64, ahead of both at 200 by 200, and at 16 by 16 level with
    OpenBLAS at half oneMKL's time.
  - **A vector by a matrix, fused**, is level with the libraries at 64
    columns by 64 products and ahead of them on fewer columns and on
    one element; at 200 columns it is a third behind.
  - **A matrix by a vector, fused**, is ahead of oneMKL and a quarter
    behind OpenBLAS at 64 rows by 64 products.
  - **Strict arithmetic on one row** stays three times behind the
    libraries, whose sums are not in the textbook's order.
  - **Two races of a day differ by a tenth to a quarter on the smallest
    of these**, more than a change to them often does: a change is
    measured against the code before it in one process, in turn, and a
    race says where the kernel stands.
- **The small cubes**, on 2026-12-22, the same way:

  | Rows by columns by products summed | Strict | `Medium` | `Higher` | ifx | ifx, to its library | oneMKL | BLIS | OpenBLAS |
  |---|---|---|---|---|---|---|---|---|
  | 3 by 3 by 3 | 0.91 | 0.85 | 0.88 | 1.4 | 3.8 | 3.5 | 120 | 0.97 |
  | 8 by 8 by 8 | 0.32 | 0.29 | 0.30 | 0.49 | 1.6 | 0.91 | 29 | 0.31 |
  | 12 by 12 by 12 | 0.38 | 0.35 | 0.36 | 0.40 | 0.95 | 0.48 | 13 | 0.25 |
  | 16 by 16 by 16 | 0.25 | 0.18 | 0.20 | 0.45 | 0.63 | 0.30 | 7.0 | 0.15 |
  | 20 by 20 by 20 | 0.29 | 0.21 | 0.23 | 0.41 | 0.59 | 0.24 | 4.2 | 0.21 |
  | 24 by 24 by 24 | 0.25 | 0.17 | 0.19 | 0.41 | 0.38 | 0.17 | 3.0 | 0.13 |
  | 32 by 32 by 32 | 0.33 | 0.20 | 0.33 | 0.52 | 0.48 | 0.22 | 2.0 | 0.16 |
  | 48 by 48 by 48 | 0.47 | 0.27 | 0.44 | 0.69 | 0.47 | 0.24 | 1.2 | 0.23 |
  | 64 by 64 by 64 | 0.57 | 0.34 | 0.54 | 0.77 | 0.46 | 0.31 | 0.84 | 0.27 |
  | 100 by 100 by 10 | 0.20 | 0.14 | 0.17 | 0.34 | 0.26 | 0.12 | 0.42 | 0.094 |

  - **A product of 3 by 3** is ahead of what the reference compiler
    writes in line and of every library.
  - **`Medium` from 8 to 64 a side** is between OpenBLAS's time and 1.4
    times it, and level with oneMKL or ahead of it up to 32.
  - **`Higher` from 32 a side, and strict arithmetic throughout**, are
    further behind: `Higher`'s sums there are more than its parts in
    turn and stay with the small tiles, and strict arithmetic has two
    operations for each product where fused has one.
- **On hosted machines**, 2026-12-24, the benchmarks' ladder and
  families beside OpenBLAS and oneMKL, on processors of x64 with
  vectors of 512 bits and on Neoverse-N2. At 129 to 192 a side
  `Medium` took 0.75 to 0.9 of the faster library's time on x64 and
  its time on Arm; on sums of 2 to 8 products a quarter to three
  fifths of it on Arm and within a tenth of it on x64; at 5 to 16 a
  side its time on x64 and 0.44 to 0.69 of it on Arm. Behind on both:
  `Higher`, by about 15 hundredths on cubes from 32 a side; a product
  of one or two rows, 1.4 to 1.5 times OpenBLAS on x64; and on Arm a
  product of few columns, 1.25 to 1.4 at 448 to 736 by 8, and
  `Medium` behind `Higher` at 6 rows by 128 to 224.
- **Where the kernel is behind**, each booked in
  [`docs/planned/optimization.md`, *Measurements still to
  make*](../planned/optimization.md#measurements-still-to-make):
  - **`Medium` from 12 to 64 a side**: up to 1.4 times OpenBLAS's
    time, and 1.5 at 100 by 100 by 10.
  - **`High` and `Higher` where a sum is more than their parts in
    turn**, and strict arithmetic on small cubes: 1.5 to 2 times
    `Medium`'s time from 32 a side.
  - **A vector by a matrix under strict arithmetic**: three times the
    libraries' time.
  - **A vector by a matrix of many columns, fused**: a third behind at
    200 columns.
  - **A short matrix by a vector under strict arithmetic**: 1.1 times
    what the reference compiler writes in line at 16 rows by 16
    products.
  - **A wide product of short sums**, 1,024 by 1,020 by 32: 0.34 to
    0.42 against oneMKL's 0.21.
- **BLIS is not made for the smallest products**, which it packs as it
  does the large; its figures there say so and nothing else of it.
- **One contender needed a larger stack than a thread is given**; the
  race ran on a thread with one of 512 MB for it. What the kernel
  keeps there is [*Nothing that grows with the matrices is on the
  stack*](#nothing-that-grows-with-the-matrices-is-on-the-stack).

## Made fast on one machine, and one result on every machine tried

The kernel was measured and tuned on one processor. What it gives was
then checked on others, which is a different claim and the only one made
of them.

- **Every size and limit in the kernel was measured on one machine**, an
  Intel processor of the Cascade Lake generation with vectors of 512
  bits: the tiles, the depth of a block, where packing begins, where a
  small product leaves the plain loops, how tall a matrix by a vector
  takes its lanes.
- **For other machines those are carried over, not measured.** The tile
  for vectors of 256 bits was measured on the same machine with its
  wider vectors switched off; the tile for 128 bits is that one,
  unmeasured; every limit is the same constant everywhere. Nothing here
  says how fast the kernel is on a processor of another make or
  architecture, and it may well be slower there than it need be.
  [`docs/planned/optimization.md`, *Measurements still to
  make*](../planned/optimization.md#measurements-still-to-make) lists
  what is known to want measuring.
- **What a machine gives was checked on every kind that could be had**,
  by a probe run on the hosted runners of the repository's host: for
  strict arithmetic and for each level of fused, with a kernel held to
  vectors of none, 128, 256 and 512 bits, in double and in single
  precision, over shapes that reach every routine, with the rows of
  each matrix together and apart as a section with a step has them, it
  works each product out and hashes its bits. Two things are held: that every
  width gives one hash on one machine, and that every machine gives the
  same.

  | Processor | System |
  |---|---|
  | Intel Xeon Gold 6230, the machine all else was measured on | Windows |
  | Intel Xeon 6975P-C | Linux |
  | Intel, family 6 model 207 | Windows |
  | AMD EPYC 7763, which has no vectors of 512 bits | Linux |
  | AMD, family 25 model 17 | Windows |
  | Arm Neoverse-V3 and Neoverse-N2 | Linux |
  | Arm, two models as a runner of Windows names them | Windows |
  | Apple M1 | macOS |
  | s390x, emulated, which keeps the most significant byte first | Linux |

  All agreed. The kernel as it is now was run on the first machine, on
  both of AMD's, on one of Arm's for each system, on Apple's and on the
  emulated one. The two of Intel's on hosted runners, and the second
  of Arm's on each system, are of runs before sections were read with
  their step and before single precision took its highest level in
  double: a runner's name is given machines of several makes, and
  which a run has is not chosen.
- **What that does not show.** The emulated machine took the shapes
  that reach every routine but the packed ones, to keep to the time a
  runner is given, and ran another build of the platform than the
  others; a machine of that byte order in the flesh was not had. A
  processor not in the table was not tried. And agreeing in bits says
  nothing of speed.
- **The probe is kept apart from this repository**, with others of its
  kind, and is run by hand against any commit of this one. It is to
  become a check of this repository's own.
- **A processor with no fused instruction gives the same bits.** The
  platform's fused operation rounds once whether the processor has the
  instruction or the platform works it out in software. Tried on the
  first machine with the platform told to use neither the instruction
  nor vectors wider than 128 bits, and again with none of the
  processor's instructions: every level gave the hash it gives with
  them, over eight shapes from 3 by 3 by 3 to sums of 2,100 products.
  How slow that is was not measured; every processor of Arm64 has the
  instruction, and those of the x64 architecture since about 2013.

## Trade-offs taken

What was chosen where something was given up for it, in one place, to
be looked at again. Each is told where it was decided; the figures are
of one machine.

Of the arithmetic and its levels:

- **A loop a program wrote is not the kernel's.** Its first caller
  translates programs, and keeps the order of a loop as it was written,
  always: the kernel is given what the language defines no order for,
  a product of matrices. A written loop's sums would gain nothing from
  an order of the kernel's, and a single sum little from vectors,
  which wait on its last addition.
- **`Basic` is one setting away and not where a kernel begins.** It
  is the plain loop's result, and takes about twice the time of the
  libraries of linear algebra from 33 a side, which sum in any order
  and fuse; and it is slower than `Higher`, by a quarter where it was
  measured. A caller that says nothing has `Higher`, and its products
  are not a reference compiler's bit for bit unless it asks for
  `Basic`.
- **`Higher` is the level nobody chose.** It takes 1.2 to 1.6 times
  `Medium`'s time, most at 32 to 64 a side, for a ceiling of 19
  roundings on a sum where `Medium` has 135:
  [`fused-arithmetic.md`](fused-arithmetic.md#a-level-has-a-ceiling-the-longest-chain-of-a-sum).
- **A level is a floor, not an order.** A matrix by a vector takes its
  sums in lanes, nearer than each level asks and faster: so a level's
  bits are those of the product's shape, not of one order for all.
- **Blocks' additions are compensated from eight blocks, and not
  below.** It costs a tenth to a sixth of a long product's time; and a
  level's ceiling is highest at seven blocks, just under it.
- **Compensating is done around the routines, not within the
  micro-kernels.** The product and its errors are read and written
  twice; within them it cost as much when it was tried, and every path
  would have had to change.
- **`Highest` takes the sums of single precision in double.** It wants
  a workspace of 4 to 8 megabytes from 512 a side; and a matrix by one
  vector takes 5 to 9 times `Medium`'s time, converting costing more
  than its products.

Of what is planned for a shape:

- **One volume says where packing begins under fused arithmetic**, 176
  a side in vectors of 512 bits. `Higher`, whose tiles fall behind
  packing sooner than `Medium`'s loops, loses a twentieth just below
  it; and a product of long sums would pack sooner than a cube of its
  volume.
- **On a processor of Arm a product of few columns is packed, and one
  of 32 to 96 rows.** Read where they lie they were faster in three
  runs, by a tenth with 16 columns, and slower in a fourth by up to
  two thirds, on a machine of the same processor's name; packing was
  steady. What differed between the machines was not found. Vectors
  of 256 bits take the same thresholds, not measured.
- **Sums of several blocks go by the plain loops in any product of
  1,024 elements or fewer.** Where the rows fill the tiles, 16, 24 and
  32 of them, the loops read 1.02 to 1.08 of the tiles' time; one rule
  was kept for all.
- **One vector of rows by five to seven columns takes the loop of
  eight sums.** Under strict arithmetic it is level, or a fiftieth
  behind, at sums of 8 products.
- **The loops that fold tiers and cascades take products of 16
  elements and fewer.** At 4 by 4 by 128 they take 1.2 times the tiles'
  time.
- **A strict product of more rows and fewer products than the loops'
  first limit stays the tiles'**, and so does not take the loops of
  eight sums that larger ones take.
- **A first matrix is copied onto the cache's lines only in vectors of
  512 bits, from 96 columns fused and 128 strict, a column of 8 lines
  and a matrix of 64 kilobytes.** Below those some shapes would gain
  and are not copied, since as many lost. A processor of AMD's with
  such vectors gains nothing and pays the copy, one to four parts in a
  hundred. The workspace is as large as the matrix.
- **Rows that fill no vector are read under a mask where the processor
  has one, and padded where it has none**: two paths kept and tested
  for one result, and micro-kernels written for the first alone.

Of the machine:

- **Every limit is a constant, measured on one machine.** Other
  processors are given the same, or what that machine gave with its
  wider vectors switched off. Narrower vectors keep 128 a side for
  packing, which was not measured again when 512 bits went to 176.
- **Four vectors of rows at a time is taken on Arm alone**, where it
  was measured. A processor of 32 registers and wider vectors keeps
  pairs, which were not tried against four there.
- **A tile of the narrowest vectors is twelve sums on every processor**,
  three vectors by four columns. An Arm processor has registers for
  twice as many, and a taller tile was not tried once the spreading
  was gone: `Medium` stood within a tenth of a library of linear
  algebra there from 128 a side, and strict arithmetic, which works a
  product and its sum apart, gained nothing and stands at more than
  twice it.
- **The planner is to take these from the machine.** Until it does,
  each of the limits above is a guess for any other processor:
  `docs/planned/planner.md`.
