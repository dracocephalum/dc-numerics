# Porting a function

Applies when porting a function of one number from the source that
rounds correctly, changing such a port, or making one faster.

## The rule

**A port gives the bits its original gives, of every number, and is held
to that on the original's own hardest cases before it is merged.** The
original is the [CORE-MATH
project](https://core-math.gitlabpages.inria.fr/), as it was at the
commit [`tools/function-porting`](../../tools/function-porting/README.md)
names. Why that source, and what is decided of a port, is in
[`docs/design/special-functions.md`](../design/special-functions.md);
which functions are left, and in what order, in
[`docs/planned/special-functions.md`](../planned/special-functions.md).

- **A function from another source is the user's to decide**, before
  any of it is read into a port.
- **A change that is to change no bit is held to it the same way**: the
  check is run again after any change to a port.

## The steps

A port is done when every step is, in one pull request for a function
or for the functions that share a source's tables.

1. **Take the tables with the tool.** `tables <the source file>` writes
   each table and each named number as C#. A number is never typed. Give
   each member the name the port calls it by and a remark that says what
   it is. What the tool says it did not take is written by hand, and is
   then what to check first where a result differs.
   - A number the source writes in the middle of a statement the tool
     does not see. Such numbers are listed as named numbers in a file
     of C kept outside the tree, and that file is given to the tool.
   - The same for a table the tool leaves out: its numbers are lifted
     from the source by a script into tables the tool takes.
2. **Write the routine as an internal class of the namespace
   `Dracocephalum.Numerics.Functions`**, in a file of its name in the
   folder `Functions`, `Functions/Trigonometric.cs`. Functions whose
   sources hold the same tables are one class.
   - A routine of single precision has an F after its name,
     `GammaFunctionF`, as the class a caller uses has,
     `SpecialFunctionsF`: a class is of one precision, and an F says
     single. A routine is named for what its function is,
     `GammaFunction`, and never by the function's own name.
   - The file opens with the notice of each source file it is ported
     from, word for word, and `NOTICE` at the root names the file.
   - The function a caller uses is a method of `ElementaryFunctions`
     or `SpecialFunctions`, or of the two with an F, that
     calls the routine with flags that tell nobody.
3. **Keep every sum and product in the order the original writes it.**
   What a low part holds is exact only in that order.
   - A step the original writes as a fused multiply-add is
     `Math.FusedMultiplyAdd`.
   - In the quick way, a product and the sum it goes into are written
     fused wherever a C compiler makes them so. The original is written
     to be right with or without that. Elsewhere a step is fused only
     where the original writes it so.
   - Arithmetic on a number held as two doubles is
     [`PairArithmetic`](../../libraries/core/src/Dracocephalum.Numerics/Functions/PairArithmetic.cs)'s,
     which a port names once, `using static`, so that a call reads as
     the original's does. A port has no method of its own by one of
     its names, which would be taken in its place and say nothing.
     A helper the original writes out in each source file goes there
     when a second port needs it, under the notice of the file it came
     from.
   - The original's whole numbers of 128 bits are the library's own
     [`UInt128`](../../libraries/core/src/Dracocephalum.Numerics/Functions/UInt128.cs),
     which the name means inside the library, and never the platform's,
     `System.UInt128`. A product of two of 64 bits is `Math.BigMul`.
   - The original also rounds towards nothing and towards either
     infinity. The platform rounds to nearest alone, so what the
     original does for the other ways is left out.
4. **Tell each flag where the original raises it**, `flags.Raise(...)`,
   and nowhere else.
5. **Give the function its row and its line.** Its row in the table of
   the library's `README.md` says rounded correctly in that precision,
   and `PortedFunction.All` of the tool has a line for it. Tests hold
   the two to each other and to the library.
6. **Write the tests of the function**, each to the bit:
   - a fingerprint of its results over 50,000 numbers, for each stretch
     of numbers the routine has a way of its own for;
   - what it gives of each number that is no ordinary case: nothing
     with either sign, the smallest and the largest numbers, the
     infinities, and a value that is no number, quiet and signaling;
   - the flags it raises, a row for each case that raises one;
   - where one call gives what two others give, that it gives the same;
   - what it gives of numbers each quick way cannot settle, some of each
     stretch, taken from the original's list of hardest cases with what
     the original gives of them; and of every number in a table the
     original keeps of those its exact way cannot settle. A quick way
     worked in two doubles settles all but one number in some tens of
     thousands, so a fingerprint of 50,000 numbers holds none: taken
     out, the test that the quick way gives up passes without these.
   - where mathematics gives the result outright, that: the gamma of a
     whole number is a product of whole numbers, worked out exactly and
     rounded once.

   Break each place a quick way gives up, and each table, in turn, and
   see a test fail.

   A fingerprint is taken from the port once the next two steps have
   found it the original's to the bit, and is what keeps it so in the
   library's own tests.
7. **Hold it against the original.** Start the workflow `Function
   check`, or run the tool's `check` on a machine with a C compiler. No
   case is to differ, on any of the machines. Then hold it over numbers
   of every kind, against the original and against LLVM's C library:
   the same workflow given `spread-blocks`, or the tool's `spread`. No
   block is to differ. A function of another family first adds the
   kinds of number its own noughts and poles ask for to `SpreadNumbers`
   and to `native/spread.c`. A function LLVM's library has none of is
   held against the original alone.
   - **Where one machine differs and the others do not, find which side
     it is before anything is changed.** A result worked out in many
     digits apart from both says which is the nearest. One system's
     scaling by a power of two rounds twice where the result is too
     small to hold in full, so every build of an original takes the
     tool's own, `native/scaling.h`: a check that reads a difference
     there would be reading the system's.
   - **A function of single precision is held on every number of
     single precision there is**, four thousand million: the tool's
     `every`, which the same workflow runs. Its line is in
     `PortedSingleFunction.All`. No list and no kind of number is then
     wanted, and none is run for it.
   - **A routine of single precision that works in double and rounds
     once has no exact way behind it**, so its double is to be the
     original's to the bit: no step is fused that the original does
     not write so. What its table of exceptions holds is tried entry
     by entry with the table taken out: an entry that changes nothing
     when rounding to nearest is there for the other ways of rounding,
     and is left out.
8. **Add it to the suite `functions`** of
   [`tools/benchmarking`](../../tools/benchmarking/README.md): its call
   in each shim, its source on the line that builds each contender that
   has it, a set of its name, and the set in each preset. Run the suite
   on the hosted machines. `library` is to have no `~` against
   `original`.
9. **Make it as fast as the next section gives**, and stop there. What
   is still between the port and the original is written down, and is
   the round of tuning's.
10. **Write it into the design**: what the routine does, how it was
    held to the original and on how many cases, how fast it is against
    the system's own and the original, and each trade-off taken, under
    the trade-offs of its section.

## Where the original is slow, and the library has a way of its own

A port is the original's, and stays so: a new version of the original
is then taken as it comes. A way that is the library's own is the last
thing tried.

**Where a routine is slow can be told before it is measured.** Its
quick way gives a result and a bound on its error, and is done where
both ends of the bound round to one double. Doubles are a step apart
that is a share of the result, so how often it is not done is the
width of the bound over that step.

- **A bound that is a share of the result** fails as often everywhere,
  about once in a thousand: what rounding correctly costs.
- **A bound that is a fixed size** fails the oftener the smaller the
  result, and every time below some size. The slow set of such a
  routine is the neighbourhood of every nought of its function: of the
  sine, every multiple of pi, nothing among them; of a logarithm, one.
- **So, of each function: read which kind its bound is, and list its
  noughts.** Then count how often the quick way gives up, over a grid
  of the size of the number against how far it is from the nearest
  nought: the exact way of a port counts itself,
  `ExactWayCount.Add()` where it begins, and the porting tool's `map`
  draws the count. It shows the ridge the two foretell, and anything
  else it shows was missed.
- **A test holds the count**, of each kind of number the function has
  a way of its own for: under one in a hundred. A change that sent a
  kind to the exact way would give the same bits and pass every other
  test.
- **Another library rounded correctly is read beside it**, where its
  licence lets it be: how it treats the same places says what is known
  to work. LLVM's C library is one, and is a contender in the suite.

A way of the library's own is kept to these:

- **It is taken only where the original is slow for numbers programs
  ask for**, measured against a system's own and on a program, and
  where the original's authors have no such way.
- **It only ever settles what it can prove**, by a bound on its error
  argued in a comment where it is worked out, step by step, and
  whatever it cannot settle goes to the original's exact way. A result
  is then the original's to the bit whatever the quick way does, so
  long as the bound holds.
- **The bound is held three ways**: the argument; the largest error
  seen against exact arithmetic, which is to be well under it; and a
  test against the function worked out with none of the library's
  arithmetic, which fails with the bound taken away.
- **It is named in the design as the library's**, with what it is to be
  laid beside when the original changes.
- **It is reached by one test on the quick way and the call made
  last**, never by a call of its own in the middle: a call there costs
  every number, since what the quick way holds has then to outlast it.

## What makes a port fast

Each was found in the compiled code of the sine and the cosine, and none
changes a bit of a result.

- **No jump on what a number decides.** A result is negative for every
  other number, and a jump on its sign is guessed wrong half the time,
  which cost more than everything else here saved. The result is
  multiplied by one or by one below nothing, read from a table by the
  sign. The same holds of any choice between two values that the number
  makes evenly.
- **Fused steps in the quick way**, as step 3 says. It took a fifth of
  the quick way's instructions away.
- **Nothing kept across a call in the quick way.** The rare work, the
  slow way and the numbers that are no ordinary case, is one method
  marked never to be written in line, called last, with what it needs
  given to it. Whatever the quick way still held after a call would be
  saved on the way in, on every call.
- **The public function holds the quick way itself**, marked to be
  written in line, so that a caller makes one call and not two.
- **The public function is compiled in full at its first call**, and so
  is each method marked never to be written in line:
  `MethodImplOptions.AggressiveOptimization`, beside the other mark
  where there is one. The platform compiles a method quickly and
  without optimization first, and in full only after thirty calls and a
  tenth of a second in which nothing new was compiled; a program that
  runs briefly, or keeps meeting new code, would run the first form for
  most of its life, at several times the cost of the system's own
  function. A caller compiled in full still has the function written
  in line. `docs/design/special-functions.md` has the figures.
- **The exact way is one method too**: its whole numbers of 128 bits
  are the library's own `UInt128`, step 3, since every operation of the
  platform's type is a call, and each of its own methods is marked to
  be written in line. An operation the library's type has none of is
  added to it, written in line, with a test against the platform's.
  Time the exact way against the original's, on numbers that take it.
- **The tables of the quick way are one table**, one after another, so
  that the code holds one address and moves an index once to reach a
  row.
- **Time follows the count of instructions.** One call's work overlaps
  the next's in a processor, so a shorter chain of steps that depend on
  each other gives little where the count stays the same. Read the
  compiled code, the platform's beside the C compiler's of the original,
  and look for what the platform's has more of.

## Measuring a port

The rule of measuring is
[`agentics/rules/coding/measuring-speed.md`](../../agentics/rules/coding/measuring-speed.md).
What a function of one number adds to it:

- **Many numbers, none of which comes round again**: 50,000 a case. A
  processor learns the jumps a function takes over a thousand numbers
  that repeat, which makes a function with many jumps look as fast as
  one with few.
- **The function called outright**, never by way of a delegate, which
  adds the same few nanoseconds to every contender and so brings a quick
  function nearer a slow one than it is.
- **The port and the original in one run on one machine.** Two runs on
  hosted machines are two processors.
- **On the hosted machines**, each another processor and another
  system's library, by the suite `functions`.
- **Every size of number, a power of two at a time**, the port, the
  original and the system's own side by side. Numbers spread evenly
  between two bounds are nearly all of the largest size. A routine
  that settles a result by a bound that is a fixed share of one cannot
  settle a small result: the original's sine of a number below a
  thousandth was worked out the exact way every time, at several
  times the cost, and nothing spread evenly showed it. Every function whose
  result goes to nothing with its number is to be looked at so. A case
  of sizes spread evenly goes into the function's set.
- **The numbers programs ask for, beside numbers spread evenly.** A
  function's noughts and the numbers next to them, where the result is
  next to nothing; nothing, one and the constants a program has; the
  very small and the very large. Numbers spread evenly never fall on
  them, and a program may ask for little else: the sine and the cosine
  of whole multiples of a quarter turn take the exact way every time,
  several times the cost of any other number. Such a case goes into
  the function's set.
- **What a program asks for is counted, not guessed.** Where a program
  is slower for a port, its calls are counted by size and by kind
  before a cause is named: two causes were named for one such program
  and mended, and neither was it.
- **Before the platform has compiled the caller in full, too.** The
  suite times a function once every method is compiled in full, which
  a short program never reaches. What such a program pays is timed
  apart: the function called from a method never written in line, in a
  run with `DOTNET_TC_CallCountingDelayMs` set to an hour, which holds
  the full compilation back, against the system's own called the same
  way.
