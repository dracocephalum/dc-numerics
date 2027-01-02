/* A scaling by a power of two that rounds once, which every build of an
   original is given in place of the system's.

   An original that scales a result into the numbers too small to hold in
   full asks the system's ldexp for it. That is to round once: the product
   is exact until it is cut to what such a number holds. One system's
   rounds twice there, first to more bits than the result holds and then
   to the result, and so gives the neighbour of the nearest where the
   first rounding lands half way: on macOS 15 on Arm,
   ldexp (0x1.9192d74f53405p-6, -1027) is 3449490939558 of the smallest
   number and the nearest is 3449490939559. Four of the complement of the
   error function's hardest cases go wrong by it there, and none does
   with this.

   The number is taken apart into a part between a half and one and a
   power of two. Where the result is held in full the system's scaling is
   exact and is used. Where it is not, the part is brought to a size
   held in full, exactly, and multiplied by a power of two that is held
   in full too: one product, and so one rounding. */
#ifndef HELD_SCALING_H
#define HELD_SCALING_H

#include <math.h>

static inline double
held_ldexp (double x, int e)
{
  int k;
  double part;
  if (x == 0 || x != x || x - x != 0)
    return ldexp (x, e);
  part = frexp (x, &k);
  /* The result is the part times two to the power of k + e. */
  if ((long) k + e > -1021)
    return ldexp (x, e);
  /* Below half the smallest number: nothing, with the sign. */
  if ((long) k + e < -1076)
    return part < 0 ? -0.0 : 0.0;
  return ldexp (part, -961) * ldexp (1.0, k + e + 961);
}

#define __builtin_ldexp held_ldexp

#endif
