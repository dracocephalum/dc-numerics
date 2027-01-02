#!/usr/bin/env bash
# Has the CORE-MATH project's functions write what they give of their own
# lists of the cases hardest to round, for the ports to be held against.
#
#   <the tool> list | values.sh <a folder to work in> [a function ...]
#
# Read from the standard input: the functions, one a line, as the tool's
# `list` gives them: the original's name, how many numbers it takes and how
# many it gives. With functions named after the folder, only those are
# taken. Each writes <the folder>/<its name>.bin.
#
# The original is fetched as it was at one commit, from where its authors
# publish it, into the folder, and is kept nowhere else: it is theirs,
# under the MIT licence, and nothing of it is copied into this repository
# by this. A newer commit is taken by changing the line below, after which
# every port is held against it again.
#
# Where CORE_MATH names a clone of the original that the machine has
# already, the commit's files are taken from it and nothing is fetched
# but a commit the clone has not got. What the clone has checked out is
# neither read nor changed.
set -euo pipefail

commit=441f0ee772d5643ff21b223ebdaf320505302694
origin=https://gitlab.inria.fr/core-math/core-math.git

here=$(cd "$(dirname "$0")" && pwd)
work=$1
shift
mkdir -p "$work"
source=$work/core-math

if [ -n "${CORE_MATH:-}" ]; then
  git -C "$CORE_MATH" cat-file -e "$commit^{commit}" 2> /dev/null || git -C "$CORE_MATH" fetch --quiet "$origin"
  rm -rf "$source"
  mkdir -p "$source"
  git -C "$CORE_MATH" archive "$commit" src/generic/support src/binary64 src/binary32 | tar -x -C "$source"
elif [ ! -d "$source/.git" ]; then
  git init --quiet "$source"
  # The one commit where the host gives it alone, the whole history where
  # it does not.
  if ! git -C "$source" fetch --quiet --depth 1 "$origin" "$commit" 2> /dev/null; then
    git -C "$source" fetch --quiet "$origin"
  fi
  git -C "$source" -c advice.detachedHead=false checkout --quiet "$commit"
fi

# A line may end as Windows ends one, where the tool ran there.
tr -d '\r' | while read -r name inputs outputs; do
  [ -n "$name" ] || continue
  if [ $# -gt 0 ] && [[ " $* " != *" $name "* ]]; then
    continue
  fi
  folder=$source/src/binary64/$name
  # Built for the processor it runs on, as its authors build it.
  ${CC:-cc} -O3 -march=native -include "$here/scaling.h" -I "$source/src/generic/support" -I "$folder" \
    "-DFUNCTION=cr_$name" "-DSHAPE=$inputs$outputs" \
    "$here/values.c" "$folder/$name.c" -lm -o "$work/values-$name"
  echo "$name: $("$work/values-$name" "$folder/$name.wc" "$work/$name.bin")"
done
