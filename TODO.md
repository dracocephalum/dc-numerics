# TODO

Open items for this repository that are not a ticket yet: steps
initialization could not finish, decisions deferred, manual actions still
owed. Each entry says what would close it, so it can be picked up cold. When
an item becomes real work, open a ticket and remove it from here; when it is
done, remove it. An agent that leaves something unfinished, blocked, or
undecided adds it here rather than mentioning it once in a conversation.

## Initialization

- [ ] **The documents of the design were brought as they stood, and read
      so.** Their sections came word for word from the repository the
      kernel was written in: they still say "the runtime" and "a
      context" for the kernel's first caller, name that repository's
      settings, and link to its documents where a section stayed there.
      Three sections that speak of both stayed behind. Close by: a
      reading of `docs/` that words each part for this library, takes
      what is the kernel's out of the sections left behind, and writes
      the page `PACKAGE.md` beside the library's project file before its
      first release.
- [ ] **A run on an Arm processor does not say which.** The driver reads
      a processor's name from the system's list of them, which names
      none there, and a run says `unknown`. Close by: the name taken
      from what that list does give, the maker's and the part's numbers.
- [ ] **The benchmarks on the host's runners are Linux alone, with one
      library.** Close by: the Windows runners, and a second library
      of linear algebra as an input that is off unless asked for, on
      the processors it is made for.
- [ ] **The benchmarks set no runtime against the compilers.** The suite
      `matmul` times the kernel as a caller that holds a plan calls it.
      A contender that calls it through a runtime of a language, as
      translated Fortran does, was in the suite where it was written and
      is to be one again, as a shim of its own that restores that
      runtime as a package and is in no solution a pipeline builds.
      Close by: that shim and its contenders, once the runtime refers to
      this library as a package.

## Decisions pending

- [ ] **Fifty-five of the library's tests fail on an Arm processor, and
      no pipeline runs them there.** They are two tests of values that
      are no number, infinite or zero, in every routine: the routine's
      result is held to the scalar backend's bytes, which differ there.
      Why is not looked into yet; the likeliest is the sign and the
      rest of a value that is no number, which a processor is free to
      choose where an operation meets two of them. Every other test
      passes there, the 41,458. Close by: saying what the promise of the same
      bits is for a value that is no number, in `DESIGN.md`, the two
      tests held to that, and the tests run on an Arm runner by a
      pipeline.
- [ ] **The registry keeps a hundred ci versions, for now.** Twenty is
      what the pipeline came with, and while the library changes several
      times a day twenty last a few days: a repository that builds
      against a ci version of it could then no longer restore.
      `KEEP_CI_VERSIONS` in `.github/workflows/ci.yml` was raised as a
      stopgap; a private package's versions count against the account's
      storage. Close by: back to twenty once the library changes less
      often, or once it has a release for others to build against.
- [ ] **Whether the `ci` package is to be seen.** `Dracocephalum.Numerics`
      is first published by the `ci` pipeline from a public repository,
      and so starts public on the host's registry; a `ci` package is
      meant to stay private. Close by: the owner saying which it is to be
      and, for private, changing it on the package's settings page on the
      host, which no command does - `agentics/rules/delivery/github.md`,
      *When a package is first published*.
- [ ] **The convenience libraries of the test stack were kept without
      being confirmed.** `AutoFixture`, `Shouldly` and `DeepEqual` are
      referenced by every test project through `Tests.props`, as shipped.
      Close by: keeping them, or removing from `Tests.props` and
      `Directory.Packages.props` any that is not wanted; the tests use
      `Shouldly`.
