namespace Fundamentals;

/// <summary>
/// checks palindrome
/// </summary>
public static class CheckPalindrome
{
    /// <summary>
    /// Checks a number is Palindrome or not
    /// </summary>
    /// <param name="num"></param>
    /// <returns></returns>
    public static bool CheckPalindromeNumber(int num)
    {
        return num == ReverseNumber.ReverseANumber(num);
    }
}
