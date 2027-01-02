# core

The base library: kernels of numerical work over many elements at once,
in vectors, with the order of every sum defined, its accuracy a level the
caller chooses, and its result the same on every machine.

| | |
|---|---|
| Category | `libraries/` |
| Kind | library |
| Solution | `Dracocephalum.Numerics.slnx` |
| Projects | `src/Dracocephalum.Numerics`, `test/Dracocephalum.Numerics.Tests` |

## What it does

It works out the product of two matrices, of reals of either precision and
of integers, where they lie or in sections whose rows lie apart: planned
for its sizes, taken by the vectors the processor has, and held to a level
of accuracy the caller names. It knows nothing of who calls it, and reads
no setting and no environment variable: the caller says what it is to
work by. Its first caller, and for now the one it is built for, is the
runtime of [Fortrania](https://github.com/fortrania/dc-fortrania), which
takes Fortran's `MATMUL` by it.

It also has functions of one number, the same bits on every machine:
[*The functions of one number*](#the-functions-of-one-number) lists
them, with which are rounded correctly and which are still to come.

## The functions of one number

The standard for floating-point arithmetic, IEEE 754, requires of a sum,
a product, a quotient and a square root the true result rounded once.
Since 2008 it recommends the same of a list of further functions, the
sine and the logarithm among them (clause 9.2 of its edition of 2019):
where a function of the list is offered, its result is to be the true
value correctly rounded. It leaves offering them to each implementation,
and the libraries of the common systems round theirs to within about a
unit in the last place, each its own way, so that results differ from
one system to another.

**Here a function is rounded correctly, or is to be.** One that is gives
the number its type can hold that is nearest the true value: one answer
on every machine, and the best there is. They are ported from the
[CORE-MATH project](https://core-math.gitlabpages.inria.fr/), whose
routines are proven to round so, and held against its own lists of the
numbers hardest to round.

- **Rounded correctly:** built, and the nearest number for every number
  there is.
- **Within one unit:** built from an older source, the same bits on
  every machine and within one unit in the last place; to be replaced
  by one rounded correctly.
- **Planned:** not built. Its name here may change.
- **None:** the source has none in that precision.

The functions of a number in double precision are in
`ElementaryFunctions`, and the special ones in `SpecialFunctions`.
Those of a number in single precision are in `ElementaryFunctionsF` and
`SpecialFunctionsF`, under the same names: a class is of one precision,
as the platform's `Math` and `MathF` are, so that a whole number given
as such is never taken for a number of single precision.

### Trigonometric

| Function | Name | Double | Single | IEEE 754-2019 |
|---|---|---|---|---|
| Sine | `Sin` | rounded correctly | rounded correctly | `sin` |
| Cosine | `Cos` | rounded correctly | rounded correctly | `cos` |
| Sine and cosine at once | `SinCos` | rounded correctly | rounded correctly | not listed; each of the two is |
| Tangent | `Tan` | planned | rounded correctly | `tan` |
| Sine of pi times a number | `SinPi` | planned | planned | `sinPi` |
| Cosine of pi times a number | `CosPi` | planned | planned | `cosPi` |
| Tangent of pi times a number | `TanPi` | planned | planned | `tanPi` |

### Inverse trigonometric

| Function | Name | Double | Single | IEEE 754-2019 |
|---|---|---|---|---|
| Inverse sine | `Asin` | planned | planned | `asin` |
| Inverse cosine | `Acos` | planned | planned | `acos` |
| Inverse tangent | `Atan` | planned | planned | `atan` |
| Inverse tangent of a quotient | `Atan2` | planned | planned | `atan2` |
| Inverse sine over pi | `AsinPi` | planned | planned | `asinPi` |
| Inverse cosine over pi | `AcosPi` | planned | planned | `acosPi` |
| Inverse tangent over pi | `AtanPi` | planned | planned | `atanPi` |
| Inverse tangent of a quotient over pi | `Atan2Pi` | planned | planned | `atan2Pi` |

### Hyperbolic

| Function | Name | Double | Single | IEEE 754-2019 |
|---|---|---|---|---|
| Hyperbolic sine | `Sinh` | planned | planned | `sinh` |
| Hyperbolic cosine | `Cosh` | planned | planned | `cosh` |
| Hyperbolic tangent | `Tanh` | planned | planned | `tanh` |
| Inverse hyperbolic sine | `Asinh` | planned | planned | `asinh` |
| Inverse hyperbolic cosine | `Acosh` | planned | planned | `acosh` |
| Inverse hyperbolic tangent | `Atanh` | planned | planned | `atanh` |

### Exponential and logarithm

| Function | Name | Double | Single | IEEE 754-2019 |
|---|---|---|---|---|
| e to a number | `Exp` | within one unit | rounded correctly | `exp` |
| Two to a number | `Exp2` | planned | planned | `exp2` |
| Ten to a number | `Exp10` | planned | planned | `exp10` |
| e to a number, less one | `ExpM1` | planned | planned | `expm1` |
| Two to a number, less one | `Exp2M1` | planned | planned | `exp2m1` |
| Ten to a number, less one | `Exp10M1` | planned | planned | `exp10m1` |
| Natural logarithm | `Log` | planned | rounded correctly | `log` |
| Logarithm to base two | `Log2` | planned | planned | `log2` |
| Logarithm to base ten | `Log10` | planned | planned | `log10` |
| Natural logarithm of one and a number | `LogP1` | planned | planned | `logp1` |
| Logarithm to base two of one and a number | `Log2P1` | planned | planned | `log2p1` |
| Logarithm to base ten of one and a number | `Log10P1` | planned | planned | `log10p1` |

### Powers and roots

| Function | Name | Double | Single | IEEE 754-2019 |
|---|---|---|---|---|
| A number to a power | `Pow` | planned | planned | `pow` |
| Cube root | `Cbrt` | planned | planned | not listed |
| Root of a sum of two squares | `Hypot` | planned | planned | `hypot` |
| One over a square root | `ReciprocalSqrt` | planned | planned | `rSqrt` |
| One and a number, to a power | `Compound` | none | planned | `compound` |

### Special

| Function | Name | Double | Single | IEEE 754-2019 |
|---|---|---|---|---|
| Error function | `Erf` | rounded correctly | rounded correctly | not listed |
| Complement of the error function | `Erfc` | rounded correctly | rounded correctly | not listed |
| Gamma function | `Gamma` | rounded correctly | rounded correctly | not listed |
| Logarithm of the gamma function | `LogGamma` | rounded correctly | rounded correctly | not listed |
| The same, with the sign of gamma | `LogGammaWithSign` | rounded correctly | rounded correctly | not listed |

Three functions of the standard's list are not planned: a number to a
whole power and a root of a whole degree, `pown` and `rootn`, and the
power defined by way of the logarithm, `powr`. A caller that has a whole
exponent multiplies.

## Use it

    var kernel = new Kernel(new KernelOptions(ArithmeticAccuracy.Higher));
    var plan = kernel.PlanMultiplyMatrices<double>(rows, columns, shared);
    Kernel.MultiplyMatrices(plan, left, rows, right, shared, product, rows, columns, shared, workspace);

- **`Kernel`** is the one way in, made of its **`KernelOptions`**: the
  level, and the most bits a vector may have. Made with nothing said it
  takes `Higher` and every width the processor has.
- **`ArithmeticAccuracy`** is the level. `Basic` is the plain loop's
  result to the bit; `Medium`, `High`, `Higher` and `Highest` each take a
  sum in an order of their own, a product and its sum rounded once, and
  put a ceiling on a sum's error whatever its length.
- **A kernel says what its level promises**, `GetLongestChain` of a
  product's sizes: an element's error is no more than so many half
  units in the last place of the type, of the sum of the sizes of its
  products, whatever the values and on every processor.
- **A plan says how many bytes of workspace it wants**, and the caller
  brings them: the kernel takes no memory of its own.
- **Matrices are given by address**, with how far apart their columns
  lie, and their rows where those lie apart. Columns come first, as in
  Fortran: an element's neighbour in memory is the next of its column.

## Run it

    dotnet build Dracocephalum.Numerics.slnx --nologo -v:q
    dotnet test  Dracocephalum.Numerics.slnx

The tests are some forty thousand and take several minutes: nearly all
of them hold each routine, in each kind of vector, to the bits of the
plain definition of its order.

## Configuration

None. It reads nothing of the process.

## Notes

- **It is packed as `Dracocephalum.Numerics`**, at the version in
  [`Version.props`](../../Version.props); [`DESIGN.md`](../../DESIGN.md)
  has where a package goes.
- **Every file states its own usings**, and the project turns the
  implicit ones off, so that a file compiles in a project that is not
  this one.
- **Two files are written by a tool and never by hand**: the
  micro-kernels, `MatrixProduct.MicroKernels.g.cs` and
  `MatrixProduct.OrderedMicroKernels.g.cs`, under `Kernels/`, by
  [`tools/micro-kernel-generator`](../../tools/micro-kernel-generator/README.md).
- **The documents of the design** that the code's comments name are
  under [`docs/design`](../../docs/design), and what is planned under
  [`docs/planned`](../../docs/planned).
- **The package's own page** is
  [`PACKAGE.md`](src/Dracocephalum.Numerics/PACKAGE.md), for someone who
  has the package and not this repository.
