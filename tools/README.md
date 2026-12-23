# tools

What builds, tests or measures the rest. Nothing here is published, so a
component here may refer to one under `libraries/` as a project, and
measures or checks it as it is in the tree.

| Component | Purpose | Status |
|---|---|---|
| [`benchmarking`](benchmarking/README.md) | sets programs against each other in turn, whatever they are written in, and says how each stands to one of them: the kernel against compilers and libraries | active |
| [`micro-kernel-generator`](micro-kernel-generator/README.md) | writes the library's micro-kernels, the innermost routines of its product of matrices, from the shapes the library lists | active |

Each component has its own solution and `README.md`. To add one, follow
`agentics/rules/coding/csharp/csharp-new-project.md` (or `/new` in Claude Code)
— it appends the row here.
