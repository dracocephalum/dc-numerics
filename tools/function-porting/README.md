# function-porting

What a port of a function from an original that rounds correctly needs
beside the port itself: the tables of the original's source written as
C#, and the check that holds each port against its original, to the
bit.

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
A port begins with the source's tables, hundreds of numbers that are
not to be typed:

- **`tables <file>`** reads a C source and writes each table and each
  named number it declares as a member of a C# class: a span of doubles
  or of whole numbers, a number of 128 bits as two of 64 with the lower
  first. A double is read from the hexadecimal the source writes it in,
  written as the shortest decimal that reads back to it, and read back
  to see that it does. Each member says the source's name and line.
  What the tool does not take, a number the source works out, it says
  in a remark where the member would be, and that is the porter's to
  write. A table of a type of several parts, and a number written in
  the middle of a statement, it passes over without a word:
  [`docs/rules/porting-a-function.md`](../../docs/rules/porting-a-function.md)
  says how those are taken.

A port is right when it gives, of every case in that list, the bits the
original gives. The tool holds it to that:

- **`native/values.sh`** fetches the original as it was at one commit,
  builds each function with `native/values.c`, and has it write its
  cases and what it gives of each into a file.
- **`check <folder>`** reads those files and works the library's
  function out of every case. It says how many cases there were and how
  many differ, tells the first few that do by their bits, and fails
  where any differs or nothing was held.
- **`list`** gives the functions ported, for the script to read.

The lists are the hardest cases and not many kinds of number. A port is
also held over numbers of every kind, hundreds of millions of them,
against two libraries that round correctly, the original and LLVM's C
library, which is written another way: where the three agree on every
number, none of them has one wrong that the others have right.

- **`native/spread.sh`** has each of the two write a fingerprint of
  what its function gives of each block of 65,536 numbers, with
  `native/spread.c`. The numbers are made there and here the same way,
  of whole numbers alone, so they do not pass between the two: numbers
  of any size, numbers spread evenly, small ones, numbers next to a
  multiple of a quarter turn and the doubles nearest whole ones, the
  same of numbers too large to be brought into range in doubles, and,
  for the gamma function, numbers spread over where it is neither past
  the largest number nor nothing, and numbers next to a whole one
  there; and, for its logarithm, numbers next to one and to two and
  next to its noughts below nothing, where it is nothing. LLVM's library is fetched as it was at one commit, its C
  library's folder alone, and is kept nowhere else. A function it has
  none of is held against the original alone.
- **`native/every.sh`** and **`every <folder>`** hold a port of single
  precision on every number of single precision there is, four
  thousand million of them: the original writes a fingerprint of each
  block of 65,536 numbers whose bits follow on, with
  `native/every.c`, and the tool works the library's function out of
  the same blocks and says how many differ. `list single` gives the
  functions, `PortedSingleFunction.All`. A function takes a minute or
  two a side.
- **`map`** draws how often the sine and the cosine take their slow,
  exact way, by the size of a number and how far it is from the nearest
  multiple of pi over two: the library counts each time it does,
  `ExactWayCount`. A routine whose quick way cannot settle a kind of
  number shows as a ridge there; where every quick way does its part
  the drawing is flat, at a few in a thousand. Run it after any change
  to a quick way. The count is in a checked build alone, which every
  build is unless told `-p:Checked=false`:
  [`docs/rules/checked-builds.md`](../../docs/rules/checked-builds.md).
- **`spread <folder>`** works the library's function out of the same
  blocks, side by side, and says how many blocks differ from each of
  the two, and which kind and block the first few are.

`PortedFunction.All` is the list, one line a function. A test holds it
to the table of functions in the library's README: what the table says
is rounded correctly is in the list, and nothing else is.

## Run it

    dotnet build Dracocephalum.Numerics.FunctionPorting.slnx --nologo -v:q
    dotnet test  Dracocephalum.Numerics.FunctionPorting.slnx

**On hosted machines**, by hand, never by a change: the workflow
`Function check` runs it on Linux on x64 and on Arm64 and on macOS on
Arm, each another processor and another C compiler. Run it after any
change to a port, and after porting a function. Given `spread-blocks`,
it holds each port over that many blocks of each kind of number as
well: 700 is some 320 million numbers a function, and a few minutes.

**On a machine with a C compiler, `git` and `bash`**, from the
repository's root, with a folder to work in that is outside the tree:

    tool="dotnet run --project tools/function-porting/src/Dracocephalum.Numerics.FunctionPorting -c Release --"
    $tool list | bash tools/function-porting/native/values.sh <folder>
    $tool check <folder>
    $tool list | bash tools/function-porting/native/spread.sh <folder> <blocks>
    $tool spread <folder>
    $tool list single | bash tools/function-porting/native/every.sh <folder>
    $tool every <folder>

To write a source's tables, with a file of the original's on the
machine:

    $tool tables <the original>/src/binary64/sin/sin.c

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

- **A value that is no number is held as one value**, whatever its
  bits, in the hardest cases and in a fingerprint. Where the original
  divides nothing by nothing, the processor sets the value's sign: set
  on x64, clear on Arm. The library gives one value on both.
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
- **A written table is a draft of the port's.** Its names are the
  source's, with a first letter made a capital, and the porter gives
  each the name the port calls it by and the remark that says what it
  is. The numbers are what is not to be touched.
- **It is no test of the suite's.** The lists are millions of cases and
  need a C compiler, so the library's own tests keep a fingerprint of
  each function's results instead, and this is run by hand.
