# tools

What builds, tests or measures the rest. Nothing here is published, so a
component here may refer to one under `libraries/` as a project, and
measures or checks it as it is in the tree.

| Component | Purpose | Status |
|---|---|---|
| [`benchmarking`](benchmarking/README.md) | sets programs against each other in turn, whatever they are written in, and says how each stands to one of them: the kernel against compilers and libraries, and the functions of one number against the system's own and their original | active |
| [`function-porting`](function-porting/README.md) | what a port of a function from an original that rounds correctly needs beside the port: the source's tables written as C#, and the check that holds each port against its original, to the bit, on the original's own hardest cases | active |
| [`micro-kernel-generator`](micro-kernel-generator/README.md) | writes the library's micro-kernels, the innermost routines of its product of matrices, from the shapes the library lists | active |

Each component has its own solution and `README.md`. To add one, follow
`agentics/rules/coding/csharp/csharp-new-project.md` (or `/new` in Claude Code)
— it appends the row here.
