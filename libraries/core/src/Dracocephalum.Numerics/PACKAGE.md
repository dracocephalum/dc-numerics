# Dracocephalum.Numerics

Kernels of numerical work over many elements at once, in vectors: the
order of every sum defined, its accuracy a level the caller chooses, and
its result the same bits on every machine.

## What it is

It works out the product of two matrices, of reals of either precision
and of integers, planned for its sizes and taken by the vectors the
processor has, of 128, 256 or 512 bits:

    var kernel = new Kernel(new KernelOptions(ArithmeticAccuracy.Higher));
    var plan = kernel.PlanMultiplyMatrices<double>(rows, columns, shared);
    Kernel.MultiplyMatrices(plan, left, rows, right, shared, product, rows, columns, shared, workspace);

- **A level of accuracy, `ArithmeticAccuracy`.** `Basic` gives the plain
  loop's result to the bit. `Medium`, `High`, `Higher` and `Highest`
  each take a sum in an order of their own, a product and its sum
  rounded once, and put a ceiling on a sum's error however long it is;
  `Highest` keeps every rounding error of a sum and rounds once. A
  kernel made with nothing said takes `Higher`.
- **What a level promises can be asked**, `GetLongestChain` of a
  product's sizes: an element's error is no more than so many half
  units in the last place, of the sum of the sizes of its products.
- **One result on every machine.** A level's order follows the level and
  the sizes and nothing of the processor, so a product has the same bits
  on x64 and Arm64, in vectors of any width. A value that is not a
  number is one everywhere, and its sign is the processor's.
- **It takes nothing of its own.** Matrices are given by address, with
  how far apart their columns lie, and their rows where those lie
  apart; columns come first, as in Fortran. A plan says how many bytes
  of workspace it wants, and the caller brings them. It reads no
  setting and no environment variable.

It also has functions of one number, in both precisions, ported to the
bit from the routines most C libraries use: in `SpecialFunctions` those
`Math` lacks, the error function and its complement, `Erf` and `Erfc`,
and the gamma function, `Gamma`, rounded correctly in both, with its
logarithm, `LogGamma`, in double precision; and in
`ElementaryFunctions` the exponential, `Exp`, with the same bits
on every machine, where `Math.Exp` is the system's own. `Sin`, `Cos` and
`SinCos` there are rounded correctly, the nearest number to the true
value, ported from the CORE-MATH project. The functions of a number in
single precision are in `SpecialFunctionsF` and `ElementaryFunctionsF`,
as the platform has `MathF` beside `Math`.

It is written in managed C# with no native code, and depends on nothing
but the base class library. Its first caller, and for now the one it is
built for, is the runtime of Fortrania,
<https://github.com/fortrania/dc-fortrania>, which takes Fortran's
`MATMUL` by it.

## What it does not do yet

The product of matrices is the one routine it has. It works on one
thread. Complex numbers are not taken, and no other operation of linear
algebra. Its entry takes addresses, so a caller needs unsafe code: an
entry over spans is not written. Until a first release a level's bits
may still change from one version to the next; after it they change
only with the first number of the version.

## Terms

Apache-2.0, the text of which is at
<https://www.apache.org/licenses/LICENSE-2.0>.

## Where to ask

Questions, faults and requests go to
<https://github.com/dracocephalum/dc-numerics/issues>.
