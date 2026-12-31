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

It also has functions of one number, in both precisions: in
`SpecialFunctions` those the platform's `Math` lacks, the error function
and its complement; and in `ElementaryFunctions` the sine and the
cosine, rounded correctly, and the exponential, each with the same bits
on every machine.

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
