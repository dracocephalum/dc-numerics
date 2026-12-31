# Planned

What belongs to the library and nobody is working on: it waits its turn,
or is deferred until something calls for it. What is owed now is in
[`TODO.md`](TODO.md), and what is built, with its reasoning, in
[`DESIGN.md`](DESIGN.md). It is in parts, by area, under
[`docs/planned`](docs/planned).

| Part | Holds |
|---|---|
| [`optimization.md`](docs/planned/optimization.md) | What was measured of the kernel beside the reference compiler's library and two libraries of linear algebra, what is open of its levels, its backends and a device beside the processor, and the measurements still to make |
| [`planner.md`](docs/planned/planner.md) | What chooses how a routine of the kernel is worked out on a machine: what a plan is made from, what a kernel and a plan promise, how it is tested, and the file of a plan |
| [`unexplained.md`](docs/planned/unexplained.md) | What was measured of the kernel and not understood: what was seen, what was ruled out, the best guess, and what would settle it |
| [`special-functions.md`](docs/planned/special-functions.md) | Which functions of one number are still to be the library's own: every elementary and special function rounded correctly from one source, in what order, and what is still to build for it |
| [`benchmarks.md`](docs/planned/benchmarks.md) | What is still to build of the tool that times the kernel, and later whole programs, and checks them against others: of its driver, its shims, its data and its sets, and in which order |

## Where a plan says a context, a translation or a translated program, the first caller is meant

The kernel was written beside its first caller, the runtime of
[Fortrania](https://github.com/fortrania/dc-fortrania), a translator of
Fortran, and the parts above were planned there. Where one says a
context, a translation or a translated program, that caller is meant; a
setting named for Fortrania is that caller's own, which the kernel does
not read.
