using System.Numerics;

namespace Fundamentals;

public static class Factorial
{
    /// <summary>
    /// Calculates the factorial of a given non-negative integer using recursion.
    /// </summary>
    /// <param name="n">The non-negative integer whose factorial needs to be calculated.</param>
    /// <returns>The factorial of the specified number.</returns>
    public static BigInteger FactorialOfNumber(int n)
    {
        if (n <= 1)
            return 1;

        return n * FactorialOfNumber(n - 1);
    }
}
