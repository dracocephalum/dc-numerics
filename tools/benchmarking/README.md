# benchmarking

Sets programs against each other, in turn, and says how each stands to
one of them: whatever they are written in.

| | |
|---|---|
| Category | `tools/` |
| Kind | tool |
| Solution | `Dracocephalum.Numerics.Benchmarking.slnx` |
| Projects | `src/Dracocephalum.Numerics.Benchmarking`, `test/Dracocephalum.Numerics.Benchmarking.Tests`, `suites/matmul/shims/kernel`, `suites/matmul/shims/referee`, `suites/functions/shims/managed`; and `suites/matmul/shims/fortrania`, which is in no solution |

## What it does

A **suite** is one subject, a folder under [`suites`](suites): its
`suite.json` names the **contenders**, each a small program, a **shim**,
that takes cases and gives their times; the folder `sets` holds the
**cases** as data; and a **preset** says how a run is taken. The driver
knows nothing of what a case is. It builds and starts each shim, has
every one take each case once a round, in an order drawn afresh and on
one processor, and gives each contender's time over the reference's,
round by round.

## Run it

    dotnet build Dracocephalum.Numerics.Benchmarking.slnx --nologo -v:q
    dotnet test  Dracocephalum.Numerics.Benchmarking.slnx

From this folder, in `Release`:

    dotnet run -c Release --project src/Dracocephalum.Numerics.Benchmarking -- run suites/matmul/suite.json

That takes the suite's own preset, `quick`: a dozen cases in a few
seconds. Whatever the command line does not say is the suite's file's
and the preset's, and everything may be said:

    ... run suites/matmul/suite.json --preset full
    ... run suites/matmul/suite.json --sets ladder --cases double/ --rounds 3
    ... run suites/matmul/suite.json --contenders gfortran-O0 --minimum-milliseconds 50
    ... run suites/matmul/suite.json --preset full --time-limit 300
    ... run suites/matmul/suite.json --preset accuracy
    ... run suites/matmul/suite.json --preset sections
    ... run suites/matmul/suite.json --sets ladder --reference gfortran-loops

`--help` lists the options. A run given a limit of time starts no
further case once it is used up, and what it has by then is written as
any run is; a contender that takes longer over one case than
`--case-timeout` allows, 300 seconds unless given, has failed the case.
A run is written to `results/`, which the
repository ignores: runs and the runs kept to compare against stay on
the machine. Its file is named for the suite, for what it took, the
sets where they were said and the preset where not, and for when.

**A contender takes no part in the cases its `leavesOut` names**, in the
suite's file: patterns, each a regular expression, of which a case
whose name any fits is not given to it.

    "leavesOut": [ "/single/", "/[0-9]x[0-9]x[0-9]$" ]

That is one precision, and the cubes of one figure a side. It is for
what a contender cannot take, or would take hours over. Such a case is
a dash in the run and no failure, and the run says at its start how
many cases of each set each contender is left out of.

## Holding a run against one that was kept

    dotnet run --project src/Dracocephalum.Numerics.Benchmarking -- compare results/kept.json results/now.json

A run kept is any run's file, under whatever name it is given. The two
are to be of one suite and against one reference.

- **Times are never held against times.** A machine runs twice as fast
  one hour as another, so it is each contender's time over the
  reference's, within its own run, that the two runs are compared by.
- **A change is told where the rounds of the two lie apart**, every
  round of one below every round of the other or above, **and their
  middles differ by a tenth**, or by what `--beyond` says. Less than
  that is counted and not listed.
- **Whether each contender gave the bits it gave before is said
  whatever the times**: a change that was to change no bit is held to
  it.
- **A case every contender of which moved the same way is marked.**
  What they share is the reference, whose time is under each, so it may
  be the reference that changed.

