/* Writes what one function of the CORE-MATH project gives of every case in
   the function's own list of those hardest to round: for each case the
   numbers taken and then the numbers given, each as the eight bytes of a
   double, the least significant first, for the port to be held against.

   A list has one case a line: a number as C writes a double in
   hexadecimal, or two with a comma between, with a remark after some. A
   function of one number is also asked of each number with the other sign.

   Built once for each function, which is named as it is built:

     cc -DFUNCTION=cr_sin -DSHAPE=11 values.c sin.c -lm
     values <the list> <the file to write>

   SHAPE is how many numbers the function takes and then how many it
   gives: 11, 21 or 12. */
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#if SHAPE == 11
extern double FUNCTION (double);
#elif SHAPE == 21
extern double FUNCTION (double, double);
#elif SHAPE == 12
extern void FUNCTION (double, double *, double *);
#else
#error "SHAPE is 11, 21 or 12"
#endif

static void put (FILE *out, double value)
{
  uint64_t bits;
  unsigned char bytes[8];
  memcpy (&bits, &value, 8);
  for (int i = 0; i < 8; i++) bytes[i] = (unsigned char) (bits >> (8 * i));
  fwrite (bytes, 1, 8, out);
}

#if SHAPE == 21
static void one (FILE *out, double x, double y)
{
  put (out, x);
  put (out, y);
  put (out, FUNCTION (x, y));
}
#else
static void one (FILE *out, double x)
{
  put (out, x);
#if SHAPE == 11
  put (out, FUNCTION (x));
#else
  double first, second;
  FUNCTION (x, &first, &second);
  put (out, first);
  put (out, second);
#endif
}
#endif

int main (int argc, char **argv)
{
  if (argc != 3) return 2;
  FILE *in = fopen (argv[1], "r"), *out = fopen (argv[2], "wb");
  if (!in || !out) return 1;
  char line[512];
  long count = 0;
  while (fgets (line, sizeof line, in))
    {
      if (line[0] == '#' || line[0] == '\n') continue;
      char *end;
      double x = strtod (line, &end);
      if (end == line) continue;
#if SHAPE == 21
      if (*end != ',') continue;
      char *second = end + 1;
      double y = strtod (second, &end);
      if (end == second) continue;
      one (out, x, y);
      count++;
#else
      one (out, x);
      one (out, -x);
      count += 2;
#endif
    }
  if (fclose (out) != 0) return 1;
  printf ("%ld cases\n", count);
  return 0;
}
