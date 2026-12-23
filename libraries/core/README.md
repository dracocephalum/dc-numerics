# core

The base library: kernels of numerical work over many elements at once,
with the order of every sum defined, its accuracy a level the caller
chooses, and its result the same on every machine.

| | |
|---|---|
| Category | `libraries/` |
| Kind | library |
| Solution | `Dracocephalum.Numerics.slnx` |
| Projects | `src/Dracocephalum.Numerics`, `test/Dracocephalum.Numerics.Tests` |

## What it does

Today it holds one type, `ArithmeticAccuracy`: the scale of levels a
kernel's arithmetic is held to, from `Basic`, the plain loop's result to
the bit, to `Highest`. The kernels that work by it, and the tool that
writes their innermost loops, are built and are being brought here from
the repository they were written in; [`TODO.md`](../../TODO.md) has what
is still to come.

## Run it

    dotnet build Dracocephalum.Numerics.slnx --nologo -v:q
    dotnet test  Dracocephalum.Numerics.slnx

## Configuration

None. It reads no setting and no environment variable: whoever calls it
says what it is to work by.

## Notes

- **It is packed as `Dracocephalum.Numerics`**, at the version in
  [`Version.props`](../../Version.props); [`DESIGN.md`](../../DESIGN.md)
  has where a package goes.
- **Every file states its own usings**, and the project turns the
  implicit ones off, so that a file compiles in a project that is not
  this one.