`--contenders` and `--cases` choose what is looked at, as for a run.

    matmul: the later run's times over the earlier's, each a contender's time over that of gfortran ...
      earlier: preset libraries, ...; gfortran against itself 0.97 to 1.08
      later:   preset libraries, ...; gfortran against itself 0.91 to 1.22

    contender          cases  faster  slower  the middle change  other bits
    kernel-medium         12       4       1               0.97           0
    openblas              12       1       1               0.98           0

    Faster by 0.1 and more, the two runs' rounds apart:
      kernel-medium     quick/double/7x5x300       0.27 to   0.11    0.42
      openblas          quick/double/100x17x600    0.58 to   0.38    0.65 *

      * every contender of the case moved the same way: it may be gfortran's time that changed, ...

      Every contender gave the bits it gave before, in every case.

## What it needs

The reference compiler, `gfortran`, on the path, for the contenders of
the suite `matmul` that are built of
[`matmul.f90`](suites/matmul/shims/fortran/matmul.f90). A contender
whose compiler is not there fails to build, and the run says so.

**What a suite cannot say for every machine is a name in braces**, as
`{blis}` for where a library is: its value is the suite's local file's,
`suite.local.json` beside `suite.json`, or an environment variable's
of the name. The repository ignores the local file and keeps an
example of it,
[`suite.local.example.json`](suites/matmul/suite.local.example.json).
A contender that names what a machine has not is left out of a run
there, which says so, and nobody else is stopped by it:

    blis is left out: this machine has not blis.

## The contenders of `matmul`

| Contender | What it is |
|---|---|
| `gfortran` | `matmul.f90` by the reference compiler at `-O3 -march=native`, a product and its sum kept apart: the reference |
| `gfortran-O0` | the same without optimization |
| `gfortran-loops` | the same as the textbook's loops alone, in line at every size and one element at a time: slow, and of strict arithmetic's bits throughout |
| `kernel-basic` | the library's kernel as a caller that holds a plan calls it, [`shims/kernel`](suites/matmul/shims/kernel/KernelShim.cs), at its first level: the plain loop's bits |
| `kernel-medium`, `-high`, `-higher`, `-highest` | the same at each level whose order of a sum is the kernel's own |
| `fortrania-basic` to `-highest` | a runtime that calls the kernel for a language of its own, [`shims/fortrania`](suites/matmul/shims/fortrania/FortraniaProductContender.cs): its package, with the kernel of this tree under it, called through a context as translated Fortran calls it; wants `{fortrania-registry}` |
| `ifx` | `matmul.f90` by the second compiler, as it is told to be fast with every product and sum rounded as written; wants `{ifx}` |
| `mkl-gfortran` | Intel's library by the reference compiler, for a machine that has not the second: the one library of it that chooses its parts as it is loaded, on one thread; wants `{mkl}`, how it is linked |
| `mkl`, `blis`, `openblas` | a library's routine of the product each, on one thread: the same file with the product taken from [`gemm`](suites/matmul/shims/fortran/gemm/product_double.inc); want `{ifx}`, `{blis}` and `{openblas}` |
| `exact` | the referee, [`shims/referee`](suites/matmul/shims/referee/RefereeShim.cs): each sum worked out with nothing rounded, and rounded once |

The preset `quick` takes the first two of the kernel's beside the
reference; `accuracy` and `full` take them all; `libraries` and
`libraries-sections` take the second compiler and the libraries.

Every contender built of Fortran is the one file, and the product in
it is three lines that are included: the language's `MATMUL` from the
folder [`matmul`](suites/matmul/shims/fortran/matmul/product_double.inc),
a library's routine from `gemm`, by which folder the build is given. A
library's routine is told of a block of a larger array by its leading
dimension, and of rows that lie apart not at all: those it is handed
as sections, which the compiler brings together before every call.

A clock steps by what its compiler gives it, a tenth of a microsecond
for one and a millisecond for another. The shim reads how far its own
steps and takes no batch of fewer than twenty steps, so a contender of
a coarse clock takes a tenth of a second and more over a case however
little is asked of it.

A case of `matmul` is three sizes, rows, columns and products summed,
as `3x4x5`; or six, as `3x4x5:2x-1x8`: then how far apart the rows of
the first matrix lie in the array it is a section of, and those of the
second in its own, backwards where below zero, and how many rows more
the first matrix's array has. Each shim makes the arrays and gives
`MATMUL`, or the kernel, the sections, as a program gives them. The
set `sections` has the same shapes in eight ways of lying, the whole
arrays among them: cases that stand in the same place of their lines
work on the same values, and what is of no section holds a value no
product of the data comes near, so that a contender that read it would
show in its bits.

