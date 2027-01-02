/* The shim of the suite `functions` for functions written in C, built
   with a library's sources beside this file or linked with the library.
   It speaks the driver's lines: says `ready` and the generator it has,
   then answers each `case` with a `result`, until `quit`.

   Whose functions they are is said where it is built: SIN, COS and
   SINCOS are the names the library gives them, and those of the
   CORE-MATH project where none is said. With VECTOR they are functions
   of two numbers at once, as a processor of the Arm kind takes them.
   GAMMA is the gamma function and LGAMMA its logarithm, ERF the error
   function and ERFC its complement, where the library has them: the
   shim says it has none of a library that is built with no name for
   it.

   A case is a function, the kind; how many numbers, and the whole
   numbers they lie between. The numbers are the driver's generator's,
   spread evenly between the two, and one repetition works the function
   out of each of them once. A one after the three has the two count
   quarter turns: each number is then the double nearest a whole
   multiple of pi over two, of which the sine or the cosine is next to
   nothing. A two has them count powers of two: each number is of the
   size its draw falls on, of either sign in turn, so that the sizes are
   spread evenly. A three has each number next to a quarter turn: away
   from it by a size that goes from two to the minus 10th down to two to
   the minus 40th and round again, either side in turn. A four has each
   number the whole number its draw falls on, and a five has it next to
   that whole number: away from it by a size that goes from two to the
   minus 3rd down to two to the minus 50th and round again, either side
   in turn. A six has it next to a nought of the logarithm of the gamma
   function below nothing, the one of seventeen that its draw falls on:
   away by a size that goes from two to the minus 8th down to two to the
   minus 47th and round again, either side in turn. */
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>

#ifndef SIN
#define SIN cr_sin
#define COS cr_cos
#define SINCOS cr_sincos
#define GAMMA cr_tgamma
#define LGAMMA cr_lgamma
#define ERF cr_erf
#define ERFC cr_erfc
#endif

#ifdef VECTOR
#include <arm_neon.h>
#define AT_ONCE 2
#define CALLED __attribute__ ((aarch64_vector_pcs))
extern CALLED float64x2_t SIN (float64x2_t);
extern CALLED float64x2_t COS (float64x2_t);
extern CALLED void SINCOS (float64x2_t, double *, double *);
#else
#define AT_ONCE 1
extern double SIN (double);
extern double COS (double);
extern void SINCOS (double, double *, double *);
#ifdef GAMMA
#define HAS_GAMMA 1
extern double GAMMA (double);
#endif
#ifdef LGAMMA
#define HAS_LGAMMA 1
extern double LGAMMA (double);
#endif
#ifdef ERF
#define HAS_ERF 1
extern double ERF (double);
#endif
#ifdef ERFC
#define HAS_ERFC 1
extern double ERFC (double);
#endif
#endif

#ifndef HAS_ERF
#define HAS_ERF 0
#endif

#ifndef HAS_ERFC
#define HAS_ERFC 0
#endif

#ifndef HAS_LGAMMA
#define HAS_LGAMMA 0
#endif

#ifndef HAS_GAMMA
#define HAS_GAMMA 0
#endif

#define MODULUS 2147483647LL

/* The doubles nearest the seventeen noughts the logarithm of the gamma
   function has between minus two and minus ten and a half. */
static const double noughts[17] = {
  -0x1.3a7fc9600f86cp+1, -0x1.5fb410a1bd901p+1, -0x1.9260dbc9e59afp+1, -0x1.fa471547c2fe5p+1, -0x1.0284e78599581p+2, -0x1.3f7577a6eeafdp+2, -0x1.4086a57f0b6d9p+2, -0x1.7fe92f591f40dp+2, -0x1.8016b25897c8dp+2, -0x1.bffcbf76b86fp+2, -0x1.c0033fdedfe1fp+2, -0x1.ffff97f8159cfp+2, -0x1.000034028b3f9p+3, -0x1.1ffffa3884bdp+3, -0x1.200005c7768fbp+3, -0x1.3fffff6c0d7cp+3, -0x1.40000093f2777p+3};
