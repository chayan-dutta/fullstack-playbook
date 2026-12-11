
namespace Fundamentals;

/// <summary>
/// Provides functionality to check whether a number is an Armstrong number.
/// </summary>
public static class ArmstrongNumber
{
    /// <summary>
    /// Determines whether the specified number is an Armstrong number.
    /// An Armstrong number is equal to the sum of its digits,
    /// each raised to the power of the total number of digits.
    /// </summary>
    /// <param name="num">The non-negative integer to check.</param>
    /// <returns>
    /// True if the number is an Armstrong number; otherwise, false.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the specified number is negative.
    /// </exception>
    public static bool IsArmstrongNumber(int num)
    {
        if (num < 0)
        {
            throw new ArgumentException("Number cannot be negative.");
        }

        double total = 0;
        int temp = num;
        int noOfDigits = 0;

        while (temp > 0)
        {
            temp /= 10;
            noOfDigits++;
        }

        temp = num;

        while (temp > 0)
        {
            int digit = temp % 10;
            temp /= 10;

            total += Math.Pow(digit, noOfDigits);
        }

        return num == total;
    }
}
