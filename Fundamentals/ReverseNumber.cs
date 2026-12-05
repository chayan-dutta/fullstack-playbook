namespace Fundamentals;

/// <summary>
/// Provides methods for reversing the digits of an integer.
/// </summary>
public static class ReverseNumber
{
    /// <summary>
    /// Reverses the digits of the specified integer.
    /// Supports both positive and negative numbers.
    /// </summary>
    /// <param name="num">The integer whose digits need to be reversed.</param>
    /// <returns>
    /// The integer obtained by reversing the digits of the input number.
    /// Leading zeros are removed.
    /// </returns>
    /// <exception cref="OverflowException">
    /// Thrown when the reversed number exceeds the Int32 range.
    /// </exception>
    /// <example>
    /// Input: 1234
    /// Output: 4321
    ///
    /// Input: -123
    /// Output: -321
    ///
    /// Input: 1200
    /// Output: 21
    /// </example>
    public static int ReverseANumber(int num)
    {
        // Handle zero directly.
        if (num == 0)
            return 0;

        // Store the sign of the original number.
        bool isNegative = num < 0;

        // Convert to long before taking absolute value
        // to handle int.MinValue safely.
        long number = Math.Abs((long)num);

        long reversed = 0;

        // Extract digits and build the reversed number.
        while (number > 0)
        {
            // Extract the last digit.
            long digit = number % 10;

            // Append the extracted digit.
            reversed = (reversed * 10) + digit;

            // Remove the last digit.
            number /= 10;
        }

        // Restore the original sign.
        if (isNegative)
            reversed = -reversed;

        // Check whether the reversed number fits in Int32.
        if (reversed > int.MaxValue || reversed < int.MinValue)
            throw new OverflowException("Reversed number exceeds the integer range.");

        return (int)reversed;
    }
}