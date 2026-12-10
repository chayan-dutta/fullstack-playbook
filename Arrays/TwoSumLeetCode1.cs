
namespace Arrays;

/// <summary>
/// Provides a solution to the Two Sum problem (LeetCode #1).
/// </summary>
public static class TwoSumLeetCode1
{
    /// <summary>
    /// Leetcode - #1
    /// Finds the indices of two numbers in the array
    /// whose sum equals the given target.
    /// Uses a Dictionary to optimize the lookup.
    /// </summary>
    /// <param name="nums">Array of integers.</param>
    /// <param name="target">Target sum to achieve.</param>
    /// <returns>
    /// An array containing the indices of the two numbers
    /// whose sum equals the target. Returns an empty array
    /// if no valid pair is found.
    /// </returns>
    public static int[] IndicesOfTarget(int[] nums, int target)
    {
        var seen = new Dictionary<int, int> { };
        int[] result = [];

        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            if (seen.TryGetValue(nums[i], out int j))
            {
                result = [i, j];
                break;
            }

            seen[complement] = i;
        }

        return result;
    }
}
