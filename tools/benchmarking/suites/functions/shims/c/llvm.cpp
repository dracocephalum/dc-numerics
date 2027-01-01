/* The sine, the cosine and the two at once of LLVM's C library, under
   names the shim written in C links with. The library offers each as a
   header to be built into another program, which is how they are taken
   here: nothing of it is linked. Where it is built, LIBC_NAMESPACE names
   the namespace its headers ask for. */
#include <math.h>

/* How a function is to tell of an error, which the headers ask of the
   system's own: some systems' do not say, and there it is told of none,
   which is nothing to the time a function takes. */
#ifndef MATH_ERRNO
#define MATH_ERRNO 1
#define MATH_ERREXCEPT 2
#endif
#ifndef math_errhandling
#define math_errhandling 0
#endif

#include "shared/math/cos.h"
#include "shared/math/sin.h"
#include "shared/math/sincos.h"

extern "C" double llvm_sin (double x) { return LIBC_NAMESPACE::shared::sin (x); }
extern "C" double llvm_cos (double x) { return LIBC_NAMESPACE::shared::cos (x); }
extern "C" void llvm_sincos (double x, double *sine, double *cosine) { LIBC_NAMESPACE::shared::sincos (x, sine, cosine); }
