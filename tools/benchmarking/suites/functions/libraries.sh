#!/usr/bin/env bash
# Fetches the sources that the contenders of the suite `functions` written
# in C are built of, and writes where they are to suite.local.json beside
# this file, which the repository ignores.
#
#   libraries.sh <a folder to keep them in>
#
# Each is fetched as it was at one commit, from where its authors publish
# it, into the folder, and is kept nowhere else: it is theirs, under the
# licence named below, and nothing of it is copied into this repository by
# this. All are under licences that let anyone build and run them. A newer
# release is taken by changing its lines below.
#
# Where CORE_MATH names a clone of the CORE-MATH project that the machine
# has already, the commit's files are taken from it. What the clone has
# checked out is neither read nor changed.
set -euo pipefail

here=$(cd "$(dirname "$0")" && pwd)
work=$1
mkdir -p "$work"
work=$(cd "$work" && pwd)

# The CORE-MATH project, under the MIT licence: the commit the ports are
# held against, which the check of the ports names.
values=$here/../../../function-porting/native/values.sh
core_math_commit=$(sed -n 's/^commit=//p' "$values")
core_math_origin=$(sed -n 's/^origin=//p' "$values")

# OpenLibm 0.8.8, under the MIT licence and those of the works it is made
# of, which its LICENSE.md lists.
openlibm_commit=5fe399749f9276eaa0b8403e507470da05cbbb3f
openlibm_origin=https://github.com/JuliaMath/openlibm.git

# Arm's Optimized Routines 26.07, under the MIT licence or the Apache
# licence 2.0 with LLVM's exception, as whoever takes it chooses.
arm_commit=4be260a5117480382690c6d8c300bc784e927d76
arm_origin=https://github.com/ARM-software/optimized-routines.git

# LLVM's C library, as it was at one commit of the LLVM project: under
# the Apache licence 2.0 with LLVM's exception. Its folder alone is taken
# of a source many times its size.
llvm_commit=7aa9de7fec04c34a484b46479ea814e7b3425d3a
llvm_origin=https://github.com/llvm/llvm-project.git

# Fetches one commit of a source into a folder of the work folder, unless
# it is there already.
fetch() {
  local name=$1 origin=$2 commit=$3
  if [ "$(git -C "$work/$name" rev-parse --quiet --verify HEAD 2> /dev/null)" != "$commit" ]; then
    rm -rf "${work:?}/$name"
    git init --quiet "$work/$name"
    # The one commit where the host gives it alone, the whole history
    # where it does not.
    git -C "$work/$name" fetch --quiet --depth 1 "$origin" "$commit" 2> /dev/null || git -C "$work/$name" fetch --quiet "$origin"
    git -C "$work/$name" -c advice.detachedHead=false checkout --quiet "$commit"
  fi
}

if [ -n "${CORE_MATH:-}" ]; then
  git -C "$CORE_MATH" cat-file -e "$core_math_commit^{commit}" 2> /dev/null || git -C "$CORE_MATH" fetch --quiet "$core_math_origin"
  rm -rf "${work:?}/core-math"
  mkdir -p "$work/core-math"
  git -C "$CORE_MATH" archive "$core_math_commit" src/generic/support src/binary64 | tar -x -C "$work/core-math"
else
  fetch core-math "$core_math_origin" "$core_math_commit"
fi

fetch openlibm "$openlibm_origin" "$openlibm_commit"

# One folder of one commit, with no file of any other fetched.
if [ "$(git -C "$work/llvm-libc" rev-parse --quiet --verify HEAD 2> /dev/null)" != "$llvm_commit" ]; then
  rm -rf "${work:?}/llvm-libc"
  git init --quiet "$work/llvm-libc"
  git -C "$work/llvm-libc" sparse-checkout set libc
  git -C "$work/llvm-libc" fetch --quiet --depth 1 --filter=blob:none "$llvm_origin" "$llvm_commit"
  git -C "$work/llvm-libc" -c advice.detachedHead=false checkout --quiet "$llvm_commit"
fi

# A path as the system's own programs read it.
where=$(cd "$work" && pwd -W 2> /dev/null || pwd)
variables="\"core-math\": \"$where/core-math\", \"openlibm\": \"$where/openlibm\""

# LLVM's, where the compiler builds its headers as it is: the contender's
# one line builds the shim in C and the wrapper in C++ together, and can
# name no version of either language.
if ${CC:-gcc} -fsyntax-only -DLIBC_NAMESPACE=llvm_libc_contender -I "$work/llvm-libc/libc" "$here/shims/c/llvm.cpp" 2> /dev/null; then
  variables="$variables, \"llvm-libc\": \"$where/llvm-libc\""
else
  echo "LLVM's C library is left out: the compiler does not build its headers as it is."
fi

# Arm's are functions of two numbers at once for its own kind of
# processor, so they are fetched where the C compiler builds for one.
case $(${CC:-gcc} -dumpmachine) in
  aarch64*-linux* | aarch64*-darwin* | arm64*-darwin*)
    fetch arm-optimized-routines "$arm_origin" "$arm_commit"
    variables="$variables, \"arm-optimized-routines\": \"$where/arm-optimized-routines\""
    ;;
esac

# musl is not fetched: a system that has a package of it has the command
# that builds a program with it in place of the system's own library.
if command -v musl-gcc > /dev/null; then
  variables="$variables, \"musl-gcc\": \"musl-gcc\""
fi

echo "{ \"variables\": { $variables } }" > "$here/suite.local.json"
echo "Wrote $here/suite.local.json:"
echo "  $variables"
