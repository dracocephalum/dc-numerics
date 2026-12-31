# function-porting

What a port of a function from an original that rounds correctly needs
beside the port itself: the check that holds each port against its
original, to the bit.

| | |
|---|---|
| Category | `tools/` |
| Kind | tool |
| Solution | `Dracocephalum.Numerics.FunctionPorting.slnx` |
| Projects | `src/Dracocephalum.Numerics.FunctionPorting`, `test/Dracocephalum.Numerics.FunctionPorting.Tests` |

## What it does

The library's elementary functions that are rounded correctly are ported
from the [CORE-MATH project](https://core-math.gitlabpages.inria.fr/),
whose every function comes with a list of the cases hardest to round.
A port is right when it gives, of every case in that list, the bits the
original gives. This tool holds it to that:

- **`native/values.sh`** fetches the original as it was at one commit,
  builds each function with `native/values.c`, and has it write its
  cases and what it gives of each into a file.
- **`check <folder>`** reads those files and works the library's
  function out of every case. It says how many cases there were and how
  many differ, tells the first few that do by their bits, and fails
  where any differs or nothing was held.
- **`list`** gives the functions ported, for the script to read.

`PortedFunction.All` is the list, one line a function. A test holds it
to the table of functions in the library's README: what the table says
is rounded correctly is in the list, and nothing else is.

## Run it

    dotnet build Dracocephalum.Numerics.FunctionPorting.slnx --nologo -v:q
    dotnet test  Dracocephalum.Numerics.FunctionPorting.slnx

**On hosted machines**, by hand, never by a change: the workflow
`Function check` runs it on Linux on x64 and on Arm64 and on macOS on
Arm, each another processor and another C compiler. Run it after any
change to a port, and after porting a function.

**On a machine with a C compiler, `git` and `bash`**, from the
repository's root, with a folder to work in that is outside the tree:

    tool="dotnet run --project tools/function-porting/src/Dracocephalum.Numerics.FunctionPorting -c Release --"
    $tool list | bash tools/function-porting/native/values.sh <folder>
    $tool check <folder>

A function named after the folder takes that one alone, by the
original's name: `values.sh <folder> sin`. Where the C compiler is not
`cc`, name it in `CC`. Where the machine has a clone of the original
already, name it in `CORE_MATH`: the commit's files are taken from the
clone and nothing is downloaded but a commit the clone has not got.

## Configuration

None is needed. The commit of the original is a line of
`native/values.sh`. Two variables of the environment are read by the
script where they are set: `CC`, the C compiler, and `CORE_MATH`, a
clone of the original to take the commit from.

## Notes

- **The original is fetched, never kept.** It is its authors', under the
  MIT licence, and is taken from where they publish it into the folder
  worked in. Nothing of it is in this repository but what a port holds,
  each under the notice of the file it came from. A clone named in
  `CORE_MATH` is read for the commit's files, and what it has checked
  out is left as it is.
- **One commit, named.** A port is held against the original as it was
  when the port was made. A newer commit is taken on purpose, by
  changing the line, and every port is then held against it again.
- **A function of one number is also asked of each case with the other
  sign**, which doubles the cases and holds the port's handling of the
  sign.
- **It is no test of the suite's.** The lists are millions of cases and
  need a C compiler, so the library's own tests keep a fingerprint of
  each function's results instead, and this is run by hand.