The kernel's shim is written in C#. It plans a case once and takes its
workspace once, and what it times is the product alone, as a caller
that keeps its plan pays for it. The level is its one argument, which
the suite's file gives each contender.

**A runtime that calls the kernel is a contender beside it**, by a shim
of its own, and the preset `runtime` sets the two side by side: what
such a caller adds to the kernel's time. The shim takes the runtime as
its package and the kernel as this tree has it, so that a change to the
kernel is timed under the runtime before either is published. The
package is on its owner's registry, which a restore reads only where it
is told how: the shim is in no solution, no pipeline builds it, and its
contenders want `{fortrania-registry}`, the path of a copy of
`nuget.config` with that registry added, its packages mapped to it and
a token named by an environment variable. A repository ignores such a
file, `nuget.local.config`. What the two shims share, the data of a
product and its timing, is one file that each compiles:
[`ProductShim`](suites/matmul/shims/shared/ProductShim.cs).

## The contenders of `functions`

The functions of one number, the sine and its like: how the library's
stand to the system's own, to the original they are ported from, and to
other libraries'.

    bash suites/functions/libraries.sh <a folder to keep the sources in>
    dotnet run -c Release --project src/Dracocephalum.Numerics.Benchmarking -- run suites/functions/suite.json
    ... run suites/functions/suite.json --reference original

| Contender | What it is |
|---|---|
| `system` | the platform's own, which are the system's library's, [`shims/managed`](suites/functions/shims/managed/FunctionShim.cs): the reference. The platform has no gamma function and no error function, so those are the system's C library's, called from the platform by their addresses, as a program there has to |
| `library` | the library's, rounded correctly, as the tree has them: the same shim |
| `system-vector` | the platform's functions of a vector, two numbers at a time: written in the platform and no system's, the same bits on every machine, and not rounded correctly |
| `mathnet` | Math.NET Numerics', release 5.0.0: the gamma function, its logarithm, the error function and its complement as a program of the platform has them without this library, not rounded correctly; the same shim; it has no sine of its own and is left out of those sets. Its logarithm gives no number where gamma is below nothing, so its time for numbers below nothing is of less work than the others' and is not to be read beside theirs |
| `original` | the CORE-MATH project's, which the library's are ported from, by the C compiler for the processor it runs on, [`shims/c`](suites/functions/shims/c/functions.c); wants `{core-math}`, where a machine has its source |
| `openlibm` | OpenLibm's, release 0.8.8: the functions of FreeBSD's library made to build anywhere, within one unit in the last place; built of its sources with the options its own build gives them, which name no processor; the same shim; wants `{openlibm}`, where a machine has its source |
| `llvm-libc` | LLVM's C library's, at one commit: rounded correctly, by another way than the original's; each a header built into the shim with the wrapper [`shims/c/llvm.cpp`](suites/functions/shims/c/llvm.cpp), for the processor it runs on; wants `{llvm-libc}`, where a machine has that library's folder |
| `musl` | musl's, as the system's package of musl has them: the same shim, built whole with musl in place of the system's library; wants `{musl-gcc}`, the command the package gives for that, which Linux has |
| `arm-vector` | Arm's Optimized Routines', release 26.07: functions of two numbers at once for a processor of the Arm kind, within some three units in the last place; it has none of one number in this precision; built of its sources with the options its own build gives them; the same shim; wants `{arm-optimized-routines}`, where a machine has its source |

**The sources are fetched by
[`libraries.sh`](suites/functions/libraries.sh)**, each as it was at one
commit, from where its authors publish it, into the folder it is given,
and it writes the local file that says where they are.

- **Nothing of them is in this repository.** Each is its authors', under
  a licence that lets anyone build and run it, which the script names
  beside its commit.
- **A machine gets what it can build.** Arm's is fetched where the C
  compiler builds for a processor of the Arm kind, and `{musl-gcc}` is
  written where the command is there.
- **Each is built as its authors build it.** The original's build names
  the processor it runs on, and OpenLibm's and the package of musl do
  not: what stands between them is the library as a program gets it, the
  way of building it included.

