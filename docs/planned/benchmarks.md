# Benchmarks: a driver, shims, and sets of cases

How the kernel, and later whole programs, are timed and checked against
others: one driver that knows nothing of what it runs, a small program
around each contender, and cases kept as data. One of the parts of what
is planned, which [`PLANNED.md`](../../PLANNED.md) lists. What is built
of it is [`tools/benchmarking`](../../tools/benchmarking/README.md),
and why it is built so, with what its first runs found, is in
[`docs/design/benchmarks.md`](../design/benchmarks.md).

Where what follows says a context, a translation or a translated
program, the kernel's first caller is meant: [`PLANNED.md`, *Where a
plan says a context, a translation or a translated program, the first
caller is
meant*](../../PLANNED.md#where-a-plan-says-a-context-a-translation-or-a-translated-program-the-first-caller-is-meant).

## The parts, and their names

- **A suite** is one subject, `matmul` the first. A new subject is a
  folder, and no change to the driver. The suites of whole Fortran
  programs are to be here as well: their cases stay what they are,
  and a contender is how a program is built.
- **A contender** is one program and what it is run with: its command,
  how it is built, its environment, which league it is in and what it
  supports.
- **A shim** is the small program around a contender, which takes cases
  and gives results in the forms below.
- **A case** is its parameters, `[3, 4, 5]`, a type, and the kind of its
  data with a seed.
- **A set** is a list of cases under a name, or scans that give them.
- **A preset** is how a run is taken: which sets, how many rounds, how
  long a case may take. `quick` and `full` to begin with.
- **The driver** reads a suite, builds what has changed, runs the
  contenders in turn, and writes what they gave. The command is
  `benchmark`, a verb after it: `run`, `compare` against a run that was
  kept, `report` for tables.

## The driver

- **It knows nothing of matrices**, nor of Fortrania: a case's
  parameters are numbers and words it hands on.
- **Rounds, and the order within a round drawn afresh.** Each contender
  takes each case once a round. A figure is a ratio of two contenders
  within a round, and what is reported of it is over the rounds: the
  median, the least, and how far the rounds spread.
- **Every contender on one processor, the driver off that processor's
  core, and a disturbed round set aside**: built, with what each was
  found by, [`tools/benchmarking`, *A quiet
  core*](../../tools/benchmarking/README.md#a-quiet-core).
- **A contender against itself in every run.** If that ratio is not
  near one, the run says so before it says anything else, and what the
  spread of it is sets how small a difference may be called one.
- **It reads along a scan**: built, [`tools/benchmarking`, *Reading
  along a
  scan*](../../tools/benchmarking/README.md#reading-along-a-scan).
- **It stops when the ratios have settled**, within a tolerance, or
  when the rounds or the time given are used up.
- **Everything in a suite's file may be overridden on the command
  line**: the preset, the sets, the contenders, the rounds, the time;
  and cases may be chosen by a pattern. A quick run after a change to
  the kernel is to take well under a minute.
- **It builds a contender only when its sources changed.**
- **It writes down the machine with every run**: the processor, its
  vectors, the system, the commit of each contender. Never the
  machine's name nor a user's, so that a run may be published as it is.
- **Each measurement is a record**, with the times of every repetition
  kept, in a file of the driver's own form; other forms are written
  from it where a tool wants them.

## A shim, and how the driver speaks to it

- **A shim stays running and is spoken to by lines**: the driver writes
  a case on a line and reads a line back. So contenders are taken in
  turn case by case, and none pays for being started or warmed more
  than once.
- **The shim times its own work**, and gives nanoseconds and how many
  repetitions they were of: starting a process and making the data are
  far more than a small product.
- **A shim does not judge itself.** It gives its result's bits, or a
  hash of them where they are many, and a checksum of the data it
  worked on.
- **A program that speaks no lines is timed from outside**, a run of it
  at a time, in turn as the rest: for whole programs, which run long
  enough for that to be fair.
- **A shim may be in any language.** Those of Fortran all begin from
  one source, `matmul.f90`, and a contender is a way of building it:
  with the product included from the folder `matmul`, which uses the
  language's `MATMUL`, for Fortrania's translation, for each compiler,
  and for a compiler told to hand `MATMUL` to a library; and from the
  folder `gemm`, which calls a library's routine, for each library.
- **The kernel has a shim of its own, in C#**, which calls it as a
  caller that holds a plan does; and the first caller another, which
  calls it through a context as translated code does. The lines, the timing, the generator
  and the checksums it takes from the driver, which has one of each for
  whatever is written in C#, so that a shim is its data and the thing
  it times; its tests hold them to what the Fortran shim gives. Whether
  shims in other languages want the like, a file each includes, is not
  known until there are two in one language: there are two in C# now,
  and what they share is files each compiles.
- **`matmul.f90` is not translated yet.** What it wants of the
  translator is the translator's to take, and is owed in its
  repository's
  [`TODO.md`](https://github.com/fortrania/dc-fortrania/blob/main/TODO.md).
  The translated shim is then a contender beside the kernel's own:
  what the two differ by is what the translation adds.

## Data

- **A case's data has a kind and a seed**, and a set says which
  generator makes it. A set is taken by the contenders that have its
  generator: one that has not is left out of it, and the run says so.
- **A shim makes large data itself, from the seed**: the two matrices
  of a product of 512 by 510 by 8,192 are 67 megabytes, and a set of
  such would be gigabytes kept. The generator for sets that Fortran
  takes part in is one every language works out alike without a
  number wrapping round, `lehmer`: [`tools/benchmarking`, *A
  shim*](../../tools/benchmarking/README.md#a-shim).
- **The driver makes what only it can, as files**, for small cases:
  data built to a condition number wants an exact sum to build it. For
  Fortran they are unformatted sequential files.
- **The checksum is the proof**: every contender's is compared, however
  the data came to be.
- **Kinds to begin with**: values of one size; values over many powers
  of two; and for nearness the ones the literature has, a dot product
  built to a condition number after Ogita, Rump and Oishi, a wave whose
  halves cancel, a few large values among small ones, signs in turn
  over the whole range, and what is no number at the first, the middle
  and the last place.

## Sets, to begin with

- **`quick`**: a dozen cases that reach every routine, for after every
  change.
- **`families`**: each of the three sizes either small or taken over a
  range, the seven ways that gives, as the BLIS project's tests of
  small matrices have them: 6, 8 and 4 for small, and ranges to 400,
  800 and 6,400 by how many sizes are large.
- **`ladder`**: every size from 1 to 64 and then every fourth, which is
  what finds rows and columns that fill no vector.
- **`odd`**, not built: sizes that are multiples of no vector's width,
  as codes of chemistry have them, and the shapes that found a defect
  here.
- **`sections`**: the same shapes as whole arrays, as a block of a
  taller array, with every other row of either matrix or of both, and
  with the rows backwards. Built.
- **`large`**, not built, and **`accuracy`**.
- **A scan is one line**: each size is given or follows the range.

## Nearness

- **The referee is a contender, and a contender that promises how
  near it comes is held to it**: built, for the kernel's levels, with
  every contender read in roundings beside, [`tools/benchmarking`,
  *Reading how
  near*](../../tools/benchmarking/README.md#reading-how-near) and [*A
  promise held*](../../tools/benchmarking/README.md#a-promise-held).
- **Data made to lose all a sum can**, the kind `ties`, is built for
  the ceilings of `Basic` and `Medium`, in the same section of the
  tool's document; data that follows a sum which folds part sums, for
  `High` and `Higher`, is not.
- **Still to build**: data that cancels to a condition number asked
  for, which only the driver can make and so is handed to the shims;
  cases whose truth is known by how they were built, so that a fault
  the referee shares with a contender shows; and the report against
  the condition number the data came to, as a median over a set with
  its spread.

## What is kept, and what is published

- **Runs and the runs kept to compare against stay on the machine**, in
  a folder the repository ignores.
- **What is published is chosen**: tables written by `report` from a
  run picked for it, into the design.

## In order

1. A contender built only where its sources changed.
2. The kinds of data for nearness that the driver makes, and the
   report by condition number.
3. A build of the BLIS library that has no cost of its own to every
   call, which the one at hand has: a third of a millisecond and more,
   whatever the sizes. Until then its times of small products say
   nothing of the library.
4. Tables for the design, written by `report` from a run picked for
   it. Runs are kept and compared: `compare` is built.
