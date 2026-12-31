# dc-numerics

> Initialized with <https://github.com/dracocephalum/dc-agentics>. The
> choices made, and the toolkit commit, are in
> [`.agentics.yaml`](.agentics.yaml); open items are in [`TODO.md`](TODO.md).

A base library of numerics for .NET: kernels for work over many elements
at once, with a chosen arithmetic accuracy and results that are the same
bits on every machine.

**Its main purpose, for now, is to serve
[Fortrania](https://github.com/fortrania/dc-fortrania)**, a translator of
Fortran to C#, whose runtime calls it for the language's product of
matrices and is its first caller. It was written there and has a
repository of its own because nothing in it is Fortran's: it knows
nothing of who calls it, and is meant to serve other callers in time.
Until then, what it gains and in what order follows what Fortrania
needs.

It also has the functions of one number, the sine, the logarithm and
their like, rounded correctly as the standard for floating-point
arithmetic recommends, where the systems' own libraries each round
their own way: the table of them, built and planned, is in
[`libraries/core/README.md`](libraries/core/README.md#the-functions-of-one-number).

## What is in here

Each category folder holds independent components, one solution each. The
**map of components lives in each category's `README.md`**; this file is the
map of categories.

| Category | What lives there | Map |
|---|---|---|
| `libraries/` | packages published for others to consume | [`libraries/README.md`](libraries/README.md) |
| `tools/` | internal tooling, never shipped | [`tools/README.md`](tools/README.md) |

## Working here

- One solution per component; **no root solution** — build the component you
  are changing.
- Build configuration is inherited from the root by every component.
- Every component has its own `README.md`: what it is, how to run it, how to
  test it.
- `agentics/` and the toolkit's shims under `.claude/skills/` are managed by
  the toolkit and replaced whole by a sync, a shim of the same name included;
  this repository's own rules would live in `docs/rules/`, and it has
  none yet.

## Conventions and rules

`AGENTS.md` is the index. The rules under `agentics/rules/` are the toolkit's
standard for how work is done here: code, tests and dependencies where the
repository has them, pull requests, and review. They are for people as much
as for agents, and a sync replaces that folder whole, so an edit there is
lost. The rules this repository adds would be under `docs/rules/`, with
their own index there; it has none yet.

## Licence

Apache License 2.0 — see [`LICENSE`](LICENSE) and [`NOTICE`](NOTICE).
Copyright 2026 Chris Har.