A set is a function, and a case of it is how many numbers and the whole
numbers they lie between, as `50000x-10x10`: numbers a turn or two either
side of nothing, numbers up to a million, and numbers too large to be
brought into range the quick way. The numbers are the driver's
generator's, spread evenly, and one repetition works the function out
of each of them once and keeps each result. A one after the three, as
`50000x-100000x100000x1`, has the two count quarter turns: each number
is then the double nearest a whole multiple of pi over two, of which
the sine or the cosine is next to nothing, and which a function
rounded correctly works out its slow, exact way. A two, as
`50000x-26x-5x2`, has them count powers of two: each number is of the
size its draw falls on, of either sign in turn, so that sizes are
spread evenly where numbers spread evenly are nearly all of the
largest. A three, as `50000x-1000x1000x3`, has each number next to a
quarter turn: away from it by a size that goes from two to the minus
10th down to two to the minus 40th and round again, either side in
turn, as a search closing on one is. And quarter turns of two billion
and over, `50000x2000000000x100000000000x1`, are too large to be
brought into range the quick way. A four, as `50000x1x171x4`, has each
number the whole number its draw falls on, as a program asks the gamma
function for the product of the whole numbers below one.

A five, as `50000x1x3x5`, has it next to that whole number: away by a
size that goes from two to the minus 3rd down to two to the minus 50th
and round again, as a number next to a nought of a function is. A six,
as `50000x0x17x6`, has it next to one of the seventeen noughts the
logarithm of the gamma function has below nothing.

A contender that has no such function says so and is left out of the
set: the gamma function and its logarithm, and the error function and
its complement, are the library's, the original's, the system's,
musl's, OpenLibm's and Math.NET Numerics'.

- **The library's against the original's is the port's cost.** With
  `--reference original` each time is over the original's, and what is
  above one is what the platform's compiler leaves of a port.
- **Their bits are one.** The library's and the original's are both
  rounded correctly, so `library` has no `~` against `original`, and
  both have one against `system` wherever the system's is not.
- **A function ported is three lines**: its call in each of the two
  shims, its source on the line that builds the original, and a set of
  its name. Another library's contender takes its sources of the
  function on its own line as well.
- **A case is of many numbers, fifty thousand.** A processor learns
  the turns a function takes over a few numbers that come round again.
  Of a thousand numbers the system's own, which takes a turn for each
  stretch a number may lie in, stood to the library's, which takes
  hardly any, as 1 to 1.1 and to 1.3 on two hosted machines; of fifty
  thousand, as 1 to 0.8 and to 0.7 on machines of the same kinds. A
  program's numbers seldom come round.
- **A contender is a type, never an object, in the shim written in C#**,
  so that the call in the loop that is timed is the call a program
  makes. Called by way of a delegate, each function cost two to three
  nanoseconds more, the same for every contender, which made a quick
  function look nearer a slow one than it is.

## On the host's runners

The workflow `Benchmarks`, started by hand and by nothing else, runs a
preset on each of the host's runners it lists, each another processor:

    gh workflow run Benchmarks -f preset=libraries
    gh workflow run Benchmarks -f preset=quick -f sets=ladder -f contenders=openblas,kernel-medium,kernel-higher

    gh workflow run Benchmarks -f preset=libraries -f mkl=true
    gh workflow run Benchmarks -f suite=functions -f preset=quick -f runners='["macos-15", "windows-11-arm"]'

It runs on Linux of x64 and of Arm64 and on Windows of x64, or on the
runners `runners` lists: the suite `functions` wants no more of one
than a C compiler, and each system is another library of functions to
be the reference. For the
suite `functions` it runs `libraries.sh`, which fetches the original as
it was at the commit the ports are held against, the one
[`function-porting`](../function-porting/README.md) names, and the
other libraries' sources, and on Linux it installs the system's package
of musl. A runner has the reference compiler. On Linux the workflow installs OpenBLAS and
links it by name; asked to, `mkl=true`, it installs Intel's library as
well where the processor is x64, the contender `mkl-gfortran`, which is
a large download and so is not taken unless asked for. On Windows there
is the reference compiler and the kernel. A contender that wants what a
runner has not is left out there, as on any machine.

