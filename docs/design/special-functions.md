# Special functions

The functions of one number, in two classes named by what mathematics
calls them: `ElementaryFunctions`, today the exponential, which the
platform has but not with the same result on every machine; and
`SpecialFunctions`, today the error function and its complement, which
the platform does not have. Each decision is a heading that states it.

## A function is the routine of a C library in long use, ported as it stands

The error function is ported from FreeBSD's `lib/msun/src/s_erf.c` and
`s_erff.c`, and the exponential from `e_exp.c` and `e_expf.c`. They are
Sun's routines, the ones most C libraries descend from.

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
- **How near it is**: against values worked out in quadruple precision,
  the error function is within one unit in the last place everywhere;
  its complement is within one for all but two numbers in a thousand,
  and within two in double precision and three in single for those. That
  is the routine's own error, the same in the C.
- **The notice is kept**: each ported file opens with the notice of its
  source, and `NOTICE` at the root names the files, since the terms ask
  that the notice be preserved.
- **Not taken**: a routine built on a table and a short polynomial, which
  is faster and made to run over many numbers at once: [*No function of
  one number has a form over many
  numbers*](#no-function-of-one-number-has-a-form-over-many-numbers).

## A function in single precision is the routine for single precision

`Erf(float)`, `Erfc(float)` and `Exp(float)` are ports of the library's
own routines for single precision, every step taken in it, with
polynomials fitted for it.

- **Why both**: what a program built with that library gets is one
  thing, and the nearest value is another. A caller that wants the
  nearest takes the function in double precision and converts its
  result: measured against quadruple precision over 800,000 numbers,
  that gave the correctly rounded value every time.
- **Why not the conversion alone**: a caller that is to give what a
  compiled program gives, a translation of one among them, needs the
  routine such a program calls.
- **A function with no routine of its own for single precision** in the
  library computes in double precision and converts, as the library
  does.

## A routine is a private class nested in the class a caller uses

Each ported source file is one nested class, in a file of its own named
for both: `ElementaryFunctions.ExponentialDouble.cs`. The files of one
family lie together, a routine is reached through its public class and
no other way, and each file still opens with the notice of the one
source it is ported from. The exponential's two are internal and not
private, since the special functions are built on them.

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
  The exponential and the error function are the library's own; the
  logarithm and the rest are still the platform's, whose results are
  the system's and differ from one machine to another.