#define BATCHES 5

static long long now (void)
{
  struct timespec t;
  clock_gettime (CLOCK_MONOTONIC, &t);
  return t.tv_sec * 1000000000LL + t.tv_nsec;
}

/* The checksum of the driver: two sums of the halves of each value's
   bits, the upper first. */
static void take (long long *first, long long *second, double value)
{
  uint64_t bits;
  memcpy (&bits, &value, 8);
  long long upper = (long long) (bits >> 32), lower = (long long) (bits & 0xFFFFFFFF);
  *first = ((((*first * 31) + upper) % MODULUS) * 31 + lower) % MODULUS;
  *second = ((((*second * 127) + upper) % MODULUS) * 127 + lower) % MODULUS;
}

/* The function of each number once. Each result is kept, so that the
   compiler leaves no call out. */
#ifdef VECTOR
/* Two numbers a call. Where the numbers are odd in count the last call
   takes one beyond them, which the case has room for. Of a call for
   both functions the two sines come before the two cosines. */
static void evaluate (int function, const double *x, double *y, long count)
{
  if (function == 0)
    for (long i = 0; i < count; i += 2) vst1q_f64 (&y[i], SIN (vld1q_f64 (&x[i])));
  else if (function == 1)
    for (long i = 0; i < count; i += 2) vst1q_f64 (&y[i], COS (vld1q_f64 (&x[i])));
  else
    for (long i = 0; i < count; i += 2) SINCOS (vld1q_f64 (&x[i]), &y[2 * i], &y[2 * i + 2]);
}
#else
static void evaluate (int function, const double *x, double *y, long count)
{
  if (function == 0)
    for (long i = 0; i < count; i++) y[i] = SIN (x[i]);
  else if (function == 1)
    for (long i = 0; i < count; i++) y[i] = COS (x[i]);
#ifdef GAMMA
  else if (function == 3)
    for (long i = 0; i < count; i++) y[i] = GAMMA (x[i]);
#endif
#ifdef LGAMMA
  else if (function == 4)
    for (long i = 0; i < count; i++) y[i] = LGAMMA (x[i]);
#endif
#ifdef ERF
  else if (function == 5)
    for (long i = 0; i < count; i++) y[i] = ERF (x[i]);
#endif
#ifdef ERFC
  else if (function == 6)
    for (long i = 0; i < count; i++) y[i] = ERFC (x[i]);
#endif
  else
    for (long i = 0; i < count; i++) SINCOS (x[i], &y[2 * i], &y[2 * i + 1]);
}
#endif

static long long time_batch (int function, const double *x, double *y, long count, long long repetitions)
{
  long long started = now ();
  for (long long turn = 0; turn < repetitions; turn++) evaluate (function, x, y, count);
  return now () - started;
}

