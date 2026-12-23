# TODO

Open items for this repository that are not a ticket yet: steps
initialization could not finish, decisions deferred, manual actions still
owed. Each entry says what would close it, so it can be picked up cold. When
an item becomes real work, open a ticket and remove it from here; when it is
done, remove it. An agent that leaves something unfinished, blocked, or
undecided adds it here rather than mentioning it once in a conversation.

## Initialization

- [ ] **The repository has no pipeline.** It is versioned, and nothing
      builds it but its developers. Close by: the pull request that adds
      the `dev` and `ci` workflows,
      `agentics/rules/delivery/delivery.md`, *Adopting it*, step 2, which
      sets `delivery.pipeline` in `.agentics.yaml`.
- [ ] **The library holds one type of those it is to hold.** The kernels,
      their tests, the tool that writes the micro-kernels and the
      benchmarks are built, in the repository they were written in, and
      are to be brought here with the documents of their design. Close
      by: the changes that bring them, each with its tests, and the page
      `PACKAGE.md` beside the library's project file before its first
      release.
- [ ] **Secret scanning with push protection is not switched on.** The host
      gives it to a public repository for nothing, and switching it on is
      the owner's to do. Close by: switching on secret scanning and push
      protection in the repository's security settings on the host -
      `agentics/rules/source-control/github.md`, *And once it is public*.

## Decisions pending

- [ ] **The convenience libraries of the test stack were kept without
      being confirmed.** `AutoFixture`, `Shouldly` and `DeepEqual` are
      referenced by every test project through `Tests.props`, as shipped.
      Close by: keeping them, or removing from `Tests.props` and
      `Directory.Packages.props` any that is not wanted; the tests use
      `Shouldly`.
