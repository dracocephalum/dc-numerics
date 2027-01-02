# Special functions: what is left

Which functions of one number are still to be the library's own, and in
what order. One of the parts of what is planned, which
[`PLANNED.md`](../../PLANNED.md) lists; what is built of the same is in
[`docs/design`](../design/special-functions.md).

## Every elementary and special function is to be rounded correctly, from one source

Decided: the functions of one number are taken from the CORE-MATH
project, as the sine and the cosine are, in double and in single
precision: the exponentials and the logarithms, the inverse
trigonometric and the hyperbolic functions and their inverses, the
tangent, the power, the cube root and the hypotenuse, and of the special
functions the error function, its complement, the gamma function and its
logarithm. The exponential in double precision, ported earlier from
another C library, is then replaced by the one rounded correctly.

- **In this order:**
  1. The sine, the cosine and the two at once, tuned until what is left
     is what the platform's compiler allows, with what they share drawn
     out as helpers and the way of porting written down. Built.
  2. The gamma function and its logarithm, which the platform has none
     of and programs wait for, and then the error function and its
     complement, which are the library's from an older source and, with the
     exponential, what is not yet rounded correctly: each in double
     and in single precision. The gamma function and its logarithm
     are built, in both, and so are the error function and its
     complement. The exponential in double precision is what is left
     of the older source.
  3. The rest by family, and in each family single precision first:
     its routines are short and held on every number there is, and the
     one of double precision then has a finished one to be laid
     beside. In this order:
     - the sine, the cosine, the two at once and the tangent in single
       precision. Built;
     - the exponential and the logarithm, which programs ask for most
       after those, the exponential being the last function of the
       older source. Built in single precision;
     - the tangent in double precision;
     - the inverse trigonometric functions;
     - the hyperbolic functions and their inverses;
     - the power, the largest of them, which is built as the
       exponential and the logarithm are;
     - the other exponentials and logarithms, the cube root, the
       hypotenuse and one over the square root.
  4. The functions of a multiple of pi and the others the standard
     lists that Fortran has no name for, last.
  5. A round of tuning, the functions ranked by how far each is from
     the original and from the systems' own.
- **Built for it:** the tables of a source and the check of a port
  against its original,
  [`tools/function-porting`](../../tools/function-porting/README.md);
  and the suite `functions` of
  [`tools/benchmarking`](../../tools/benchmarking/README.md), which
  times a port against the system's own, the original and other
  libraries'; and the way of porting,
  [`docs/rules/porting-a-function.md`](../rules/porting-a-function.md).
- **Slower in the original than the systems' own:** the tangent, by
  1.6 to 5 times, and the power, by 2 to 3. Other sources of functions
  rounded correctly are to be looked at for those two in the last
  round. A power with a whole exponent, or of one half, need not reach
  the function.
- **A round of proofs, once the library has settled.** Where a bound is
  the library's own and not the original's, it rests today on an
  argument and a measurement: the sine and the cosine next to nothing
  and next to a multiple of a quarter turn, and the logarithm of gamma
  next to one and to two. Each is to be proven by a tool that checks
  such bounds step by step, for the rounding, and by one that bounds a
  polynomial against its function, for the rest. It waits until the
  functions have stopped moving, since each proof is written by hand
  for the code as it is.
- **A form over many numbers** of a function rounded correctly gives the
  same bits as the function of one, so it can be added later with no
  result changed.
- **For a processor with no fused multiply-add**, the exact error of a
  product by multiplications and additions alone, which gives the same
  bits: when a caller on such a machine is met.