int main (void)
{
  char line[1024];
  printf ("ready lehmer\n");
  fflush (stdout);
  while (fgets (line, sizeof line, stdin) && strncmp (line, "quit", 4) != 0)
    {
      char word[16], type[32], kind[32], generator[32];
      int number = 0, parameters = 0;
      long long seed, minimum, count, low, high, turns = 0;
      int read = sscanf (line, "%15s %d %31s %31s %31s %lld %lld %d %lld %lld %lld %lld",
                         word, &number, type, kind, generator, &seed, &minimum, &parameters, &count, &low, &high, &turns);
      int function = !strcmp (kind, "sin") ? 0 : !strcmp (kind, "cos") ? 1 : !strcmp (kind, "sincos") ? 2
                     : HAS_GAMMA && !strcmp (kind, "gamma") ? 3 : HAS_LGAMMA && !strcmp (kind, "lgamma") ? 4
                     : HAS_ERF && !strcmp (kind, "erf") ? 5 : HAS_ERFC && !strcmp (kind, "erfc") ? 6 : -1;
      if (read != 8 + parameters || (parameters != 3 && (parameters != 4 || turns < 1 || turns > 6)) || strcmp (word, "case") != 0
          || (turns == 2 && (low < -1000 || high > 1000)))
        printf ("error %d the line is no case of three numbers, or of three and a number from one to six, that this shim times\n", number);
      else if (strcmp (generator, "lehmer") != 0)
        printf ("error %d the generator is not one this shim has\n", number);
      else if (strcmp (type, "double") != 0 || function < 0)
        printf ("error %d the function is not one this shim has\n", number);
      else if (count < 1 || count > 1000000 || high <= low)
        printf ("error %d a case is some numbers, a million at the most, between a lower and a higher\n", number);
      else
        {
          /* Room for one number more, and its results: what a call of
             two numbers takes beyond an odd count. */
          double *x = calloc (count + AT_ONCE, sizeof (double)), *y = calloc (2 * (count + AT_ONCE), sizeof (double));
          long long state = llabs (seed) % MODULUS, first = 0, second = 0;
          if (state == 0) state = 1;
          for (long i = 0; i < count; i++)
            {
              state = (48271 * state) % MODULUS;
              /* Each step kept in a variable the compiler may not fuse
                 with the next, so that the numbers are the driver's to
                 the bit. */
              volatile double draw = (state / 2147483647.0) - 0.5;
              volatile double scaled = (draw + 0.5) * (double) (high - low);
              volatile double whole = (double) (low + (long long) scaled);
              if (parameters == 4 && turns == 2)
                {
                  /* Two to that power, by its bits, and the draw's part
                     past a whole number above one: both exact. */
                  uint64_t bits = (uint64_t) (1023 + low + (long long) scaled) << 52;
                  double power;
                  volatile double part = scaled - (double) (long long) scaled;
                  memcpy (&power, &bits, 8);
                  x[i] = (i & 1) == 0 ? (1.0 + part) * power : (-1.0 - part) * power;
                }
              else if (parameters == 4 && turns == 3)
                {
                  uint64_t bits = (uint64_t) (1023 - 10 - (i % 31)) << 52;
                  double power;
                  volatile double part = scaled - (double) (long long) scaled;
                  memcpy (&power, &bits, 8);
                  volatile double away = (1.0 + part) * power;
                  volatile double turn = whole * 1.5707963267948966;
                  x[i] = (i & 1) == 0 ? turn + away : turn - away;
                }
              else if (parameters == 4 && turns == 4)
                x[i] = whole;
              else if (parameters == 4 && turns == 6)
                {
                  uint64_t bits = (uint64_t) (1023 - 8 - (i % 40)) << 52;
                  double power;
                  volatile double part = scaled - (double) (long long) scaled;
                  memcpy (&power, &bits, 8);
                  volatile double away = (1.0 + part) * power;
                  volatile double nought = noughts[(unsigned long long) (low + (long long) scaled) % 17];
                  x[i] = (i & 1) == 0 ? nought + away : nought - away;
                }
              else if (parameters == 4 && turns == 5)
                {
                  uint64_t bits = (uint64_t) (1023 - 3 - (i % 48)) << 52;
                  double power;
                  volatile double part = scaled - (double) (long long) scaled;
                  memcpy (&power, &bits, 8);
                  volatile double away = (1.0 + part) * power;
                  x[i] = (i & 1) == 0 ? whole + away : whole - away;
                }
              else
                x[i] = parameters == 4 ? whole * 1.5707963267948966 : (double) low + scaled;
              take (&first, &second, x[i]);
            }

          long long repetitions = 1, best;
          while ((best = time_batch (function, x, y, count, repetitions)) * BATCHES < minimum) repetitions *= 2;
          for (int batch = 1; batch < BATCHES; batch++)
            {
              long long taken = time_batch (function, x, y, count, repetitions);
              if (taken < best) best = taken;
            }

          long long of_first = 0, of_second = 0;
          long given = function == 2 ? 2 * count : count;
          for (long i = 0; i < given; i++) take (&of_first, &of_second, y[i]);
          printf ("result %d %lld %lld %lld.%lld %lld.%lld\n", number, best < 1 ? 1 : best, repetitions, first, second, of_first, of_second);
          free (x);
          free (y);
        }

      fflush (stdout);
    }

  return 0;
}
