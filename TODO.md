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

- [ ] **What the library's exponential costs beside the platform's is
      measured only roughly.** `ElementaryFunctions.Exp` is a port, taken
      so that a result has the same bits on every machine. Timed once in
      a loop on a noisy machine, it took about twice the platform's
      `Math.Exp` a call. Close by: the two set against each other in the
      benchmarks, on a hosted runner, and the figure in
      `docs/design/special-functions.md`.
- [ ] **A second exponential, of the newer kind, is not looked into.**
      The one ported is Sun's of 1993, which FreeBSD still has: no
      table, a division at its centre, and branches by the size of the
      argument, which is likely why it is slower. Newer routines read a
      table of powers of two, take a short polynomial with fused
      multiply-add, and divide nothing. From memory and not checked: the
      C libraries most Linux programs are built with replaced their
      exponential, logarithm and power with such routines, from a
      project of a processor's maker that publishes them under
      permissive terms; a program built there then gets those results
      and not Sun's. What is to be checked before anything is taken:
      which libraries have which routine today, read from their sources;
      the terms of the original, since a library's own copy may be under
      terms that rule a port out; and whether a result is the same on a
      processor with fused multiply-add and one without, which the
      library's promise of one result everywhere needs. If it holds, the
      library would have both, as it has two routes for single
      precision: the classic one and the newer, each named for what it
      matches. Close by: those three checked and the decision written in
      `docs/design/special-functions.md`.
- [ ] **The other elementary functions are still the platform's.** Only
      the exponential is ported. The logarithm and the trigonometric
      functions come from the system's library wherever a caller takes
      them from `Math`, and may differ in the last place between
      machines. Close by: each ported as a function of the library needs
      it, or as a caller asks for the bits.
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
      `Shouldly` and `DeepEqual`.
