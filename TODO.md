# TODO

Open items for this repository that are not a ticket yet: steps
initialization could not finish, decisions deferred, manual actions still
owed. Each entry says what would close it, so it can be picked up cold. When
an item becomes real work, open a ticket and remove it from here; when it is
done, remove it. An agent that leaves something unfinished, blocked, or
undecided adds it here rather than mentioning it once in a conversation.

## Initialization

- [ ] **On a Windows runner the benchmarks have no library to set the
      kernel against, and none of Arm.** There the reference compiler is
      the runner's own and nothing installs a library of linear algebra;
      and Windows of Arm64 is not run at all, where no build of the
      reference compiler was looked for. Close by: a library linked on
      Windows, and the Arm runner tried.
- [ ] **One shim of the benchmarks names a ci version of a runtime.**
      `Fortrania.Runtime` has no release yet, so `Directory.Packages.props`
      names a `-ci.` version of it, for
      `tools/benchmarking/suites/matmul/shims/fortrania` alone. Its
      owner's registry keeps the newest hundred, so the version is raised
      before it is removed; and it is raised when that runtime is built
      against a kernel whose callers this library has since broken. No
      pipeline restores it, and no test holds the shim: it was held by
      hand to the kernel's shim, the same checksums at two levels, whole
      arrays and sections. Close by: that runtime's first release, which
      the reference then names.

## Decisions pending

- [ ] **The special functions call the platform's exponential, which is
      not the same on every machine.** The tails of `Erf` and `Erfc`,
      from 1.25 on, call `Math.Exp` and `MathF.Exp`, which the platform
      takes from the system's own library; a result there may differ in
      its last place between machines, where everything else in the
      library has the same bits everywhere. Its tests allow one step
      there. The choice to make: an exponential of the library's own,
      ported from the same C library as the functions that call it, so
      that they are the same on every machine and match that library to
      the bit; or the platform's kept, and the difference recorded as it
      is. What would settle it: a result seen to differ between two
      machines, or a caller that needs the bits; and what a ported one
      costs in speed beside the platform's, measured. One of the
      library's own would not be a special function: it would be in a
      class `ElementaryFunctions`, the term for the exponential, the
      logarithm and the trigonometric functions, beside
      `SpecialFunctions`. Close by: the decision, written in
      `docs/design/special-functions.md`.
- [ ] **No function of one number has a form over many yet.** `Erf` of
      a whole array is a loop over the function of one. A form over
      many belongs with the kernels, under the same name, taking spans
      as the product of matrices does. What it has to hold: at the first
      level of accuracy, the bits of the function of one number, element
      by element; above it, a faster routine made for vectors may be
      taken, with its error stated. What would settle it: a program seen
      to spend its time there. Close by: the first such form, or a line
      in the design that none is wanted.
- [ ] **The registry keeps a hundred ci versions, for now.** Twenty is
      what the pipeline came with, and while the library changes several
      times a day twenty last a few days: a repository that builds
      against a ci version of it could then no longer restore.
      `KEEP_CI_VERSIONS` in `.github/workflows/ci.yml` was raised as a
      stopgap; a private package's versions count against the account's
      storage. Close by: back to twenty once the library changes less
      often, or once it has a release for others to build against.
- [ ] **The convenience libraries of the test stack were kept without
      being confirmed.** `AutoFixture`, `Shouldly` and `DeepEqual` are
      referenced by every test project through `Tests.props`, as shipped.
      Close by: keeping them, or removing from `Tests.props` and
      `Directory.Packages.props` any that is not wanted; the tests use
      `Shouldly`.
