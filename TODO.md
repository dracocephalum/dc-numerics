# TODO

Open items for this repository that are not a ticket yet: steps
initialization could not finish, decisions deferred, manual actions still
owed. Each entry says what would close it, so it can be picked up cold. When
an item becomes real work, open a ticket and remove it from here; when it is
done, remove it. An agent that leaves something unfinished, blocked, or
undecided adds it here rather than mentioning it once in a conversation.

## Initialization

- [ ] **What is planned is still in its first caller's words in places.**
      The documents under `docs/planned` were written beside Fortrania
      and open with a note that says so. What they said that was no
      longer true of this library is reworded, and the rest is left: the
      tables of what compilers do to a translated program, and plans
      that are as much that caller's as the kernel's. Nine sections that
      speak of both stayed in that caller's repository whole. Close by: a
      reading of `docs/planned` with that caller's, which sorts each
      plan to the repository that is to build it; and the page
      `PACKAGE.md` beside the library's project file before its first
      release.
- [ ] **A run on an Arm processor does not say which.** The driver reads
      a processor's name from the system's list of them, which names
      none there, and a run says `unknown`. Close by: the name taken
      from what that list does give, the maker's and the part's numbers.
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
