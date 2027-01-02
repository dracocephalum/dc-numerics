#!/usr/bin/env bash
# Has the CORE-MATH project's functions of single precision write a
# fingerprint of what each gives of every number of single precision
# there is, for the ports to be held against on all of them.
#
#   <the tool> list single | every.sh <a folder to work in> [a function ...]
#
# Read from the standard input: the functions, one a line, by the
# original's name, as the tool's `list single` gives them. With functions
# named after the folder, only those are taken. Each writes
# <the folder>/<its name>.every.bin.
#
# The original is the one values.sh fetched into the folder, which is run
# first. A function takes a minute or two on one processor.
set -euo pipefail

here=$(cd "$(dirname "$0")" && pwd)
work=$1
shift
source=$work/core-math
[ -d "$source/src/binary32" ] || { echo "Run values.sh first: it fetches the original into $work." >&2; exit 1; }

# A line may end as Windows ends one, where the tool ran there.
# A name with a two after it is of a function that gives two results.
tr -d '\r' | while read -r name results; do
  [ -n "$name" ] || continue
  if [ $# -gt 0 ] && [[ " $* " != *" $name "* ]]; then
    continue
  fi
  folder=$source/src/binary32/$name
  # Built for the processor it runs on, as its authors build it.
  ${CC:-cc} -O3 -march=native -include "$here/scaling.h" -I "$source/src/generic/support" -I "$folder" \
    "-DFUNCTION=cr_${name}f" ${results:+-DPAIR} "$here/every.c" "$folder/${name}f.c" -lm -o "$work/every-$name"
  echo "$name, in single precision: $("$work/every-$name" "$work/$name.every.bin")"
done
