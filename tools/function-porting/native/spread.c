/* Writes the fingerprints of what one function of a library written in C
   gives of numbers of every kind, block by block, for the port to be
   held against over many more numbers than a file could hold. The
   numbers are the ones the tool makes, SpreadNumbers in its source: made
   here the same way, of whole numbers alone and of steps a processor
   rounds one way only, so that they need not pass between the two.

   For each kind in turn, each block's fingerprint as eight bytes, the
   least significant first.

   Built once for each function of each library, which is named as it is
   built:

     cc -DFUNCTION=cr_sin -DSHAPE=11 spread.c sin.c -lm
     spread <how many blocks of each kind> <the file to write>

   SHAPE is how many numbers the function takes and then how many it
   gives: 11 or 12. */
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#if SHAPE == 11
extern double FUNCTION (double);
#elif SHAPE == 12
extern void FUNCTION (double, double *, double *);
#else
#error "SHAPE is 11 or 12"
#endif

#define KINDS 12
#define BLOCK 65536
#define MANTISSA ((1ULL << 52) - 1)

static const double quarter_turn = 0x1.921fb54442d18p+0;

/* The doubles nearest the seventeen noughts the logarithm of the gamma
   function has between minus two and minus ten and a half. */
static const double noughts[17] = {
  -0x1.3a7fc9600f86cp+1, -0x1.5fb410a1bd901p+1, -0x1.9260dbc9e59afp+1, -0x1.fa471547c2fe5p+1, -0x1.0284e78599581p+2, -0x1.3f7577a6eeafdp+2, -0x1.4086a57f0b6d9p+2, -0x1.7fe92f591f40dp+2, -0x1.8016b25897c8dp+2, -0x1.bffcbf76b86fp+2, -0x1.c0033fdedfe1fp+2, -0x1.ffff97f8159cfp+2, -0x1.000034028b3f9p+3, -0x1.1ffffa3884bdp+3, -0x1.200005c7768fbp+3, -0x1.3fffff6c0d7cp+3, -0x1.40000093f2777p+3};

static uint64_t draw (uint64_t *state)
{
  uint64_t mixed = (*state += 0x9E3779B97F4A7C15ULL);
  mixed = (mixed ^ (mixed >> 30)) * 0xBF58476D1CE4E5B9ULL;
  mixed = (mixed ^ (mixed >> 27)) * 0x94D049BB133111EBULL;
  return mixed ^ (mixed >> 31);
}

static double of_bits (uint64_t bits)
{
  double value;
  memcpy (&value, &bits, 8);
  return value;
}

/* Each step that is rounded is kept in a variable the compiler may not
   fuse with the next, so that the numbers are the tool's to the bit. */
static double make (int kind, uint64_t drawn)
{
  switch (kind)
    {
    case 0:
      return of_bits (((drawn >> 52) & 0x7ff) == 0x7ff ? drawn & ~(1ULL << 62) : drawn);
    case 1:
      return (double) ((int64_t) (drawn >> 11) - (1LL << 52)) * 0x1.4p-49;
    case 2:
      return of_bits (((drawn & 1) << 63) | ((996 + ((drawn >> 53) % 22)) << 52) | ((drawn >> 1) & MANTISSA));
    case 3:
      {
        double away = of_bits (((drawn >> 63) << 63) | ((1017 - ((drawn >> 20) % 56)) << 52) | (((drawn >> 26) << 14) & MANTISSA));
        volatile double turn = (double) (drawn & 0xFFFFF) * quarter_turn;
        volatile double beside = turn + away;
        return ((drawn >> 62) & 1) == 0 ? beside : -beside;
      }
    case 4:
      {
        volatile double turn = (double) (drawn & 0x3FFFFFFF) * quarter_turn;
        return (drawn >> 63) == 0 ? turn : -turn;
      }
    case 5:
      return of_bits (((drawn & 1) << 63) | ((1054 + ((drawn >> 53) % 992)) << 52) | ((drawn >> 1) & MANTISSA));
    case 6:
      return (double) ((1ULL << 31) + (drawn & ((1ULL << 46) - 1))) * quarter_turn;
    case 7:
      {
        volatile double across = (double) (drawn >> 11) * (356.0 * 0x1p-53);
        return -184.0 + across;
      }
    case 8:
      {
        double away = of_bits (((drawn >> 63) << 63) | ((1020 - ((drawn >> 20) % 50)) << 52) | (((drawn >> 26) << 14) & MANTISSA));
        volatile double whole = (double) ((int64_t) ((drawn & 0xFFFF) % 356) - 184);
        return whole + away;
      }
    case 9:
      {
        double away = of_bits (((drawn >> 63) << 63) | ((1020 - ((drawn >> 20) % 50)) << 52) | (((drawn >> 26) << 14) & MANTISSA));
        volatile double whole = (double) (1 + (int64_t) (drawn & 1));
        return whole + away;
      }
    case 11:
      {
        volatile double across = (double) (drawn >> 11) * (34.0 * 0x1p-53);
        return -6.0 + across;
      }
    default:
      {
        double away = of_bits (((drawn >> 63) << 63) | ((1015 - ((drawn >> 20) % 45)) << 52) | (((drawn >> 26) << 14) & MANTISSA));
        volatile double nought = noughts[(drawn & 0xFFFF) % 17];
        return nought + away;
      }
    }
}

/* A value that is no number is taken in as one value, whatever its bits:
   a processor sets the sign of nothing over nothing, one way on x64 and
   the other on Arm. */
static uint64_t take (uint64_t fingerprint, double value)
{
  uint64_t bits;
  memcpy (&bits, &value, 8);
  if ((bits << 1) > (0x7ffULL << 53)) bits = 0x7ff8000000000000ULL;
  return (fingerprint ^ bits) * 0x9E3779B97F4A7C15ULL;
}

int main (int argc, char **argv)
{
  long blocks = argc == 3 ? strtol (argv[1], NULL, 10) : 0;
  if (blocks < 1)
    {
      fprintf (stderr, "usage: spread <how many blocks of each kind> <the file to write>\n");
      return 2;
    }

  FILE *out = fopen (argv[2], "wb");
  if (!out)
    {
      fprintf (stderr, "cannot write %s\n", argv[2]);
      return 1;
    }

  for (int kind = 0; kind < KINDS; kind++)
    for (long block = 0; block < blocks; block++)
      {
        uint64_t state = ((uint64_t) kind << 32) | (uint32_t) block, fingerprint = 0;
        unsigned char bytes[8];
        for (long i = 0; i < BLOCK; i++)
          {
            double x = make (kind, draw (&state));
#if SHAPE == 11
            fingerprint = take (fingerprint, FUNCTION (x));
#else
            double first, second;
            FUNCTION (x, &first, &second);
            fingerprint = take (take (fingerprint, first), second);
#endif
          }

        for (int i = 0; i < 8; i++) bytes[i] = (unsigned char) (fingerprint >> (8 * i));
        fwrite (bytes, 1, 8, out);
      }

  fclose (out);
  printf ("%ld numbers\n", blocks * KINDS * (long) BLOCK);
  return 0;
}
