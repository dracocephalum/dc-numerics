# TODO

Open items for this repository that are not a ticket yet: steps
initialization could not finish, decisions deferred, manual actions still
owed. Each entry says what would close it, so it can be picked up cold. When
an item becomes real work, open a ticket and remove it from here; when it is
done, remove it. An agent that leaves something unfinished, blocked, or
undecided adds it here rather than mentioning it once in a conversation.

## Initialization

- [ ] **The kernels are here, and not all that stands around them.** The
      benchmarks and the documents of the design are still in the
      repository the kernels were written in. Until they are brought,
      comments in the code name documents under `docs/` that are not
      here. Close by: the changes that bring the benchmarks and the
      documents, and
      the page `PACKAGE.md` beside the library's project file before its
      first release.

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