**Intel's library on a processor that is not Intel's** is that library
on that processor and no more: it chooses its routines by the processor
it finds, and the hosted runners of x64 are mostly AMD's. A run says
which processor it was. Each runner's report is in its
job's summary and its file an artifact of the run, which records the
processor and the system and nothing else of the machine. A shared
machine's times say little alone: read each contender against the
reference of the same run, and against how far the reference stands
from itself.

### A change against what it changes

Two runs on the host's runners are two machines: one name is given
processors of several makes, and two of one make have differed by a
half. So a change to the kernel is not read by a run before and a run
after. The workflow takes a commit to build beside the one it runs,
`base`, and the contenders `kernel-base-basic`, `-medium`, `-high` and
`-higher` are that commit's kernel, in the same run on the same machine:

    gh workflow run Benchmarks --ref my-branch -f preset=quick -f sets=cubes -f base=main -f contenders=kernel-base-medium,kernel-medium,kernel-base-higher,kernel-higher

On a machine of one's own they want the name `base` in
`suite.local.json`: a checkout of the other commit, its kernel's shim
built. Without it they are left out, as any contender that wants what a
machine has not.

## A promise held

A run of nearness, the preset `accuracy`, sets each contender's values
against the ones correctly rounded. A contender whose entry says
`givesBounds` promises how near it comes, and is held to it: its shim
answers, for a case, the most each value may be from the exact one, and
the report gives a second table, how much of that promise the farthest
value of each case used.

    case                       kernel-higher   kernel-medium
    accuracy/double/40x40x40           0.387           0.187

