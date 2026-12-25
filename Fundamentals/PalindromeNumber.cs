namespace Fundamentals;

public static class PalindromeNumber
{
    /// <summary>
    /// Determines whether the given integer is a palindrome.
    /// A palindrome number reads the same forward and backward.
    /// </summary>
    /// <param name="num">The number to check.</param>
    /// <returns>True if the number is a palindrome; otherwise, false.</returns>
    public static bool IsPalindromeNumber(int num)
    {
        // Negative numbers are not considered palindromes.
        if (num < 0)
            return false;

        // Reverse the number and compare it with the original.
        return num == ReverseNumber(num);
    }

    /// <summary>
    /// Reverses the digits of a positive integer.
    /// </summary>
    /// <param name="num">The number to reverse.</param>
    /// <returns>The reversed integer.</returns>
    public static int ReverseNumber(int num)
    {
        int reverse = 0;

        while (num > 0)
        {
            // Extract the last digit.
            int rem = num % 10;

            // Append the extracted digit to the reversed number.
            reverse = (reverse * 10) + rem;

            // Remove the last digit from the original number.
            num /= 10;
        }

        return reverse;
    }
}
