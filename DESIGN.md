# Design

Why the repository is shaped as it is, where a reader could not tell from
the code. What a type does is in its own comment, and how a component is
run in its `README.md`.

## The parts

The design of the library is in parts, by area, under
[`docs/design`](docs/design). A decision there is a heading that states
it, and what follows says why, what was measured and what was not taken.

| Part | Holds |
|---|---|
| [`optimization.md`](docs/design/optimization.md) | The kernel, which works over many elements at once with the textbook's bits at its first level: the routines of the product of matrices, the vectors it takes, what each size is taken by, sections whose rows lie apart, what it keeps off the stack, where it stands beside compilers and libraries, and the trade-offs taken |
| [`special-functions.md`](docs/design/special-functions.md) | The functions of one number, elementary and special: the sine and the cosine, rounded correctly from a source proven to round so; the exponential, the same on every machine where the platform's is not, and the error function, which the platform does not have, ported from a C library in long use to the bit, the routine for single precision beside the one for double, how near each is, and why none has a form over many numbers |
| [`fused-arithmetic.md`](docs/design/fused-arithmetic.md) | What the kernel does at the levels above its first: a product and its sum rounded once, the order of a sum at each level, and the ceiling each level puts on a sum's error |
| [`benchmarks.md`](docs/design/benchmarks.md) | Why the kernel is timed by a tool of the repository's own, which takes separate programs in turn; where that tool is kept; what its sets found on their first runs; and how a figure of a hosted machine is read |

## The repository is versioned as one, and a build says what kind it is

[`Version.props`](Version.props) holds one number, and every package built
beneath it takes that number: major for a change that breaks a caller,
minor for one that does not, patch for a fix, and below 1.0.0 a break
raises the minor. It is always the next release's number, and raising it
is an ordinary change.

What follows the number is written nowhere.
[`Packaging.props`](Packaging.props) derives it from the kind of build:
`0.1.0-dev` on a developer's machine and for a pull request, which goes
nowhere; `0.1.0-ci.42` from the default branch, which goes to the host's
registry beside the repository; and the number alone, or with the label
`Version.props` names, for a release, which goes to nuget.org and is the
only thing that does. The rule is
[`agentics/rules/delivery/delivery.md`](agentics/rules/delivery/delivery.md).

There is no baseline yet: nothing has been released, so nothing is
compared when a package is packed.

## A result's bits are part of what a caller is given

A level of accuracy names an order for every sum, and the library gives
that order's result to the bit on every processor: every result that is
a number or infinite, a zero's sign with it. So the bits are
promised as a method's name is: once there is a release, a change that
gives other bits for the same level and the same values is a break, and
raises the first number of the version, whatever that number is then.
Until the first release nothing is promised, and an order may still
change where a measurement shows it pays; it then changes for every
processor at once, never for one.

**One thing is left out of it: the sign of a result that is no number.**
Where a result is no number it is no number on every processor, and its
sign is the processor's. The standard of the arithmetic gives that sign
no meaning and leaves it to whoever builds a processor: the value one
makes of an operation that has no result, infinity less infinity say, has
its sign set on x64 and clear on Arm, and where an operation meets two
such values, which of them it keeps differs from one processor to the
next and from one operation to another. Nothing that compares values
sees it; a program that reads the bytes of a result, or asks for the
sign of a value that is no number, does. The tests hold such a result
to every bit but that one, and a pipeline runs them on both kinds of
processor. It is the one such outlier known.
