# Checked builds

Applies when adding anything to a library that is there for the
repository's own checks and for no caller: a count, a trace, a hook a
test or a tool reads; and when building a package for release.

## The rule

**What only the repository's own checks need is in a checked build
alone.** A checked build is one where the symbol `CHECKED` is defined,
and every build is checked unless it is told otherwise:
`-p:Checked=false`. A package for release is built so, and has none of
it.

- **Why it is kept out of a release.** Whatever an assembly holds,
  someone will come to use: a class that is internal today is reached
  by a tool tomorrow, and a count nobody promised becomes what a
  program reads. What is not there cannot be leaned on.
- **Every build made for development and by the pipeline is checked**,
  the packages the pipeline numbers as ci builds among them. They are
  not releases.
- **A check costs nothing that is measured.** It is put where what it
  adds is nothing beside the work done there, and it changes no result
  and no choice the code makes. A check that would move a measurement
  is not added: a measure taken of a checked build is to be the
  measure of a release.

## How it is written

- **The thing itself is under `#if CHECKED`**, the whole file of it.
- **The code that feeds it calls a method that has no body elsewhere**,
  `static partial void`, whose body is in a file of its own under
  `#if CHECKED`. Where it has none, the compiler leaves out the method
  and every call of it, so the code that calls it carries no directive
  and a release carries no trace.
- **A tool's sight of a library's internals is on the same switch**:
  `<InternalsVisibleTo Include="..." Condition="'$(Checked)' == 'true'" />`.
- **What tests it is under the directive too**, and what a tool does
  with it says, in a build that is not checked, that it needs one.

`ExactWayCount` in the library is the first: the count of how often a
function rounded correctly takes its exact way, fed by
`CountExactWay()` in the routine, read by a test and by the porting
tool's `map`.

## Both are kept building

A build that is never made stops building. After anything is added
behind the switch, and before a release, both are built and tested:

    dotnet build libraries/core/Dracocephalum.Numerics.slnx --nologo -v:q -p:Checked=false
    dotnet test --solution libraries/core/Dracocephalum.Numerics.slnx --no-build

and the same without the property, which is last, so that what is left
built is checked. The tests pass either way; the checked build has the
more of them.
