# dc-numerics

> Initialized with <https://github.com/dracocephalum/dc-agentics>. The
> choices made, and the toolkit commit, are in
> [`.agentics.yaml`](.agentics.yaml); open items are in [`TODO.md`](TODO.md).

A base library of numerics for .NET: kernels for work over many elements
at once, with a chosen arithmetic accuracy and results that are the same
bits on every machine.

**Its main purpose, for now, is to serve
[Fortrania](https://github.com/fortrania/dc-fortrania)**, a translator of
Fortran to C#, whose runtime calls it for the language's product of
matrices and is its first caller. It was written there and has a
repository of its own because nothing in it is Fortran's: it knows
nothing of who calls it, and is meant to serve other callers in time.
Until then, what it gains and in what order follows what Fortrania
needs.

It also has the functions of one number, the sine, the logarithm and
their like, rounded correctly as the standard for floating-point
arithmetic recommends, where the systems' own libraries each round
their own way: the table of them, built and planned, is in
[`libraries/core/README.md`](libraries/core/README.md#the-functions-of-one-number).

## The functions of one number, and how far they are

Each function is to be rounded correctly in double and in single
precision: the number the type holds that is nearest the true value,
for every number, and so the same on every machine. How many of each
family are:

| Family | Functions | Double, rounded correctly | Single, rounded correctly |
|---|---|---|---|
| Trigonometric | 7 | 3 of 7 | 4 of 7 |
| Inverse trigonometric | 8 | 0 of 8 | 0 of 8 |
| Hyperbolic | 6 | 0 of 6 | 0 of 6 |
| Exponential and logarithm | 12 | 0 of 12 | 2 of 12 |
| Powers and roots | 5 | 0 of 4 | 0 of 5 |
| Special | 5 | 5 of 5 | 5 of 5 |
| **All** | **43** | **8 of 42** | **11 of 43** |

A function the source has none of in a precision is left out of that
precision's count. Which function is which, and how each is named, is
the table of
[`libraries/core/README.md`](libraries/core/README.md#the-functions-of-one-number),
which this one is counted from: a test holds the two to each other.
The order of what is left is in
[`docs/planned/special-functions.md`](docs/planned/special-functions.md).

## What the kernel does, and how it stands

**One routine of the kernel is built, the product of two matrices, and
it stands among compilers and tuned libraries.** The kernel is what
works over many elements at once. What was done to it:

- **Five levels of how carefully arithmetic is taken, chosen as a
  program runs**: `Basic`, the plain loop's result to the bit, in
  vectors all the same, since many results are worked on at once and
  never the terms of one; and `Medium`, `High`, `Higher` and `Highest`,
  each an order in which a sum is taken, from parts added in turn to
  every rounding error kept. `Higher` where nobody says.
- **Each level has a ceiling on a sum's error, whatever the values and
  however long the sum**: 135 roundings for `Medium`, 28 for `High`,
  19 for `Higher` and one for `Highest`, where the textbook's order
  has as many as the sum has products. [The table by
  length](docs/design/fused-arithmetic.md#a-level-has-a-ceiling-the-longest-chain-of-a-sum)
  is what a level may be chosen by.
- **Single precision at the highest level is summed in double**,
  which came nearer than keeping the errors in single, and sooner.
- **One result on every machine tried**, whatever is chosen:
  processors of Intel, AMD, Arm and Apple, three operating systems,
  both byte orders, one of them emulated, and vectors of any width or
  none.
- **A large product is packed and taken by micro-kernels**, which a
  tool writes for vectors of 512, 256 and 128 bits; a smaller one is
  blocked for the caches and read where it lies.
- **A small product is plain loops with eight sums under way**, its
  last rows under a mask, and the smallest go one element at a time by
  a plan the caller keeps.
- **A thin product has loops of its own**: a matrix by a vector in
  eight lanes, a vector by a matrix, a column by a row.
- **Vectors of 512 bits where the processor has them**, which a
  caller may cap.
- **No memory taken behind the caller's back**: the workspace is the
  caller's, and the product is worked out in the array it is stored
  to.

On one machine and one thread, fused arithmetic at `Medium` is between
the time of oneMKL, BLIS and OpenBLAS and 1.4 times it on most shapes,
and nearer the exact result than they from 256 products summed; strict
arithmetic costs about the reference compiler's time on a large
product, and less on smaller ones. It is behind on some shapes.
[`docs/design/optimization.md`, *Where the kernel stands beside
compilers and
libraries*](docs/design/optimization.md#where-the-kernel-stands-beside-compilers-and-libraries),
has every figure, each contender's version, and where.

What is built and why is in
[`docs/design/optimization.md`](docs/design/optimization.md) and
[`docs/design/fused-arithmetic.md`](docs/design/fused-arithmetic.md);
which patterns of work over many elements are the kernel's to take,
and what is to follow, in
[`docs/planned/optimization.md`](docs/planned/optimization.md).

## What is in here

Each category folder holds independent components, one solution each. The
**map of components lives in each category's `README.md`**; this file is the
map of categories.

| Category | What lives there | Map |
|---|---|---|
| `libraries/` | packages published for others to consume | [`libraries/README.md`](libraries/README.md) |
| `tools/` | internal tooling, never shipped | [`tools/README.md`](tools/README.md) |

## Working here

- One solution per component; **no root solution** — build the component you
  are changing.
- Build configuration is inherited from the root by every component.
- Every component has its own `README.md`: what it is, how to run it, how to
  test it.
- `agentics/` and the toolkit's shims under `.claude/skills/` are managed by
  the toolkit and replaced whole by a sync, a shim of the same name included;
  this repository's own rules would live in `docs/rules/`, and it has
  none yet.

## Conventions and rules

`AGENTS.md` is the index. The rules under `agentics/rules/` are the toolkit's
standard for how work is done here: code, tests and dependencies where the
repository has them, pull requests, and review. They are for people as much
as for agents, and a sync replaces that folder whole, so an edit there is
lost. The rules this repository adds would be under `docs/rules/`, with
their own index there; it has none yet.

## Licence

Apache License 2.0 — see [`LICENSE`](LICENSE) and [`NOTICE`](NOTICE).
Copyright 2026 Chris Har.