Past 1 a value is farther than was promised: it is marked, its case is
named beneath the table, and the run fails. The kernel's contenders
promise their level's ceiling, the longest chain of a sum times half a
unit of the type, of the sum of the sizes of an element's products:
[`docs/design/fused-arithmetic.md`](../../docs/design/fused-arithmetic.md#a-level-has-a-ceiling-the-longest-chain-of-a-sum).

The preset takes two sets. `accuracy` is data as it comes, values
across forty powers of two, on which rounding errors mostly cancel and
a level uses two fifths of its ceiling at the most. `ties` is data made
to lose all a sum can: each sum has one product of one and, after it,
products of half a unit in the last place of one, which a chain that
carries the one rounds away whole, each of them. A row tries a way of
its own to meet an order of adding. On it `Basic` and `Medium` come to
their ceilings and stay within them, so a chain longer than a level
says would show.

### Every contender in roundings

A contender that promises nothing is still read in the measure a
ceiling is counted in. The referee says, for each element, what one
rounding may cost it: half a unit of the type, of the sum of the sizes
of the element's products, worked out with nothing rounded. The report
then gives each contender's farthest value of a case in so many of
those. A sum rounded once stays within 1, a chain of n roundings
within n, and a compiler's loop or a library is set beside the
kernel's levels on one scale. It is a reading and fails nothing.

## Reading a run

    case                    gfortran, ns        gfortran-O0
    quick/double/3x3x3              57.8   6.34 [6.15-6.52]~

The reference's fastest time of the case, then each contender's time
over the reference's: the median of the rounds, and the least and the
most. `~` marks a result of other bits than the reference's, `!` data
that was not the reference's, `x` a failure. The last line is the
reference against itself, a second copy of it taken as any other
contender: a difference no larger than that says nothing.

## A quiet core

Every contender is kept to one logical processor, the third unless
`--core` says another, and the driver keeps itself off every processor
of that one's core, as the system says which those are: the other
thread of a core shares its caches. Left to the system, a shim that
had waited its turn woke on a processor that had slept: the reference
against itself came to between three quarters and twice its own time,
and kept to one processor to between 0.9 and 1.05. A neighbour busy on
the core took two to three times as long out of a copy, on the machine
measured, and little out of arithmetic alone. A run says what it did:

    Every contender on processor 2, whose core has 2 and 3; the driver kept off that core.

That is the run's own neighbour gone, and no more: whatever else the
system runs may still be put there, and on a virtual machine the host
decides what the core itself is shared with. So a round in which a
contender took half as long again as its median of the case, and more,
is set aside before the ratios are taken, and the run says how many
were:

    9 rounds of cases were set aside: a contender took 1.5 times its median of the case and more, ...

A neighbour on the core takes more from a contender that moves much
memory than from one that does not, so such a round's ratios are of
the machine and not of the contenders.

## Reading along a scan

After the table, a run that took scans says what they show:

    Along the scans: a contender's own time of a case over the mean of its times of the cases either side, ...
      ladder/double, scan 1, nx24x24
        kernel-basic: 8x24x24 0.66; 9x24x24 1.35; other bits than gfortran's from 47x24x24
        gfortran: 11x24x24 1.47; 12x24x24 0.65

- **A time that stands out.** It is the contender's own time, the
  reference's as any other, set against its times of the cases before
  and after within one round and the median taken over the rounds;
  given where it is a quarter more or a fifth less. So what stands out
  is that contender's, and not the reference's showing through a
  ratio. Over a whole run a machine's speed moves by more than this
  looks for, which is why a contender's fastest times of two cases are
  not set side by side.
- **Where the bits change.** From which case a contender's result stops
  having the reference's bits, and from which it has them again: where
  either of the two changes the order or the rounding of its sums.

## Reading how near

A set whose file says `"measure": "nearness"` is not timed. Each
contender works each case out once and gives its values, which are set
against the referee's:

    case                      kernel-highest     kernel-medium                gfortran
    accuracy/double/8x8x3000           0 0 100%        71 4.63 27%          73 4.31 31%

For each contender: how far its farthest value is from the one
correctly rounded, how far its values are in the mean, both in steps of
the case's type from one value to the next, and how many of a hundred
are the very one. A count and `!` after them is of values that are no
number or infinite where the referee's is a number, or the other way.

## A shim

A shim says `ready` and the generators it has, then answers each line
that asks a case:

    ready lehmer
    case 1 double uniform lehmer 7 5000000 3 3 4 5
    result 1 6014200 65536 1026820273.1812149003 505491099.301042205

A case is its number, its type, the kind of its data, the generator and
the seed, how many nanoseconds to keep repeating it at the least, how
many parameters, and the parameters. A result is the number, the
nanoseconds of the fastest batch of repetitions, how many repetitions
that was, a checksum of the data and one of the result. `error`, the
number and a reason says a case could not be taken, and `quit` ends the
shim. `ShimProtocol` is the definition.

Asked for `values` in place of `case`, a shim works the case out once
and answers with `values`, the number and how many, and then each value
of its result on a line of its own, as the bits of a double in sixteen
digits of base sixteen, whatever the case's type: nothing rounds them
on the way.

    values 2 double wide lehmer 7 0 3 1 1 2
    values 2 1
    C048A7B160000000

The generator `lehmer` is 48,271 times the last value modulo two to the
31st less one, started from the seed: every language works it out alike,
as no product of it leaves 64 bits. A value is that over the modulus,
less a half; the kind `wide` takes a second value for a power of two
from the minus 20th to the 20th. The first matrix is made first, a
column after another, then the second.

**A shim written in C# refers to the driver** and is its data and the
thing it times, no more: `Shim.Run` speaks the lines, `Shim.TimeFastestBatch`
times, and `LehmerGenerator` and `BitChecksum` are the generator and the
checksums. [`KernelShim`](suites/matmul/shims/kernel/KernelShim.cs) is
one. A shim in another language writes its own of each, as
[`matmul.f90`](suites/matmul/shims/fortran/matmul.f90) does, and the
checksum of its data says whether they are the same.

## Adding

- **A case or a scan**: a line of a file under a suite's `sets`. A scan
  gives a case for every value of its range; a parameter is a number,
  or `n` where it follows the range. A set whose parameters are of
  several kinds says how many stand together, `"nameGroups": [ 3 ]`,
  and a case's name then has a colon between the groups.
- **A contender**: an entry of `suite.json`, with the command that
  builds its shim and what it is run with. One built of a source that
  is there already is its flags and nothing more.
- **A suite**: a folder under `suites` with a `suite.json`.
