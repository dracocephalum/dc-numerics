# Benchmarks

Why the kernel is timed by a tool of this repository's own, where that
tool is kept, what its sets found on their first runs, and how a
figure of a hosted machine is read. One of the parts of the design,
which [`DESIGN.md`](../../DESIGN.md) lists. What the tool does and how
it is run is its own document,
[`tools/benchmarking`](../../tools/benchmarking/README.md); what is
still to build of it is in
[`docs/planned/benchmarks.md`](../planned/benchmarks.md).

## The benchmarks are a tool of our own, which takes separate programs in turn

- **The machines measured on are not steady.** The clock of the one the
  kernel was tuned on moved by up to two times between runs, and only
  figures taken close together, in turn, held. A tool that runs one
  command's runs and then the next's brings that back.
- **No tool found takes separate programs in turn.** Those that time
  commands run each command's runs one after another and see nothing
  inside a process; those that take their runs in turn are one
  language's, in one process. Looked up, 2026-12.
- **Two defects were found by timing shapes nobody had looked at**, rows
  that fill no vector and rows that half fill one: a scan over sizes,
  kept and run again, is what finds the next.

## The benchmarks are one component of this repository, beside the kernel

- **`tools/benchmarking` is the whole of it**: the driver, named
  `Dracocephalum.Numerics.Benchmarking`, with its tests; `suites/matmul`
  with the suite's file, its sets and its shims; and the folder of
  results, which the repository ignores. It is here because the kernel
  is what it times first, and a change to the kernel is timed in the
  tree it is made in.
- **It does not replace the first caller's trials.** That repository
  keeps
  [`tools/trials`](https://github.com/fortrania/dc-fortrania/blob/main/tools/trials/README.md),
  which sets ways of writing one thing against each other inside one
  process of the platform: how a choice in a runtime or an emitter is
  decided, and no standing comparison. The benchmarks set whole
  programs against each other, whatever they are written in, and are
  where a translation is set beside other compilers' programs.

## A set is kept and run again, for what its first run found

Each on one machine, the last two on one that was not quiet.

- **The scans, read along.** The reference compiler dips where its rows
  fill its vectors; it writes a product in line while the three sizes
  multiply to no more than 30 cubed, where its bits part from strict
  arithmetic's; and the kernel was a third slower between 16 and 128 a
  side where the columns of the first matrix do not start on a line of
  the cache, which is now [`optimization.md`, *A first matrix read
  where it lies is copied onto lines of the cache, where that
  pays*](optimization.md#a-first-matrix-read-where-it-lies-is-copied-onto-lines-of-the-cache-where-that-pays).
- **The set `sections`.** The reference compiler takes six to seven
  times as long over a product of 100 or 256 a side where the rows of
  either matrix lie apart, so that the kernel takes a tenth to a
  twentieth of its time there where it takes a half to four fifths of
  whole arrays; a block of a taller array costs neither anything to
  speak of; and a matrix by one vector whose rows lie apart takes the
  kernel two and a half to three times its time of the whole.
- **The second compiler and the libraries, on sections.**
  - **Rows that lie apart cost the libraries nothing to speak of at
    100 and 256 a side**, where the compiler brings them together
    before the call: they and the kernel take a twentieth to a tenth
    of the reference compiler's time there.
  - **The second compiler's own product is the slowest of all on any
    section**, eight to ten times the reference compiler's time on a
    block of a taller array, where on whole arrays it is level.
  - **A matrix by one vector whose rows lie apart**, the kernel's weak
    case, is the libraries' worse one: two and a half to six times
    the reference compiler's time, where the kernel takes about its
    time.
- **The checksums found two faults of the harness's own**: the second
  compiler, left to round as it likes, made other data of the same
  seed, and its shim is built to round as written; and a section of
  256 rows it brings together on the stack ended the program, and goes
  to the heap.
- **Nearness**, of sums of 8 to 5,000 products of values over forty
  powers of two, in both precisions: the highest level of fused
  arithmetic gave the value correctly rounded for every element of
  every case; the levels below it and the reference compiler were some
  steps off in the mean and up to hundreds at the farthest, in the
  order of the levels where the sums are long.

## A hosted runner's figures are ratios within a job and no more

The workflow is the tool's, [`tools/benchmarking`, *On the host's
runners*](../../tools/benchmarking/README.md#on-the-hosts-runners).

- **A runner is no steady machine.** It has four cores, 16 gigabytes
  and 14 of disk; its time moves by a few parts in a hundred to a fifth
  from run to run, and one name is given machines of several makes.
  What may be called a difference there is what the contender against
  itself allows.
- **A run says the widest vector the kernel takes there**, in the line
  of the machine: the processor's 512 bits where it has them, though
  the platform on some processors takes narrower ones of itself.
- **Compilers and libraries are installed by the workflow** and never
  kept in a repository. Whether their terms allow each use is read in
  the licence that comes with each, before a figure is published.
