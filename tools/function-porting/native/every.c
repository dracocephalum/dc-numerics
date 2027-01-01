/* Writes the fingerprints of what one function of single precision of a
   library written in C gives of every number of single precision there
   is, for the port to be held against on all of them. The numbers are
   taken in the order of their bits, in blocks of 65,536 that follow on,
   and each block's fingerprint is written as eight bytes, the least
   significant first.

   Built once for each function, which is named as it is built:

     cc -DFUNCTION=cr_tgammaf every.c tgammaf.c -lm
     every <the file to write> */
#include <stdint.h>
#include <stdio.h>
#include <string.h>

extern float FUNCTION (float);

int main (int argc, char **argv)
{
  FILE *out = argc == 2 ? fopen (argv[1], "wb") : NULL;
  if (!out)
    {
      fprintf (stderr, "usage: every <the file to write>\n");
      return 2;
    }

  for (uint32_t block = 0; block < 65536; block++)
    {
      uint64_t fingerprint = 0;
      unsigned char bytes[8];
      for (uint32_t low = 0; low < 65536; low++)
        {
          uint32_t bits = (block << 16) | low, result;
          float x, y;
          memcpy (&x, &bits, 4);
          y = FUNCTION (x);
          memcpy (&result, &y, 4);
          /* A value that is no number is taken in as one value, whatever
             its bits: a processor sets the sign of nothing over nothing. */
          if ((result << 1) > (0xffu << 24)) result = 0x7fc00000u;
          fingerprint = (fingerprint ^ result) * 0x9E3779B97F4A7C15ULL;
        }

      for (int i = 0; i < 8; i++) bytes[i] = (unsigned char) (fingerprint >> (8 * i));
      fwrite (bytes, 1, 8, out);
    }

  fclose (out);
  printf ("4294967296 numbers\n");
  return 0;
}
