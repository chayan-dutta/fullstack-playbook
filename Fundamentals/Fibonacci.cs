
using System.Numerics;

namespace Fundamentals;

/// <summary>
/// Provides methods to generate Fibonacci numbers
/// using iterative and recursive approaches.
/// </summary>
public static class Fibonacci
{
    /// <summary>
    /// Prints the first N numbers of the Fibonacci series
    /// using an iterative approach.
    /// </summary>
    /// <param name="n">Number of Fibonacci terms to print.</param>
    public static void PrintFibonacciUptoN(int n)
    {
        if (n <= 0)
        {
            Console.WriteLine("Please enter a positive number.");
            return;
        }

        BigInteger first = 0;
        BigInteger second = 1;

        Console.Write(first);

        if (n == 1)
            return;

        Console.Write(", " + second);

        for (int i = 2; i < n; i++)
        {
            BigInteger next = first + second;

            Console.Write(", " + next);

            first = second;
            second = next;
        }
    }

    /// <summary>
    /// Returns the Fibonacci number at the specified position
    /// using recursion.
    /// </summary>
    /// <param name="n">Zero-based position of the Fibonacci number.</param>
    /// <returns>The Fibonacci number at position n.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when n is negative.
    /// </exception>
    public static int GetFibonacci(int n)
    {
        if (n < 0)
            throw new ArgumentException("n cannot be negative");

        if (n == 0)
            return 0;

        if (n == 1)
            return 1;

        return GetFibonacci(n - 1) + GetFibonacci(n - 2);
    }

    /// <summary>
    /// Prints the first N Fibonacci numbers using recursion
    /// to calculate each term.
    /// </summary>
    /// <param name="n">Number of Fibonacci terms to print.</param>
    public static void PrintFibonacciRecursive(int n)
    {
        if (n <= 0)
        {
            Console.WriteLine("Please enter a positive number.");
            return;
        }

        for (int i = 0; i < n; i++)
        {
            Console.Write(GetFibonacci(i));

            if (i < n - 1)
                Console.Write(", ");
        }
    }
}
