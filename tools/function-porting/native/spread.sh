#!/usr/bin/env bash
# Has two libraries written in C, the CORE-MATH project's and LLVM's C
# library, write the fingerprints of what their functions give of numbers
# of every kind, for the ports to be held against over many numbers.
#
#   <the tool> list | spread.sh <a folder to work in> <blocks of each kind> [a function ...]
#
# Read from the standard input: the functions, one a line, as the tool's
# `list` gives them. With functions named after the blocks, only those are
# taken. Each writes <the folder>/<its name>.spread-original.bin and
# <the folder>/<its name>.spread-llvm.bin; a function LLVM's library has
# none of writes the first alone.
#
# The CORE-MATH project's source is the one values.sh fetched into the
# folder, so that script is run first. LLVM's is fetched here as it was at
# one commit, its C library's folder alone of a source many times its
# size, and is kept nowhere else: it is theirs, under the Apache licence
# 2.0 with LLVM's exception, and nothing of it is copied into this
# repository by this.
set -euo pipefail

llvm_commit=7aa9de7fec04c34a484b46479ea814e7b3425d3a
llvm_origin=https://github.com/llvm/llvm-project.git

here=$(cd "$(dirname "$0")" && pwd)
work=$1
blocks=$2
shift 2
source=$work/core-math
[ -d "$source/src/binary64" ] || { echo "Run values.sh first: it fetches the original into $work." >&2; exit 1; }

llvm=$work/llvm-libc
if [ "$(git -C "$llvm" rev-parse --quiet --verify HEAD 2> /dev/null)" != "$llvm_commit" ]; then
  rm -rf "$llvm"
  git init --quiet "$llvm"
  git -C "$llvm" sparse-checkout set libc
  git -C "$llvm" fetch --quiet --depth 1 --filter=blob:none "$llvm_origin" "$llvm_commit"
  git -C "$llvm" -c advice.detachedHead=false checkout --quiet "$llvm_commit"
fi

# LLVM's functions, built once for the processor it runs on, in the
# version of the language its headers are written in. Where they do not
# build, the ports are held against the original alone.
has_llvm=1
${CXX:-g++} -std=c++17 -O3 -march=native -c -DLIBC_NAMESPACE=llvm_libc_held -I "$llvm/libc" "$here/llvm.cpp" -o "$work/llvm.o" 2> "$work/llvm.log" \
  || { has_llvm=0; echo "LLVM's C library did not build here: $(grep -m 1 'error' "$work/llvm.log" || true)"; }

# A line may end as Windows ends one, where the tool ran there.
tr -d '\r' | while read -r name inputs outputs; do
  [ -n "$name" ] || continue
  if [ $# -gt 0 ] && [[ " $* " != *" $name "* ]]; then
    continue
  fi
  if [ "$inputs" != 1 ]; then
    echo "$name: not held, the numbers are made for a function of one number"
    continue
  fi
  folder=$source/src/binary64/$name
  ${CC:-cc} -O3 -march=native -include "$here/scaling.h" -I "$source/src/generic/support" -I "$folder" \
    "-DFUNCTION=cr_$name" "-DSHAPE=$inputs$outputs" \
    "$here/spread.c" "$folder/$name.c" -lm -o "$work/spread-original-$name"
  echo "$name, the original: $("$work/spread-original-$name" "$blocks" "$work/$name.spread-original.bin")"
  if [ "$has_llvm" = 1 ] && ${CC:-cc} -O3 -march=native "-DFUNCTION=llvm_$name" "-DSHAPE=$inputs$outputs" -c "$here/spread.c" -o "$work/spread-llvm-$name.o" \
    && ${CXX:-g++} "$work/spread-llvm-$name.o" "$work/llvm.o" -lm -o "$work/spread-llvm-$name" 2> /dev/null; then
    echo "$name, LLVM's: $("$work/spread-llvm-$name" "$blocks" "$work/$name.spread-llvm.bin")"
  else
    echo "$name, LLVM's: not held, its library has no such function here"
  fi
done
