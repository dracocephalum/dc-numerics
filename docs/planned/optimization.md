# Optimization: what is planned

What was measured of the kernel beside compilers and libraries, what
is to be done of it, and its backends. One of the parts of what is
planned, which
[`PLANNED.md`](../../PLANNED.md) lists. What is built is in
[`docs/design/optimization.md`](../design/optimization.md), where the
reasoning of each part moves when it is built. What chooses how a
routine is worked out on a machine, and the plans it works to, are in
[`planner.md`](planner.md).

The kernel was written beside its first caller, the runtime of
[Fortrania](https://github.com/fortrania/dc-fortrania), a translator of
Fortran, and what follows was planned there. Where it says a context,
a translation or a translated program, that caller is meant; a setting
named for Fortrania is that caller's own, which the kernel does not
read.

What compilers do to a translated program, twenty tests at nine
settings of each of two compilers, is the first caller's:
[`docs/planned/optimization.md`, *What was
measured*](https://github.com/fortrania/dc-fortrania/blob/main/docs/planned/optimization.md#what-was-measured).
Of the kernel's in it: a `MATMUL` of a 40 by 50 and a 50 by 30 kept
its bits at every setting of the reference compiler, whose product is
its library's at that size, and took other bits at every setting of
the second.

## Closing the gap to the reference compiler's library

Measured after fused `MATMUL` was built, on the machine of
[`docs/design/optimization.md`](../design/optimization.md): one core of
an Intel processor of the Cascade Lake generation, a product of 1,024 by
1,024 in double precision, vectors of 512 bits, the programs run in
turn, five rounds.

- **What the reference compiler's library does, from its source**, read
  for the facts and not copied: its `MATMUL` is a translation into C of
  a blocked product of matrices published on netlib, "Superscalar
  GEMM-based level 3 BLAS". It takes the product's columns 512 at a
  time, the shared dimension 256 at a time and the rows 256 at a time;
  copies each block of the first matrix, 256 rows by 256, into a buffer
  taken from the heap before working on it; and keeps a tile of 4 by 4
  elements of the product in sixteen sums. It is compiled with
  `-ffast-math`, which lets its compiler take those sums in another
  order, and once for each of several kinds of processor, plain, AVX,
  AVX2 with fused operations, AVX-512 and two of AMD's, of which it
  takes the first the processor has when the program first calls it.
  So its order is its compiler's and its processor's, and its fast
  arithmetic promises nothing of a not-a-number, an infinity or the sign
  of a zero.
- **Its order, found by its results**: on this machine each element's
  products are taken in parts of 256; each part in eight sums under way
  at once, the k-th product into the sum k modulo 8, a product and a sum
  in one rounding; the eight then added by halves; and each part's sum
  added to those before it. That order gave its bits for 200 elements of
  200, and with two roundings for 46. Eight is what a vector of 512 bits
  holds, so another processor's would likely differ.
- **What its compiler does with the program's own loops**, measured: at
  `-O2` it takes loops of one element at a time many at once, in
  vectors of 128 bits for a processor of no particular kind; with
  `-march=native` on this processor in vectors of 256 bits, not 512,
  which it prefers on Intel's processors unless told otherwise; and it
  takes a sum in its order, its products many at once and its additions
  one after another, unless `-ffast-math` lets it do otherwise, and then
  the order follows the width of the vectors.
- **The platform's compiler gives a routine all 32 registers of
  AVX-512 only if the routine calls nothing.** In a method that makes
  any call, values kept through a loop were held in the ten registers a
  call must keep on Windows, `zmm6` to `zmm15`, and the rest on the
  stack, loaded and stored at every turn; in one that calls nothing, 28
  sums stayed in registers and none went to the stack. So the
  innermost routines call nothing. Linux, where a call keeps no
  register of vectors, is to be measured.
- **One core's fused operations of 512 bits came to about 52 GFLOP/s
  with 24 sums under way or more**, and to about 24 with 8 to 20. Their
  latency and the two units that do them would have eight enough; this
  processor wanted 24. The reference compiler's library comes to about a
  third of it.
- **The length of the parts**, against the reference compiler's order,
  by the exact referee: parts of 64 are one part on a short sum, and
  were no nearer than strict there, where the library's eight sums
  under way made it twice as near; parts of 16 in blocks of 256 came as
  near as the library at every length tried, and nearer from 1,000
  products on. A part as long as a larger block for the cache was the
  slowest, so that letting the part follow the cache gained nothing.
  What came of it is the levels, below.

## Set against two libraries of linear algebra

Measured for the levels of the next part, on the same machine and one
core: Intel's MKL, set to one thread; BLIS, built from its source for
this kind of processor without threads, its `skx` configuration; and
libgfortran, the library of gfortran, the reference compiler, whose
`MATMUL` the part above describes. MKL was
measured by its results and its time alone, and not read.

- **Every routine was called from one process, in turn.** The machine's
  speed changed up to twofold from one minute to the next, and the same
  code run as two programs came out forty parts in a hundred apart. So
  the libraries, libgfortran among them, were loaded into
  the process of a prototype of the kernel; each round called every one
  once, in an order that turned; and what is given is the middle of the
  rounds' ratios to one routine, over fifteen rounds. Ratios so measured
  held to about one part in twenty in a race, and to about eight in a
  hundred from one race to another. Times are not given.
- **What each does with a sum, found by its results**, every element of
  a product of 64 by 64 having their bits:
  - BLIS takes each element's products in blocks of 256 of the shared
    dimension, a block in one sum, a product and a sum in one rounding,
    and adds each block's sum to those before it.
  - MKL does the same with blocks of at most 384, the sum divided into
    as few as that allows and evenly, the first taking what is left
    over: 1,024 products as 342, 341 and 341.

  Neither splits a block, so neither comes nearer than the length of a
  block allows, and neither chooses by accuracy. Each is a check of the
  kernel's own orders from outside, bit for bit.
- **What BLIS's source has for this processor**: a tile of 16 rows by 14
  columns in 28 registers, two vectors of rows against fourteen values
  of the second matrix, each spread over a register; the loop over the
  shared dimension written out four steps at a time; the tile of the
  product asked for from memory before it is needed; blocks of 256 of
  the shared dimension, which may grow to 320 to take in a short
  remainder, and of 240 rows. The sizes are those its authors' model
  gives for this processor's caches: a block of the first matrix is half
  of the second cache, and a panel of the second matrix most of the
  first.
- **How near each came** is in [`docs/design/optimization.md`, *Where
  the kernel stands beside compilers and
  libraries*](../design/optimization.md#where-the-kernel-stands-beside-compilers-and-libraries),
  up to 4,096 products. Beyond it, at 16,384 products of values from 0
  to 1: strict left a mean error of 2.6e-15, MKL, BLIS and libgfortran
  1.5e-16 to 1.6e-16, and the levels 4.4e-17 to 4.8e-17; without
  compensation `Medium` and `Higher` came to 1.6e-16 there, the blocks
  added one after another being what is left of the error. On sums
  that cancel to a thousand-millionth of their size, only `Highest`
  kept its digits.

- **libgfortran is nearest of the others on short
  sums, by its vectors**: its eight sums under way are the eight values
  of a vector, so that a sum of 32 products is four steps long and
  folded in three. The kernel's vectors hold eight elements of the
  product, a sum each, and it shortens a sum by taking it in parts
  instead. Below 32 products the library's advantage was gone: 1.1e-16
  at 24.
- **What made the prototype faster is built**, a tile of 2 vectors of
  rows by 14 columns with blocks of 256 of the shared dimension, a
  block's last part added to the product from the registers, a small
  first matrix read where it lies, and buffers kept from one call to
  the next, which was the most of the gain: [`docs/design/fused-arithmetic.md`,
  *A fused product takes each sum in the order its level
  names*](../design/fused-arithmetic.md#a-fused-product-takes-each-sum-in-the-order-its-level-names).
  Left of it: **the second matrix packed eight steps of eight columns
  at once**, turned in the registers, which gained up to 7 parts in a
  hundred.
- **What gained nothing on this processor**: the loop over the shared
  dimension written out four or eight steps at a time; asking memory for
  the product's tile or the first matrix ahead of need, in four ways
  tried, of which one cost two fifths; stores that pass the caches by,
  which cost 6 to 31 parts in a hundred; and a tile of 2 by 7 with a
  second set of sums in the registers. The platform's compiler had
  written the innermost loop as BLIS's is written by hand, 28 sums in
  registers and none on the stack, and this processor runs far enough
  ahead of itself to do the rest. BLIS writes its loops out by the
  processor: four steps for most, 32 for one of narrow cores. So these
  are kept as choices of a plan, for processors that want them.
- **What changes no bit**, each checked bit for bit over products with
  ragged edges: the tile, the heights of the blocks of rows and columns,
  writing the loop out, asking memory ahead, packing in either way or
  reading in place, and which buffers are used. What changes bits is
  the order alone: the length of a part, how parts are gathered, the
  depth of a block, and compensation.
- **MKL's lead that is left** is a sixth to three tenths on large
  products through the whole pipeline, more on those of few terms, and
  not explained; it is measured from outside only.

## How near fused arithmetic comes: a level, and an order for each sum

Fused arithmetic promises nearness, and a program may ask for more of
it. Decided: the levels, their names, and that a level is a floor.
Built: the level as an option of the kernel, the order as a
value, and the product of matrices in every order below, with the
blocks' compensation, [`docs/design/fused-arithmetic.md`, *A fused product takes
each sum in the order its level
names*](../design/fused-arithmetic.md#a-fused-product-takes-each-sum-in-the-order-its-level-names).

- **The level is the kernel's option, `KernelOptions.ArithmeticAccuracy`**,
  which a caller gives as it makes a kernel. The first caller takes it
  from a setting of its own, `FORTRANIA_KernelArithmeticAccuracy`, or
  `Fortrania.KernelArithmeticAccuracy` in the application's settings,
  read once by the process, as PyTorch's
  `set_float32_matmul_precision` is one setting of a process. Its values
  are `Basic`, the plain loop's, and above it `Medium`, `High`,
  `Higher`, which is taken where nobody says, and `Highest`, read by
  name; their numbers keep the order for a comparison, are never
  changed once given, and are not a program's to write. It never
  changes a type or takes an approximate function. A routine of the
  kernel takes the level of the kernel it was planned by, so that a
  caller may hold kernels of several levels for parts of its work.
- **There is no level below `Medium`.** One sum for each block, as the
  two libraries above take it, costs the same as `Medium` and is
  further.
- **A level is a floor.** The planner gives at least the nearness the
  level names, and more where more costs nothing: shorter parts on a
  product of few terms, whose time is the writing of the product. Three
  rules hold it:
  - **The choice is worked out, never timed**: from the level, the
    lengths and the plan, so that one input gives one result run after
    run.
  - **It comes from a model of cost**, the measurements above turned
    into rules.
  - **The tests hold the floor**, by the exact referee, and not which
    order was taken above it.
- **The order of a sum is a value, `SummationOrder`**, of five numbers:
  its kind, the length of a part, the length of a group of parts, the
  depth of a block, and from how many blocks the adding of blocks is
  compensated. It is written as a short code, and read back from one,
  for a test, a log, and later a setting:

| Code | The order |
|---|---|
| `P128` | Parts of 128 products, each one sum, added one after another |
| `T16-64` | Tiers: parts of 16 added one after another into a group of 64, and the groups likewise; a third length would gather the groups |
| `C8` | A cascade: parts of 8 folded in pairs as a counter in binary carries, so that a block's parts make a tree |
| `D2` | Every product and every addition with its error kept and added at the end, Ogita, Rump and Oishi's Dot2 |
| `S8` | Stripes: eight sums under way along the sum, folded by halves, which is libgfortran's order on the machine measured on |

After the kind come the depth of a block and the compensation:
`T16-64.k256.c8` is tiers of 16 and 64 in blocks of 256, compensated
from eight blocks; the block is a tier above them, so that a third
length has room only in deeper blocks. The tiers' sums are kept in
memory and not in registers, so their number is not the processor's
to limit; the cascade is where a tier for every doubling leads. BLIS above is `P256.k256`, and MKL `P384` divided
evenly. What only speed follows is to be written after an `@`:
`T16-64.k256.c8 @ 2x14`, the tile in vectors of rows by columns. The
depth is what BLIS calls KC, and the tile its MR by NR.

- **Compensation is of the blocks**: each block's sum is added to the
  product with the addition's own rounding error worked out, Knuth's
  TwoSum, and kept in a matrix beside the product, which is added at
  the end. It makes the error of a long sum level, and costs memory and
  not arithmetic: a tenth more time with blocks of 256, and four tenths
  with blocks of 128, which is why the blocks are of 256. It is taken
  from eight blocks on; below that the blocks' additions are too few to
  matter.
- **What each level runs**, as built, with the time and the nearness
  the prototype measured:

| Level | Order | Time against `Medium` | How near |
|---|---|---|---|
| `Medium` | `P128.k256.c8`; `P16` where it costs nothing is not built | 1 | Nearer than both libraries of linear algebra, by up to three times |
| `High` | `T16-64.k256.c8`, and parts of 8 for sums of up to 64 | 1.1 to 1.15 | About libgfortran, and nearer from 128 products on |
| `Higher` | `C8.k256.c8` | 1.3 to 1.55 | Nearer than libgfortran, but for a tie at sums of 32 to 48 |
| `Highest` | `D2` | 8 to 11, which is its arithmetic's cost: eleven operations where `Medium` has one | Every digit, on sums that cancel too |
| The first three, for a matrix of up to 128 rows by a vector and for a vector by a matrix, sums of 8 to 128 products, of 16 at least with fewer than 4 rows and of 24 on one element | `S8` | 0.45 to 0.7 | As `Higher` |

A level is a floor, so where one order is both nearer than a level asks
and faster than its own, every level below takes it: `S8` is the first,
built, `docs/design/fused-arithmetic.md`. More such are looked for where a
product waits on its arithmetic and not on memory, which is where an
order can be both.

Each level's ceiling, the longest chain of a sum in its order, is built
and tabled, `docs/design/fused-arithmetic.md`. Two things follow it:

- **The benchmarks hold every contender to a ceiling.** The referee has
  the exact sums and can have the sum of the sizes: a run of nearness
  then says each contender's error in half units of the sizes, beside
  the level's ceiling, and a kernel past its own fails the run.
- **A program asks for a ceiling and is given the level.** The chain is
  inside the kernel; a way to ask it from outside, or to choose a
  level by the roundings a program can bear, waits for a caller.

Every level but `Highest` was faster than libgfortran. Tiers of 8 and 64
came within a twentieth to a tenth of
the cascade's error at 1.2 to 1.3 times `Medium`'s time, and nearer with
compensation; it may yet take `Higher`'s place. A cascade of parts of
4 matched libgfortran at 32 products and cost a
seventh more than parts of 8 for a twenty-fifth less error: left out.

- **The best part is as long as the square root of what it divides**: a
  sum's error grows with the length of a part and with how many parts
  are added one after another, and the two are equal there. In blocks of
  256 that is 16, at every length of sum, since the blocks are added
  apart; and 8 for a sum shorter than a block of 64.
- **The order follows the level and the product's shape, and nothing of
  the machine.** Tiles, blocks of rows and threads change no bit, and
  an element's sum is taken in one place of a vector whatever the
  vector's width. So one rule, a function of the level and the sizes
  alone, serves a caller as it runs and is to serve one that knows its
  sizes beforehand, as a translator does, where a size is a constant. It asks two things: that the depth of a block
  belongs to the level and not to the caches, which a tile's width can
  make up for; and that threads divide rows and columns, or divide a
  sum only into blocks gathered in an order fixed beforehand. Held on
  processors of four makers, under three operating systems and in both
  byte orders: [`docs/design/optimization.md`, *Made fast on one
  machine, and one result on every machine
  tried*](../design/optimization.md#made-fast-on-one-machine-and-one-result-on-every-machine-tried).
  What is promised of it is in [`planner.md`](planner.md).
- **What nearness does not settle holds at every level.** A sum that is
  an infinity or not a number is given as it is, and no error is added
  to it: without that, `D2` and compensation make a not-a-number of an
  infinity. Each level is tested on such values, and on sums that
  cancel.

## Many elements at once: the patterns

**Many results at once keep their bits; the terms of one result at once
do not.** An element worked out alone is the same whichever others are
worked out beside it, so whatever is element by element, whatever moves
values and does not compute them, and whatever computes exactly, is
strict arithmetic's. Only a sum or a product of reals over many elements,
whose order is its rounding, is fused arithmetic's; and an element's
product and sum, which fused arithmetic may join into one rounding. What
a translated program does over many elements, pattern by pattern, with
what each arithmetic takes of it and what is built, is a table of
[`FEATURES.md`, *Optimization*](https://github.com/fortrania/dc-fortrania/blob/main/FEATURES.md#optimization), which
changes as each is built.

- **Which half is whose**: what sees a pattern in a program and hands
  it over is the first caller's, and that table with it; what each
  arithmetic may take of a pattern, and the routine that takes it, are
  the kernel's.
- **Not planned:** mathematical functions over many elements at once,
  which would keep the bits only were the single ones ours too, and
  they are the system's, as the reference compiler's are; and
  `RANDOM_NUMBER`, whose generator is one stream, a value after
  another. Only turning its integers into reals could be done many at
  once; jumping ahead in the stream, which the generator allows, could
  split it, and is for later.
- **`MAXVAL` given a not-a-number** is to be settled when it is built:
  the reference compiler passes over it and gives the largest of the
  rest, and the platform's routines over spans give the not-a-number.
  Which is the better answer is a question of what a program means by
  it, and not of accuracy.
- **The platform's routines over spans**, `System.Numerics.Tensors`,
  are a package of their own, not of the platform's framework. Where
  they are drawn on, two of them want care: their sum takes the
  elements in another order, so it is fused arithmetic's at most; and
  their largest gives a not-a-number where any element is one. The
  kernel is our own, and draws on them, attributed, where that helps.

## The kernel takes sections whose rows lie apart

Built: every `MATMUL` of numbers is the kernel's, in the arithmetic
and the order of the process and the level, wherever the rows and the
columns of its matrices lie,
[`docs/design/optimization.md`](https://github.com/fortrania/dc-fortrania/blob/main/docs/design/optimization.md#matmul-of-arrays-and-sections-is-the-kernels).
What it promises, what it costs and what is left of it:

- **Left to do**: a product of rows that lie apart is packed from the
  size one of rows together is, though its rows are copied whatever is
  done, so the size it pays from is to be measured. An expression
  given as a matrix reaches the kernel worked out whole into a
  temporary array, which is the translator's to mend and is planned
  with it: [`docs/planned/optimization.md`, *Sums and their
  order*](https://github.com/fortrania/dc-fortrania/blob/main/docs/planned/optimization.md#sums-and-their-order).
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
  | gfortran `-O2`, its library | 440 | 44 | 68 | No |
  | gfortran `-O2`, written in line | 423 | 248 | 222 | Yes |
  | gfortran `-O3 -march=native` | 539 | 95 | 71 | No |
  | ifx `/O2 /fp:precise` | 269 | 183 | 274 | Yes |
  | ifx `/O3 /QxHost` | 530 | 60 | 87 | Yes |

  Neither brings the rows together of itself, and each takes six to ten
  times as long as on rows that lie together where it is built for
  speed. The reference compiler's library gives other last bits for the
  two, taking each another way.

## What the benchmarks' ladder found beside the libraries

The ladder of 316 shapes in double precision, with oneMKL and OpenBLAS
on one thread beside the kernel's strict arithmetic, `Medium` and
`Higher`; one run, on a machine that was not quiet, the reference
compiler against itself reading 0.81 to 1.62, and before the first
item below was mended. Medians, of a level's
time over the faster library's, and of `Higher`'s over `Medium`'s, by
the side of a cube:

| A side | `Medium` over the library | `Higher` over the library | Strict over the library | `Higher` over `Medium` |
| --- | --- | --- | --- | --- |
| 1 to 4 | 0.61 | 0.61 | 0.58 | 1.00 |
| 5 to 8 | 1.17 | 1.17 | 1.29 | 1.00 |
| 9 to 16 | 1.21 | 1.39 | 1.53 | 1.09 |
| 17 to 32 | 1.14 | 1.71 | 1.71 | 1.45 |
| 33 to 64 | 1.18 | 2.17 | 1.86 | 1.85 |
| 65 to 128 | 1.20 | 1.88 | 2.11 | 1.54 |
| 129 to 192 | 1.43 | 1.85 | 2.13 | 1.27 |
| 193 to 256 | 1.27 | 1.60 | 2.10 | 1.25 |

`Medium` was level with the faster library or ahead in 25 of the 316,
and in 45 of the 72 sections. The libraries are free of the language's
order and of any other; strict arithmetic is not, and is in the table
to be seen, not to be closed. What follows, by what it would gain:

- **`Higher` over `Medium` at 17 to 128 a side.** The end of a
  cascade's block is mended, `docs/design/fused-arithmetic.md`, and
  took a sixth off at 32 to 64 a side. Left, measured against
  `Medium`'s plain loops in one process:
  - **Parts of 8 cost the plain loops 1.2 to 1.45 times parts of 128**,
    and parts of 4 1.5 to 2: about the same for each part, whatever
    its length. A part's sums are begun and added to the totals, and
    its loop left. To try: a part of 8 written out, with no loop.
  - **The tiles cost 1.1 to 1.67 times the loops in the same order**
    up to 64 a side, most at the shortest sums, and nothing at 256
    products. `Medium` takes the loops there, and the levels above the
    tiles. To try: loops that fold tiers and cascades with eight sums
    under way; those there are have four, and took 2.2 to 3 times.
- **On hosted machines, 2026-12-24, three of these are gone.** The
  ladder and the families beside OpenBLAS and MKL, on processors of
  x64 with vectors of 512 bits and on Neoverse-N2: at 129 to 192 a
  side `Medium` took 0.75 to 0.9 of the faster library's time on x64
  and its time on Arm; sums of 2 to 8 products a quarter to three
  fifths on Arm and within a tenth on x64; 5 to 16 a side level on
  x64 and 0.44 to 0.69 on Arm. What follows of them is of the machine
  they were first measured on. Left on both: `Higher` about 15
  hundredths behind on cubes from 32 a side; a product of one or two
  rows 1.4 to 1.5 times OpenBLAS on x64; and on Arm a product of few
  columns, 1.25 to 1.4 at 448 to 736 by 8, and `Medium` behind
  `Higher` at 6 rows by 128 to 224, which a level that is a floor
  need not be.
- **What `Higher` costs over `Medium`, and what was tried of it,
  2026-12-24.** A sum folded in parts of 8 has an addition more for
  every 8 products, so 1.125 times `Medium`'s time is the least it
  can take. On cubes, on hosted machines, a commit's kernel beside
  another's in one run: packed it takes 1.14 to 1.18 on Neoverse-N2,
  which is that least, 1.19 to 1.25 in vectors of 512 bits and 1.26 to
  1.35 in 256; read where it lies, 32 to 96 a side, 1.34 to 1.42 on
  Neoverse-N2, 1.3 to 1.5 on a Xeon of 512 bits and 1.04 to 1.11 on an
  EPYC of 256. With parts of 32 it takes `Medium`'s time everywhere,
  so what is over the least is of the folding and not of the tiles.
  - **Tried, and brought back**: the folding of four parts written
    out, so that three of four ask no loop which levels to carry to;
    and a part's eight steps written out with no loop around them.
    Neither gained on any machine by more than a run's noise. Both
    lost on Neoverse-N2, to 1.87 times `Medium`: in the longer method
    the platform's compiler no longer found that two products
    multiply by the same value, and copied it for the second, an
    operation more on the pipes the products need. Where it stops finding
    it was not looked for.
  - **So what was to be tested was not, on that processor**: whether
    a processor guesses wrong where the loop of 8 steps is left, once
    a part. To test it the value has to be made a vector once, by the
    micro-kernel, and handed to both products, which the kernel's
    arithmetic has no entry for yet.
  - **The code the compiler makes is not what is wrong**: on
    Neoverse-N2 a step is two rows read, four values, and eight
    products fused into eight sums, and nothing on the stack; read on
    a hosted runner, by a workflow of a throwaway branch.
- **129 to 192 a side, where packing begins**: `Medium` 1.43 times the
  faster library, 1.5 to 1.9 at 132 to 168. Packing now begins at 176
  a side in vectors of 512 bits, `docs/design/fused-arithmetic.md`,
  which took a fifth to a quarter off `Medium` at 130 to 160. Left:
  - **The volume for narrower vectors**, 128 a side as before. On
    Neoverse-N2 `Medium` took the faster library's time at 129 to 192
    a side, above; a processor of x64 that has no more than 256 bits
    is still to be measured there.
  - **A volume is not the whole of it**: `Higher`'s tiles fall behind
    packing sooner than `Medium`'s loops, and a product of long sums
    sooner than a cube of its volume. For the planner.
  - **Strict arithmetic between 128 and 192 a side**, the tiles': the
    loops and the tiles read within a tenth of packing either way, and
    nothing was changed.
- **Short sums**: 24 by 24 by 2 to 8 products took `Medium` 1.45 to
  1.7 times the faster library.
- **5 to 16 a side**: a fifth behind, OpenBLAS the faster there.
- **What was found of those two, and what was not.** A call of the
  plain loops costs as much as 20 calls of a routine that does
  nothing, before it has added a product: one element by one product
  took 20 such calls, 8 by 8 by 2 took 23, and 24 by 24 by 2, nine
  turns of its loops, 95 to 100. No one cause was found: the code the
  platform's compiler writes for the loops was read and calls nothing,
  and keeps its sums in registers. What is left is many small things,
  the arguments handed on, the order asked about four times, a mask
  made, registers saved, and the branches of a loop of two turns. To
  be taken with a profiler that counts them, which this machine has
  not; and by the planner, which could hand a short product a routine
  that asks nothing.
  - **Planning is not it**: a context keeps its last plan, so a
    product of the shape before is not planned again. Planned for
    every call, a product of 4 to 8 a side took half as long again.
  - **One small thing mended**: whether a width has masks was asked
    by a call in every loop that has leftover rows; it is now known as
    the loop is compiled. 24 by 24 by 2 and 7 by 7 by 7 read a
    twentieth less, in three runs of each build in turn.

## Backends as classes, arithmetic as a type

Each routine of the kernel has one body for each backend, and the
arithmetic is a type parameter, a structure the platform's compiler
builds the body for once for each arithmetic, so that one loop serves
both. Built, with the product of matrices:
[`docs/design/optimization.md`, *The kernel's routines give the
textbook's bits at their first level, as fast as that
allows*](../design/optimization.md#the-kernels-routines-give-the-textbooks-bits-at-their-first-level-as-fast-as-that-allows).
Left:

- **Where fused arithmetic's order follows the machine**, each
  configuration it can take, a length of part or a number of sums under
  way, is to have a scalar definition of its own order, which the tests
  hold that configuration's bytes to.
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
  as Java's `strictfp` is, every operation rounded as IEEE
  754 has it in the order written, and as the strict models of Intel's
  and Microsoft's compilers are, which promise the flags of floating-point
  exceptions and modes of rounding besides, as this does not. Not
  "standard": here that is the standard of the language, which lets a
  compiler take a sum in any order that is the same in mathematics, the
  very freedom strict arithmetic refuses. Not "tier" for the two kinds of
  arithmetic, which reads as a rank and is also the name of the
  platform compiler's levels of compiling; and not "path" for the backends, which in a runtime
  of files is a file's. The words are in the first caller's
  [`GLOSSARY.md`](https://github.com/fortrania/dc-fortrania/blob/main/GLOSSARY.md).
- **A native backend, which calls built libraries of a platform, may
  come after.** It leaves what the first caller is for, code that is
  managed throughout, so it is an extra, kept out of what is published
  unless asked for, with its binaries for each platform and their
  terms; and what it gives is an unrated kernel's,
  [`planner.md`](planner.md), and never what is set against a
  reference. What native code is good for is whole routines, a product
  of matrices, and not one sum.

## A device beside the processor, far off

A graphics processor would be another backend, and would keep both
kinds of arithmetic as they are. Not planned beyond what follows, which
was written while the kernel was its first caller's and so has a
context register the device. A caller may as well hold a kernel and
never learn where its work is done: who knows of the device is not
designed.

- **One contract, many devices.** The interfaces differ too much to be
  one backend: CUDA, HIP, Metal, Vulkan, OpenCL, DirectX and SYCL, each
  with its own language, platforms and defaults. What is one is the
  contract: a routine's parameters, each arithmetic's guarantee, and the
  tests against `Scalar` under each. The basic linear algebra routines are the
  precedent: one interface, and the reference routines, OpenBLAS, MKL and
  cuBLAS behind it.
- **Each device a package of its own**, named for what it uses, `Cuda`
  first if any, which an application takes in and registers on a
  context, as it gives a context its files and its heap; nothing of it
  in this library, nor in a caller's runtime. Generated code holds its context already, and gives it
  to a routine of the kernel as one more argument. The arithmetic is the
  process's, a constant inside every loop; the device is the context's,
  asked once for each call, so it can be an object, and two contexts
  can have two devices, or none.
- **The backend is chosen call by call**: the device, where one is
  registered, takes the routine, its type and its arithmetic, the work is
  large enough to pay for copying to it and back, with a size for each
  routine on each device, and the device is well; else `Simd` where the
  platform has vectors; else `Scalar`. Under strict arithmetic every
  backend gives its bits, so falling back changes only speed, a device
  out of memory or its driver failing included, and a device that
  cannot give them for a routine declines it, and never gives something
  near them. Under fused arithmetic a device takes an order of its own,
  held to the same nearness as the processor's.
- **What makes a device pay is data kept on it** between calls, which
  is a heap's whose memory lives on the device: its first caller's [`memory.md`, *A
  context's native memory comes from one
  heap*](https://github.com/fortrania/dc-fortrania/blob/main/docs/planned/memory.md#a-contexts-native-memory-comes-from-one-heap).
- **The textbook's bits are there to be had.** A thread for each element
  of a product, adding its products in order, is many results at once,
  which keeps the bits, and is what such a processor does best. What is
  to be turned off is its compilers' defaults: CUDA joins a product and
  a sum in one rounding unless told not to, and its options for speed
  take small numbers of single precision as zero.
- **What it would gain is unmeasured.** The libraries translated work in
  double precision, which the graphics processors of an ordinary machine
  run at a thirty-second to a sixty-fourth of their speed in single, and
  those made for data centres at full speed.

## Measurements still to make

- **The sizes of the blocks for other processors**: 128, 512 and 4,096
  were measured on one; the planner is to work them out from the caches.
  Where packing starts, by kind of vector, likewise.
- **The registers on Linux**, where a call keeps no register of
  vectors, so that a value kept through a call would always go to the
  stack.
- **Sums of 32 to 48 products**, where libgfortran is as near as any
  order of the kernel's short of `D2`, or nearer:
  6.1e-17 at 32 against the cascade's 6.3e-17. Its eight sums under way
  cost it nothing there, and a part of four steps costs the kernel a
  seventh of its time. A challenge left open.
- **`Highest` in a packed tile**: tried at 4 to 7 times `Medium`'s time
  where the loops built take 8 to 11, but against a `Medium` slower
  than the one built since; to be measured again.
- **The packed tile of 128 bits on a processor of Arm64**, which has
  32 registers where one of x64 without vectors of 512 bits has 16:
  the tile there is the one measured for 256 bits, and may want to be
  larger. The small product's loops take four vectors of rows there
  already, `docs/design/optimization.md`.
- **Vectors of 256 bits, at length.** On the machine at hand the
  kernel held to 256 bits stands beside libraries that take 512, which
  says nothing of a processor that has no more than 256. A hosted
  machine is such a processor now and then, one of AMD's, and what was
  seen there is above; a ladder taken on one is left.
- **The small cubes, further.** With eight sums under way `Medium` is
  between OpenBLAS's time and 1.4 times it from 8 to 64 a side,
  `docs/design/optimization.md`. What is seen of the rest:
  - **OpenBLAS keeps twelve and sixteen sums under way**, two vectors
    of rows by six columns and four by four, where the kernel keeps
    eight, the fewest that leave nothing idle and none to spare when a
    value comes late. Tiles of two by six and of four by four are to be
    tried, in the registers the totals of a sum's parts now take.
  - **A vector of rows that makes no pair is slower than a pair**, by a
    half for each product, and why is not known:
    [`unexplained.md`](unexplained.md).
  - **Each group of columns costs some hundred cycles beside its
    loop**, and a product of 100 by 100 by 10 has many short ones.
  - **`High` and `Higher` past their parts in turn**, sums of more than
    64 and of more than 24 products: tiers of several groups and a
    cascade of many parts have no loop of eight sums, and stay with
    the small tiles at 1.5 to 2 times `Medium`'s time.
  - **Strict arithmetic** has two operations for each product, and is
    0.25 to 0.57 of the reference compiler's time on these cubes where
    `Medium` is 0.17 to 0.34. Nothing is known to mend it but fused
    arithmetic.
  - **A processor with 16 registers** keeps the loops of four sums;
    what eight would give it in vectors of 256 bits, spilling or with
    fewer columns, is not measured.
- **The loops that are no micro-kernel, by width**: those of the strict
  tiles, of `Highest` and of the pass that adds a block with its errors
  are in vectors of 512 bits and then in the platform's own, and are to
  be written for each width as the micro-kernels and the small
  products' loops are.
- **Vectors of 64 bits**, an idea kept for the pleasure of it: Arm has
  them, as the first processors of x86 with vectors did, and they hold
  one value of double precision, which is no vector, or two of single.
  Nothing is expected of it.
- **Stores under a mask on processors of AMD.** Some of them are slow
  at such a store in vectors of 256 bits, and the rows of a very small
  product that fill no vector are stored so wherever the processor has
  the instruction. Measured on one of Intel's alone; to be measured
  there, and the rows taken one element at a time on a processor where
  that is the faster.
- **Lanes for a tall matrix by a vector.** `S8` is taken up to 128 rows:
  taller, its eight columns read at once wait on memory. Two or three
  vectors of rows at a time, or a block of rows with its lanes kept in
  memory and the columns read down, may carry it further.
- **Lanes along the sum in narrower vectors.** Built for each width,
  `docs/design/fused-arithmetic.md`, and measured in vectors of 512 bits
  alone. In vectors of 256 bits a sum's lanes fill two and two columns
  are taken at once, in those of 128 four and one: to be measured on a
  processor of each, and more columns taken at once where registers
  allow.
- **A vector by a matrix under strict arithmetic, further.** Its sums
  are one after another; eight columns' sums are now under way at
  once, `docs/design/optimization.md`, and it takes 0.15 of the
  reference compiler's time at 1 row by 64 columns by 64 products and
  at 200 columns by 100, where the libraries take 0.039 to 0.067 and
  the lanes of fused arithmetic 0.044 to 0.053. What is left is vectors
  across the columns, which want a row of the second matrix lying
  together: by a copy, which costs as much as the loops do now unless
  it is made in vectors, or by turning a block of it in registers.
  Working the products out ahead in vectors along the sums was tried
  and gained nothing.
- **A vector by a matrix of many columns, fused.** At 1 row by 200
  columns by 100 products the lanes took 0.053 of the reference
  compiler's time in the second race of 2026-12-21, and the libraries
  0.039 to 0.044; at 64 columns by 64 they are level. Not looked into.
- **A short matrix by a vector under strict arithmetic, still.** Four
  vectors of rows at a time brought 16 rows by one column by 16
  products from 1.4 times the reference compiler's time to 1.1, where
  OpenBLAS takes 0.85 and the fused lanes 0.97. A product of two
  columns keeps two stand-ins of its four sums, and is not measured.
- **What is left before the loops of the smallest products.** A
  product of 3 by 3 by 3 takes 1.15 to 1.25 times a plain loop's time
  through a context and one of 2 by 2 by 2 1.6 times,
  `docs/design/optimization.md`: the call through the context, the plan
  looked up among those kept, and the routine found by the plan. What
  the translator could do for a product whose sizes it knows, a call
  that needs no plan or the loops written in line, is not looked into.
  Loops in line would give strict arithmetic's bits always, being the
  textbook's order; and a fused level's where the sum is one part of
  its order, with the fused operation written out, which is every
  product small enough to be worth it. Since the arithmetic is the
  process's and known only as a program runs, the loops would be a
  routine of the library's taken in line and not text of the
  translation: it asks a value that never changes which arithmetic to
  take, which the platform's compiler settles once, and so the bits
  stay the library's to say. Raced since, a product of 3 by 3 by 3 is at 0.85 to 0.91 of the
  reference compiler's time and ahead of every library.
- **The shortest sums taken in lanes, on other processors.** 8, 16 and
  24 products by the shape, measured in vectors of 512 bits alone.
- **Lanes for every product whose sums are short.** Along the rows a
  product of four rows by four columns and more took 1.8 to 3.8 times
  `Medium`'s time in a first routine of one column at a time; with
  tiles of several columns it may come near enough to be every level's
  order for short sums, and then also what a plan that chooses by
  length alone would take.
- **`Medium`'s parts on a product of one column.** They keep one sum
  under way for each vector of rows there, and three spare ones worked
  out and not stored: four vectors of rows at a time would use them.
  Where the lanes are not taken, a tall matrix by a vector or sums of
  more than 128 products.
- **The lanes against the strict tiles, at 128 rows.** Two vectors of
  rows at a time brought the lanes from 1.25 to 1.5 times the strict
  tiles' time to 0.52 to 0.92 of it up to 64 rows, and to 1.05 at 128
  rows by 64 products, where it was 1.33. What is left there is not
  looked into; taller, the lanes are not taken.
- **A wide product of short sums, where MKL leads most.** At 1,024 by
  1,020 by 32 the levels took 0.34 to 0.42 of the reference compiler's
  time in the same snapshot and oneMKL 0.21; the prototype was a tenth
  to a fifth behind there, and nothing tried explained it.
- **A matrix of `REAL` by one vector at `Highest`, converted as it is
  read.** `Highest` takes the sums of `REAL` in `DOUBLE PRECISION`,
  built: [`docs/design/fused-arithmetic.md`, *`Highest` takes the sums
  of single precision in
  double*](../design/fused-arithmetic.md#highest-takes-the-sums-of-single-precision-in-double).
  A matrix by one vector takes 5 to 9 times `Medium`'s time there, as
  converting the matrix costs more than its products; a loop that
  converted each vector of rows as it read it took 1.3 to 2.2 in a
  rough form, in one sum from end to end, which is not the order the
  lanes give such a product. To build in that order. The products
  below 16 a side likewise, 2 to 6 times. What it costs is the
  conversion, which is bound by storing the doubles and not by
  converting: 0.3 to 0.7 of a nanosecond an element on the machine
  measured, in the first cache or out of it, where a fused product of a
  large matrix takes 0.05. So smaller blocks gain nothing, and only a
  loop that never stores the doubles would; each order a product of one
  column takes wants such a loop of its own.
- **`MATMUL` of `COMPLEX`, in two parts.** It is plain loops today.
  Under fused arithmetic the order of a sum is the kernel's to define,
  and the real part of a complex product's sum is one sum of reals of
  twice the length, as the imaginary part is: the first matrix's real
  parts beside its imaginary ones, negated for the one and not for the
  other, by the second's real parts over its imaginary ones, or the
  reverse. So a routine in front of the kernel, which takes the parts
  apart block by block as singles are converted, gives every level its
  order and its nearness with the routines built, at four fused
  operations a complex product. Under strict arithmetic each complex
  product is formed and rounded before it is added, which no sum of
  reals gives: that wants the scalar definition, tiles of its own from
  the generator, and first what the two compilers do in forming the
  product, measured. The fused part may come at any time; the strict
  part with the complex types themselves, which are still its first
  caller's: [`ROADMAP.md`](https://github.com/fortrania/dc-fortrania/blob/main/ROADMAP.md).
- **Singles are timed against doubles, and not yet against a
  library.** On whole vectors they take 0.45 to 0.65 of the doubles'
  time at every level, twice the elements to a vector. The sizes at
  which routines change are counted in products and in vectors, so
  they follow the type; none was measured for singles apart.
- **No order is known between `Higher` and `D2` for `DOUBLE
  PRECISION`.** An addition's error takes six operations to have
  exactly where which value is the larger is not known, and a fused
  product and sum's error is not one value: a correction short of
  `D2`'s costs nearly what `D2` does and keeps less. By the arithmetic, not
  measured.
- **Copies the kernel makes already, made on lines of the cache.** A
  first matrix read where it lies is copied onto lines where that
  pays, [`docs/design/optimization.md`, *A first matrix read where it
  lies is copied onto lines of the cache, where that
  pays*](../design/optimization.md#a-first-matrix-read-where-it-lies-is-copied-onto-lines-of-the-cache-where-that-pays).
  Three copies are made off the lines and so copied a second time, or
  left off them: rows that lie apart brought together, single
  precision's doubles at the highest level, and the blocks of a long
  sum that is compensated. Each is to be laid on lines as it is made,
  which costs nothing more.
- **The copy onto lines where it was not found to pay.** With fewer
  than 96 columns, a matrix under twice the first cache, or columns
  under eight lines, the copy lost at some moments what it gained at
  others, by what else the machine was doing: the product itself
  gains a fifth to a third there too. A copy that does not go through
  the second cache would gain it, the matrix copied a few columns at a
  time as the product comes to them; not tried.
- **The loops that fold tiers and cascades, against the tiles.**
  Measured beside the rows read under a mask: the loops took 1.5 to 2
  times the tiles' time at 7 and 8 rows by 4 to 16 columns of 64 to
  1,000 products; half of it at 3 by 3 by 100; and 1.2 times it at 4
  by 4 by 128, which is the loops' today. They keep what a cascade
  holds in memory and have four sums under way. The line between the
  two, at 16 elements, is to be drawn again.
- **The parts of a sum under way together, where a product has few
  sums.** A level's parts are sums of their own until they are added,
  so two parts of one element can be under way at once and give the
  same bits: `Medium`'s two parts of a block, and the eight and
  sixteen of the levels above. A product of one vector of rows by one
  to three columns has one to three sums under way where the processor
  adds to eight. Not measured.
- **`D2` only for the sums that need it, far off.** A sum taken in a
  level's order with a bound on its error kept beside it, the sum of
  the products' sizes, two or three operations more for a vector of
  products where `D2` takes eleven; and `D2` again for the elements
  whose bound says digits were lost. The result follows from the values
  alone, so every machine would give the same, but it is an order of
  its own with its own bits and not a faster `D2`, and where most sums
  cancel it costs more than `D2` does. An idea, neither looked up nor
  measured; after threads, which gain more of `D2`'s time for less.
- **The size of a block as an option of the kernel, later.** Two sizes
  are fixed in the kernel: two megabytes for a block of singles
  converted to doubles, and half a megabyte for a block of rows that
  lie apart brought together. Both trade memory a caller keeps for
  speed and change no bit, so a caller could set them for a kernel as
  it sets the widest vector: less where memory is short, more where
  products are large. Not needed yet; with the planner's sizes for
  other processors, which are of the same kind.
