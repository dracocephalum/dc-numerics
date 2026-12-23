# micro-kernel-generator

Writes the library's micro-kernels: the innermost routines of its product
of matrices, from the shapes the library lists.

| | |
|---|---|
| Category | `tools/` |
| Kind | tool |
| Solution | `Dracocephalum.Numerics.MicroKernelGenerator.slnx` |
| Projects | `src/Dracocephalum.Numerics.MicroKernelGenerator`, `test/Dracocephalum.Numerics.MicroKernelGenerator.Tests` |

## What it does

A micro-kernel keeps a tile of the product in registers, each sum a
variable of its own, and calls nothing, so that the platform's compiler
gives it every register the processor has. Written by hand, a tile of 24
sums is some 90 lines of near-alike code, and the library wants several
shapes and the leftovers of each. So they are written from a model:
`MicroKernelShape` in the library lists the tiles, and this tool writes
each tile, the three that take what it leaves, and the routines that
choose among them, as C#, into
`libraries/core/src/Dracocephalum.Numerics/Kernels/MatrixProduct.MicroKernels.g.cs`;
and, from its other lists, the micro-kernels that take a sum in an
order, into `MatrixProduct.OrderedMicroKernels.g.cs` beside it, those
that read one vector of rows under a mask among them.

Each file is kept in the tree, read and reviewed as any other, and the
library builds it as it builds the rest: nothing runs this tool as a
build runs. Its tests hold the file to what the tool writes, so that it
is never edited by hand nor left behind a change to the tool or to the
shapes.

## Run it

    dotnet build Dracocephalum.Numerics.MicroKernelGenerator.slnx --nologo -v:q
    dotnet test  Dracocephalum.Numerics.MicroKernelGenerator.slnx

After a change to `MicroKernelShape` or to the tool, from the repository
root, write the files again:

    dotnet run --project tools/micro-kernel-generator/src/Dracocephalum.Numerics.MicroKernelGenerator

## Configuration

None.

## Notes

- **The model is compiled in from the library's file**, not taken by a
  reference to the library's project, so that a generated file that does
  not compile never stops the tool from writing a new one.
- **The same model is to serve a writer of IL** one day, in the library,
  for a shape no file holds.
